using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;
using Point = BloomBounce.Core.Point;

namespace BloomBounce
{
    public sealed partial class BloomGame : MonoBehaviour
    {
        [field: NonSerialized] public Campaign Campaign { get; private set; }
        [field: NonSerialized] public bool Ready { get; private set; }
        public bool Busy => turn != null;
        public bool Celebrating => celebration != null && celebration.Animating;
        public bool CompletionPending => celebration != null;
        public float CompletionElapsed => celebration?.Elapsed ?? 0;
        public VisualElement Root => root;
        public BloomIntro Intro => intro;
        BloomIntro intro;
        // Per running component/session; survives Editor hot reload, not a new app launch.
        bool launchIntroShown;
        SaveStore store;
        UIDocument document;
        PanelSettings panel;
        VisualElement root, safe, content, stage, board, overlay;
        Label levelNumber, collection, homes, status, taps, ratingNumber;
        Button undo, hint, next, allLevels;
        BloomCelebration celebration;
        int completionLevel = -1;
        bool appPaused, appFocused = true, completionClockResumed;
        double lastThinkingTick = -1;
        double nextIconRefresh, nextMetricsCheckpoint;
        VisualElement modalFocusReturn;
        readonly Dictionary<string, VisualElement> pets = new Dictionary<string, VisualElement>();
        readonly List<PetFace> faces = new List<PetFace>();
        readonly Dictionary<string, VisualElement> buds = new Dictionary<string, VisualElement>();
        Coroutine turn, quickSound;
        GameState state;
        float boardSize = 340;
        string hintId, message, openingHoneyId, openingFlowerId;
        string friendshipNews;
        HoneyScent activeScent;
        Solver hintSolver;
        PieceInspector pieceInspector;
        AudioSource audioSource;
        public GardenFeedback Feedback { get; private set; }
        Rect previousSafe;
        Vector2 lastInsetViewport;
        // Hot reload preserves this string so isolated checks keep their temporary save.
        string sessionSaveDirectory;

        void OnEnable()
        {
            if (!Application.isPlaying) return;
            appFocused = Application.isFocused;
            UpdateScreenTimeout(true);
            StartCoroutine(Initialize());
        }
        IEnumerator Initialize()
        {
            Ready = false;
            Application.targetFrameRate = 60;
            LauncherIcons.Refresh();
            var catalog = Resources.Load<TextAsset>("Levels");
            if (catalog == null) throw new InvalidOperationException("Missing level catalog.");
            var levels = JsonUtility.FromJson<LevelCatalog>(catalog.text).levels;
            bool chooseSaveDirectory = string.IsNullOrEmpty(sessionSaveDirectory);
            if (chooseSaveDirectory) sessionSaveDirectory = Application.persistentDataPath;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            var args = Environment.GetCommandLineArgs();
            bool runSmoke = args.Contains("--bloom-smoke");
#if UNITY_EDITOR
            runSmoke |= UnityEditor.SessionState.GetBool("BloomBounce.RunRuntimeChecks", false);
            UnityEditor.SessionState.SetBool("BloomBounce.RunRuntimeChecks", false);
#endif
            if (runSmoke && chooseSaveDirectory) sessionSaveDirectory = Path.Combine(Application.temporaryCachePath, "BloomSmoke-" + Guid.NewGuid().ToString("N"));
#endif
            RestoreAccountDirectory();
            Campaign = new Campaign(levels, store.Load());
            reminders = new GardenReminders();
            if (!launchIntroShown) Campaign.ResumeOnLaunch();
            document = gameObject.GetComponent<UIDocument>();
            if (document == null) document = gameObject.AddComponent<UIDocument>();
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(390, 844);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 0;
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("BloomTheme");
            document.panelSettings = panel;
            yield return null;
            root = document.rootVisualElement;
            root.Clear();
            root.AddToClassList("screen"); root.styleSheets.Add(Resources.Load<StyleSheet>("Game"));
            root.style.unityFontDefinition=FontDefinition.FromFont(GardenTypography.Regular);
            safe = Box("safe", root); safe.name = "safe-area";
            var header = Box("game-header", safe); header.name = "game-header";
            var left = Box("header-wing", header);
            IconButton("gear", "Settings", ShowOptions, left).name = "settings-button";
            var cards = IconButton("cards", "My cards", ShowAlbum, left);
            cards.name = "open-album"; cards.AddToClassList("cards-shortcut");
            Text("Cards", "badge-caption", cards);
            var levelHeading = Button("", ShowLevelPicker, header, "level-heading"); levelHeading.name = "level-heading"; levelHeading.tooltip = "Choose a level";
            Text("Level", "level-eyebrow", levelHeading);
            var levelValue = Box("level-value", levelHeading);
            levelNumber = Text("", "level-number", levelValue); levelNumber.name = "level-number";
            levelValue.Add(new GardenIcon("chevron"));
            var right = Box("header-wing right-wing", header);
            var rating = Button("", ShowMastery, right, "rating-badge");
            rating.name = "garden-iq"; rating.tooltip = "Garden IQ · first-try puzzle rating";
            Text("Garden IQ", "badge-caption", rating);
            var value = Box("rating-value", rating); value.Add(new GardenIcon("insight"));
            ratingNumber = Text("", "rating-number", value);
            IconButton("info", "About this level", ShowLevelInfo, right).name = "info-button";
            content = Box("content", safe); content.name = "gameplay-content";
            var stats = Box("row counter", content);
            homes = Text("", "home-progress", stats);
            var collectionPill = Box("collection-pill", stats);
            Picture("flower", "collection-flower", collectionPill);
            collection = Text("", "collection-count", collectionPill);
            stage = Box("board-stage", content); stage.name = "board-stage";
            board = Box("board", stage); board.name = "garden";
            pieceInspector = new PieceInspector(root, board, () => Ready && !Busy && overlay == null && intro == null && !CompletionPending);
            var dock = Box("play-dock", content); dock.name = "play-dock";
            status = Text("", "status", dock); status.name = "status";
            var actions = Box("row actions", dock); actions.name = "game-actions";
            undo = Button("Undo", Undo, actions, "action", null); undo.name = "undo";
            hint = IconButton("hint-bulb", "Show the next move", Hint, actions); hint.name = "hint"; hint.AddToClassList("hint-action");
            next = Button("Next level", AdvanceNextLevel, actions, "action primary"); next.name = "next";
            allLevels = Button("All levels", ShowLevelPicker, actions, "action primary"); allLevels.name = "all-levels";
            Button("Retry", Retry, actions).name = "retry";
            taps = Text("", "play-caption", dock); taps.name = "play-caption";
            stage.RegisterCallback<GeometryChangedEvent>(_ => ResizeBoard());
            root.RegisterCallback<GeometryChangedEvent>(_ => ApplySafeArea());
            root.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Escape) { if (intro == null && Ready && !cloudBusy) { if (overlay?.name == "sign-in-dialog") PlayAsGuest(); else if (overlay != null) CloseOverlay(); else ShowOptions(); } e.StopPropagation(); } });
            audioSource = gameObject.GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            Feedback = new GardenFeedback(transform, audioSource); Feedback.Apply(Campaign.data);
            Mount(); Save();
            if (!sessionSaveDirectory.Contains("BloomSmoke-")) StartCloud();
            if (!launchIntroShown)
            {
                launchIntroShown = true;
                intro = new BloomIntro(root, Campaign.data.reducedMotion, () => Feedback.Play(GardenCue.Bloom));
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (runSmoke && GetComponent<RuntimeSmoke>() == null) gameObject.AddComponent<RuntimeSmoke>();
#endif
                yield return intro.Play();
                intro.Dispose(); intro = null;
            }
            Ready = true;
            ReminderForeground();
            bool showAccountOnLaunch = !sessionSaveDirectory.Contains("BloomSmoke-");
#if UNITY_EDITOR
            showAccountOnLaunch |= Environment.GetCommandLineArgs().Contains("--bloom-account-ui");
            showAccountOnLaunch |= UnityEditor.SessionState.GetString("BloomBounce.AuditStage", "") == "accounts";
#endif
            if (showAccountOnLaunch) ShowLaunchAccount();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (runSmoke && GetComponent<RuntimeSmoke>() == null) gameObject.AddComponent<RuntimeSmoke>();
#endif
        }
        static void Classes(VisualElement e, string classes) { foreach (var cls in classes.Split(' ')) if (cls.Length > 0) e.AddToClassList(cls); }
        static VisualElement Box(string classes, VisualElement parent) { var e = new VisualElement(); Classes(e, classes); parent.Add(e); return e; }
        static Label Text(string text, string classes, VisualElement parent) { var e = new Label(text) { pickingMode = PickingMode.Ignore }; Classes(e, classes); parent.Add(e); return e; }
        Button Button(string text, Action action, VisualElement parent, string classes = "action", GardenCue? cue = GardenCue.Ui)
        {
            var e = new Button(() => { action(); if (cue.HasValue) Feedback?.Play(cue.Value); }) { text = text };
            Classes(e, classes); parent.Add(e); return e;
        }
        static Image Picture(string name, string classes, VisualElement parent) { var image = new Image { image = ArtBank.Get(name), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; Classes(image, classes); parent.Add(image); return image; }
        Button IconButton(string icon, string label, Action action, VisualElement parent)
        {
            var button = Button("", action, parent, "icon-button"); button.tooltip = label;
            button.Add(new GardenIcon(icon)); return button;
        }
        void Save()
        {
            if (store == null || Campaign == null) return;
            if (!store.Write(Campaign.data) && status != null) status.text = store.LastError;
            QueueCloudSave();
        }
        public void SelectLevel(int index) { if (!Ready || !Campaign.IsUnlocked(index)) return; CancelTurn(); Campaign.Select(index); CloseOverlay(); Mount(); Save(); }
        void AdvanceNextLevel()
        {
            if (!Ready || state.outcome != "won" || Campaign.data.active >= Campaign.levels.Length - 1) return;
            SelectLevel(Campaign.data.active + 1);
        }
        void Mount()
        {
            lastThinkingTick = -1;
            friendshipNews = null;
            ClearCelebration();
            root.EnableInClassList("expanded-garden", Campaign.Board.size == 6);
            hintSolver = new Solver(Campaign.Board);
            hintId = null; state = Campaign.State; levelNumber.text = Campaign.Board.number.ToString();
            message = Campaign.Current.moves.Count == 0 ? LevelGuide.Intro(Campaign.Board) : OutcomeMessage();
            ResizeBoard(); Paint(state); UpdateControls();
        }
        void Update()
        {
            Feedback?.Tick(Time.unscaledDeltaTime);
            if (!appPaused && appFocused && Time.realtimeSinceStartupAsDouble >= nextIconRefresh)
            {
                nextIconRefresh = Time.realtimeSinceStartupAsDouble + 60;
                LauncherIcons.Refresh();
            }
            if (!Ready) return;
            TickCloud();
            if (!Busy && !appPaused && appFocused && overlay == null && Campaign.data.unopenedCards.Count > 0)
                RevealNextCard();
            TickMasteryClock();
            // Keep recent thinking time on disk even if Android kills the process without a pause callback.
            // This local checkpoint does not create a cloud write every thirty seconds.
            if (Time.realtimeSinceStartupAsDouble >= nextMetricsCheckpoint)
            {
                nextMetricsCheckpoint = Time.realtimeSinceStartupAsDouble + 30;
                if (Campaign.data.masteryEnabled && Campaign.Current.firstTry == FirstTry.Open &&
                    !appPaused && appFocused && store != null) store.Write(Campaign.data);
            }
            TickCompletion();
            foreach (var face in faces) face.Pose(Time.unscaledTime, Campaign.data.reducedMotion);
            if (Screen.safeArea != previousSafe) ApplySafeArea();
        }
        void TickMasteryClock()
        {
            if (!Campaign.data.masteryEnabled || appPaused || !appFocused || Busy || overlay != null ||
                state.outcome != "playing" || pieceInspector.Visible)
            {
                lastThinkingTick = -1;
                return;
            }
            double now = Time.realtimeSinceStartupAsDouble;
            if (lastThinkingTick >= 0) Campaign.CountActiveTime(now - lastThinkingTick);
            lastThinkingTick = now;
        }
        void TickCompletion()
        {
            if (celebration == null || overlay != null || appPaused || !appFocused) return;
            // A resumed frame can contain time spent outside the game. Drop that one delta,
            // then count real foreground time without extending the effect on slower devices.
            if (completionClockResumed) { completionClockResumed = false; return; }
            celebration.Tick(Time.unscaledDeltaTime, Campaign.data.reducedMotion);
            if (!celebration.Finished) return;
            int completed = completionLevel;
            ClearCelebration();
            if (Campaign.data.active == completed && state.outcome == "won") AdvanceNextLevel();
        }
        void ApplySafeArea()
        {
            previousSafe = Screen.safeArea;
            LayoutWithinSafeArea(previousSafe);
        }
        internal void LayoutWithinSafeArea(Rect pixels)
        {
            if (root == null || safe == null) return;
            float scale = root.resolvedStyle.width / Math.Max(1, Screen.width);
            if (!float.IsFinite(scale) || scale <= 0) return;
            var viewport = new Vector2(root.resolvedStyle.width, root.resolvedStyle.height);
            bool moved = (viewport - lastInsetViewport).sqrMagnitude > .25f ||
                Mathf.Abs(safe.style.paddingTop.value.value - (Screen.height - pixels.yMax) * scale) > .5f ||
                Mathf.Abs(safe.style.paddingBottom.value.value - pixels.y * scale) > .5f ||
                Mathf.Abs(safe.style.paddingLeft.value.value - pixels.x * scale) > .5f ||
                Mathf.Abs(safe.style.paddingRight.value.value - (Screen.width - pixels.xMax) * scale) > .5f;
            // Root geometry notifications also arrive after closing dialogs. An unchanged layout
            // must not cancel a fresh hold or dismiss the explanation the player is reading.
            if (moved) pieceInspector?.Cancel();
            lastInsetViewport = viewport;
            safe.style.paddingTop = (Screen.height - pixels.yMax) * scale;
            safe.style.paddingBottom = pixels.y * scale;
            safe.style.paddingLeft = pixels.x * scale;
            safe.style.paddingRight = (Screen.width - pixels.xMax) * scale;
            InsetDialog();
            ResizeBoard();
        }
        void InsetDialog()
        {
            if (overlay == null) return;
            const float gap = 16f;
            overlay.style.paddingTop = safe.style.paddingTop.value.value + gap;
            overlay.style.paddingBottom = safe.style.paddingBottom.value.value + gap;
            overlay.style.paddingLeft = safe.style.paddingLeft.value.value + gap;
            overlay.style.paddingRight = safe.style.paddingRight.value.value + gap;
        }
        void ResizeBoard()
        {
            if (stage == null || !float.IsFinite(stage.contentRect.height) || stage.contentRect.height <= 0 || stage.contentRect.width <= 0) return;
            // The board gets the space left AFTER the header and controls, including safe-area insets.
            float size = Mathf.Floor(Mathf.Min(stage.contentRect.width, stage.contentRect.height, 510));
            if (Mathf.Abs(boardSize - size) < .5f) return;
            boardSize = size; board.style.width = size; board.style.height = size;
            if (!Busy && state != null) Paint(state);
        }
        void TilePosition(VisualElement e, Point p, float inset = 2)
        {
            float cell = boardSize / Campaign.Board.size;
            e.style.position = Position.Absolute; e.style.left = p.x * cell + inset; e.style.top = p.y * cell + inset;
            e.style.width = cell - inset * 2; e.style.height = cell - inset * 2;
        }
        void PetPosition(VisualElement e, Vector2 p)
        {
            float cell = boardSize / Campaign.Board.size;
            e.style.left = (p.x + .06f) * cell; e.style.top = (p.y + .05f) * cell;
            e.style.width = cell * .88f; e.style.height = cell * .9f;
        }
        Point DisplayPosition(Pet p, GameState s)
        {
            var bad = s.bad.FirstOrDefault(v => v.id == p.id); if (bad == null) return p;
            var before = bad.phase == "drift" && s.frames.Count > 0 ? s.frames[0].pets : Rules.Replay(Campaign.Board, Campaign.Current.moves.Take(Math.Max(0, Campaign.Current.moves.Count - 1))).pets;
            return before.First(v => v.id == p.id);
        }
        void Paint(GameState s)
        {
            pieceInspector?.ResetTargets();
            board.Clear(); pets.Clear(); buds.Clear(); faces.Clear(); board.style.width = boardSize; board.style.height = boardSize;
            var b = Campaign.Board;
            var visiblePets = s.pets.Where(s.Active).ToDictionary(friend => friend.id, friend => DisplayPosition(friend, s));
            for (int y = 0; y < b.size; y++) for (int x = 0; x < b.size; x++)
            {
                var p = new Point(x, y); var tile = Box("tile", board); tile.name = "tile-" + x + "-" + y; TilePosition(tile, p); tile.pickingMode = PickingMode.Ignore;
                bool occupied = visiblePets.Values.Any(v => Point.Same(v, p));
                tile.EnableInClassList("occupied-tile", occupied);
                if (s.bad.Any(v => Point.Same(v, p))) tile.AddToClassList("danger");
                var pond = b.ponds.FirstOrDefault(v => Point.Same(v, p));
                if (pond != null) { Picture("pond", "terrain", tile); if (b.lilies.Any(v => Point.Same(v, p)) && !s.sunk.Contains(p.Key)) Picture("lily", "terrain", tile); if (!occupied) WaterBadge(pond.waters, tile); }
                if (b.rocks.Any(v => Point.Same(v, p))) Picture("rock", "terrain", tile);
                var current = b.currents.FirstOrDefault(v => Point.Same(v, p));
                if (current != null) { tile.AddToClassList("current"); if (!occupied) tile.Add(new BoardSymbol(current.dir,"arrow")); }
                var leaf = (b.plates ?? new Link[0]).FirstOrDefault(v => Point.Same(v, p));
                if (leaf != null)
                {
                    tile.AddToClassList("leaf-tile");
                    // A shared flower/switch is rendered once by the flower button below.
                    bool held = s.pets.Any(friend => s.Active(friend) && Point.Same(friend, p));
                    tile.EnableInClassList("leaf-pressed", held);
                    if (!b.buds.Any(v => Point.Same(v, p))) { tile.Add(new GardenGlyph(occupied ? "leaf-base" : "leaf", held)); if (!occupied) LeafBadge(leaf.link, tile); }
                }
                var gate = (b.gates ?? new Link[0]).FirstOrDefault(v => Point.Same(v, p));
                if (gate != null) { bool open = Rules.GateOpen(b, s, gate); tile.AddToClassList(open ? "gate-open" : "gate-closed"); tile.Add(new GardenGlyph("gate", open)); if (!occupied) LeafBadge(gate.link, tile); }
                var owner = b.pets.FirstOrDefault(v => Point.Same(v.home, p));
                if (owner != null) { Picture(CompanionLook.Home(owner.id,b.number), "home-image", tile); if (s.saved.Contains(owner.id)) tile.Add(new BoardSymbol("check","home-check")); }
                if (PieceHelp.Terrain(b, s, p) != null) pieceInspector.Add(tile, () => CompanionLook.Text(b,PieceHelp.Terrain(b, s, p)), null, GardenTypography.Terrain(b,p));
            }
            foreach (var bud in b.buds)
            {
                string id = bud.id; var button = Button("", () => PlayBud(id), board, "bud", null); button.name = "bud-" + id; TilePosition(button, bud);
                bool used = Rules.Spent(s, bud), dry = Rules.NeedsWater(bud) && !s.watered.Contains(id), occupied = visiblePets.Values.Any(p => Point.Same(p, bud));
                var leaf = (b.plates ?? new Link[0]).FirstOrDefault(v => Point.Same(v, bud));
                if (leaf != null)
                {
                    button.AddToClassList("leaf-bud");
                    var pad = new GardenGlyph("leaf-base", s.pets.Any(friend => s.Active(friend) && Point.Same(friend, bud))); pad.AddToClassList("leaf-base"); button.Add(pad);
                }
                VisualElement art;
                if (bud.bell) { var pot = new HoneyPot(used); if (openingHoneyId == id) pot.Pose(1); art = pot; art.AddToClassList("bud-image"); button.Add(art); button.AddToClassList("honey-bud"); }
                else if (bud.echo) { var rose = new RoseBloom(s.used.Count(v => v == id)); if (openingFlowerId == id) rose.Pose(1); art = rose; art.AddToClassList("bud-image"); button.Add(art); }
                else if (bud.thirsty && !used && openingFlowerId != id) { art = new ThirstyBud(!dry); art.AddToClassList("bud-image"); button.Add(art); }
                else { var flower = new BloomFlower(used,bud.thirsty); if(openingFlowerId==id)flower.Pose(1); art=flower; art.AddToClassList("bud-image"); button.Add(art); }
                buds[id] = art; art.style.opacity = occupied ? 0 : 1;
                if (bud.echo) { button.AddToClassList("echo-bud"); if (!occupied) Text(s.used.Count(v => v == id) + "/2", "echo-count", button); }
                if (leaf != null && !occupied) LeafBadge(leaf.link, button);
                if (!occupied) Text(id, "bud-label", button);
                pieceInspector.Add(button, () => CompanionLook.Text(b,PieceHelp.Flower(b, s, bud)), () => PlayBud(id), bud.bell?PieceAccent.Honey:bud.echo?PieceAccent.Echo:PieceAccent.Flower);
                if (hintId == id) button.AddToClassList("hinted");
            }
            foreach (var p in s.pets.Where(s.Active))
            {
                var pos = visiblePets[p.id]; var node = Box("pet", board); node.name = "pet-" + p.id; node.pickingMode = PickingMode.Ignore;
                if (b.ponds.Any(v => Point.Same(v, pos))) node.AddToClassList("on-water");
                if (b.currents.Any(v => Point.Same(v, pos))) node.AddToClassList("on-current");
                bool sad = s.bad.Any(v => v.id == p.id) || s.outcome == "failed" && s.bad.Count == 0;
                var face = new PetFace(p.id, sad, b.number); node.Add(face); face.Pose(Time.unscaledTime, Campaign.data.reducedMotion); faces.Add(face);
                var coveredBud = b.buds.FirstOrDefault(v => Point.Same(v, pos));
                if (coveredBud != null) node.Add(new OccupiedBud(coveredBud, s));
                var heldLeaf = b.plates.FirstOrDefault(v => Point.Same(v, pos));
                if (heldLeaf != null) LeafBadge(heldLeaf.link, node);
                var heldGate = b.gates.FirstOrDefault(v => Point.Same(v, pos));
                if (heldGate != null) LeafBadge(heldGate.link, node);
                var flow = b.currents.FirstOrDefault(v => Point.Same(v, pos));
                if (flow != null) node.Add(new BoardSymbol(flow.dir,"pet-current"));
                pieceInspector.Add(node, () => CompanionLook.Text(b,PieceHelp.Friend(b, s, p, pos)), null, GardenTypography.Friend(p.id,b.number));
                PetPosition(node, new Vector2(pos.x, pos.y)); pets[p.id] = node;
            }
            homes.text = s.saved.Count + " / " + b.pets.Length + " home";
        }
        void WaterBadge(string link, VisualElement parent)
        {
            var badge = Box("water-badge", parent); badge.pickingMode = PickingMode.Ignore;
            badge.Add(new GardenIcon("drop")); Text(link, "water-letter", badge);
        }
        void LeafBadge(string link, VisualElement parent)
        {
            var badge = Box("leaf-badge", parent); badge.pickingMode = PickingMode.Ignore;
            badge.Add(new GardenIcon("leaf")); Text(link, "leaf-number", badge);
        }
        void HideTravelDecor(IEnumerable<Pet> from, IEnumerable<Pet> to)
        {
            // Hide direction markers during hops; restore them at the final landing.
            foreach (var pet in pets.Values) foreach (var label in pet.Query<Label>().ToList()) label.style.visibility = Visibility.Hidden;
            foreach (var pet in pets.Values) foreach (var mark in pet.Query<BoardSymbol>().ToList()) mark.style.visibility = Visibility.Hidden;
            foreach (var pet in pets.Values) foreach (var badge in pet.Query(className:"leaf-badge").ToList()) badge.style.visibility = Visibility.Hidden;
            // The bud belongs to its square; it must never ride along with a hopping friend.
            foreach (var pet in pets.Values) foreach (var bud in pet.Query<OccupiedBud>().ToList()) bud.style.visibility = Visibility.Hidden;
            var cells = new HashSet<string>(from.Concat(to).Select(v => v.Key));
            foreach (var point in from.Concat(to)) cells.Add(point.x + "," + (point.y - 1));
            foreach (var cell in cells)
            {
                var tile = board.Q("tile-" + cell.Replace(',', '-'));
                if (tile == null) continue;
                foreach (var label in tile.Query<Label>().ToList()) label.style.visibility = Visibility.Hidden;
                foreach (var mark in tile.Query<BoardSymbol>().ToList()) mark.style.visibility = Visibility.Hidden;
                foreach (var badge in tile.Query(className: "leaf-badge").ToList()) badge.style.visibility = Visibility.Hidden;
                foreach (var badge in tile.Query(className: "water-badge").ToList()) badge.style.visibility = Visibility.Hidden;
                var home = tile.Q<Image>(className: "home-image"); if (home != null) home.style.opacity = .2f;
            }
            foreach (var bud in Campaign.Board.buds.Where(v => cells.Contains(v.Key)))
            {
                var button = board.Q<Button>("bud-" + bud.id);
                foreach (var label in button.Query<Label>().ToList()) label.style.visibility = Visibility.Hidden;
                foreach (var badge in button.Query(className: "leaf-badge").ToList()) badge.style.visibility = Visibility.Hidden;
                if (buds.TryGetValue(bud.id, out var art)) art.style.opacity = 0;
            }
        }
        void UpdateControls(bool celebrate = false)
        {
            bool won = !Busy && state.outcome == "won";
            undo.SetEnabled(Campaign.Current.moves.Count > 0); hint.SetEnabled(!Busy && state.outcome == "playing");
            hint.style.display = won ? DisplayStyle.None : DisplayStyle.Flex;
            next.style.display = won && Campaign.data.active < Campaign.levels.Length - 1 ? DisplayStyle.Flex : DisplayStyle.None;
            allLevels.style.display = won && Campaign.data.active == Campaign.levels.Length - 1 ? DisplayStyle.Flex : DisplayStyle.None;
            next.tooltip = "Play level " + (Campaign.Board.number + 1);
            content.EnableInClassList("completed", won);
            collection.text = Campaign.data.earned.Count + " / " + Campaign.levels.Length + " charms";
            ratingNumber.text = RatingLabel;
            int moves = Campaign.Current.moves.Count;
            taps.text = moves + (moves == 1 ? " move" : " moves") + "  \u00b7  Take your time";
            status.text = CompanionLook.Text(Campaign.Board,message); status.EnableInClassList("failed", !Busy && state.outcome == "failed"); status.EnableInClassList("won", won);
            if (!won) ClearCelebration();
            else if (celebrate && celebration == null)
            {
                board.style.opacity = .38f;
                completionLevel = Campaign.data.active;
                completionClockResumed = true;
                celebration = new BloomCelebration(stage, Campaign.data.reducedMotion);
            }
        }
        void ClearCelebration() { celebration?.Dispose(); celebration = null; completionLevel = -1; if (board != null) board.style.opacity = 1; }
        string OutcomeMessage()
        {
            if (state.outcome == "failed")
            {
                // Keep the recovery advice readable even when BOTH friends made an invalid landing.
                string reason = PieceHelp.FailureReason(Campaign.Board, state);
                return reason + (reason.Contains("Undo") ? "" : " Undo or retry.");
            }
            if (state.outcome == "won") return Campaign.data.earned.Count == Campaign.levels.Length ? "All " + Campaign.levels.Length + " gardens complete! Choose any level to play again." : "Everyone home! " + (friendshipNews ?? LevelGuide.Charm(Campaign.Board) + " collected.");
            var watered = state.events.LastOrDefault(e => e.type == "water");
            if (watered != null)
            {
                var bud = Campaign.Board.buds.First(v => v.id == watered.id);
                var friend = state.pets.FirstOrDefault(p => state.Active(p) && Point.Same(p, bud));
                string ready = "Bud " + bud.id + " has water.";
                return ready + (friend != null ? " Move " + friend.id + " to free it." : " It can bloom once a friend is beside it.");
            }
            foreach (var leaf in Campaign.Board.plates)
            {
                var keeper = state.pets.FirstOrDefault(p => state.Active(p) && Point.Same(p, leaf));
                if (keeper != null) return keeper.id + " is holding Leaf " + leaf.link + ". Gate " + leaf.link + " is open.";
            }
            if (Campaign.Board.gates.Length > 0 && Campaign.Current.moves.Count > 0)
            {
                var previous = Rules.Replay(Campaign.Board, Campaign.Current.moves.Take(Campaign.Current.moves.Count - 1));
                var closed = Campaign.Board.gates.FirstOrDefault(g => Rules.GateOpen(Campaign.Board, previous, g) && !Rules.GateOpen(Campaign.Board, state, g));
                if (closed != null) return "Leaf " + closed.link + " was released. Gate " + closed.link + " is closed.";
            }
            return "Your garden is ready to continue.";
        }
        void SetMessage(string text) { message = text; UpdateControls(); }
        public void PlayBud(string id)
        {
            if (!Ready || Busy || overlay != null || pieceInspector?.Pressed == true || pieceInspector?.Visible == true || state.outcome != "playing") return;
            var b = Campaign.Board; var bud = b.buds.FirstOrDefault(v => v.id == id); if (bud == null) return;
            TickMasteryClock();
            if (Rules.NeedsWater(bud) && !state.watered.Contains(id)) { Feedback.Play(GardenCue.Unavailable); SetMessage("Bud " + id + " is thirsty. Bloom beside the pond marked " + id + "."); return; }
            bool firstClear = !Campaign.IsCompleted(Campaign.data.active);
            var before = state; var after = Campaign.Play(id);
            if (after == null) { Feedback.Play(GardenCue.Unavailable); SetMessage(bud.bell ? PieceHelp.PotUnavailable(b, before, bud) : "Choose an unoccupied bud with blooms remaining directly beside a friend."); return; }
            friendshipNews = firstClear && after.outcome == "won" ? FriendshipNews() : null;
            state = after; hintId = null; Save();
            if (quickSound != null) { StopCoroutine(quickSound); quickSound = null; Feedback.CancelTurnSounds(); }
            Feedback.Vibrate();
            if (Campaign.data.reducedMotion) { Paint(state); message = OutcomeMessage(); UpdateControls(true); quickSound = StartCoroutine(CompactTurnSound(before, after)); return; }
            turn = StartCoroutine(AnimateTurn(before, after, id)); UpdateControls();
        }
        IEnumerator AnimateTurn(GameState before, GameState after, string id)
        {
            var activatedBud = Campaign.Board.buds.First(v => v.id == id);
            openingHoneyId = activatedBud.bell ? id : null;
            openingFlowerId = activatedBud.bell ? null : id;
            message = activatedBud.bell ? "A sweet scent invites friends closer." : activatedBud.echo ? (Rules.Spent(after, activatedBud) ? "The rose opens fully." : "The rose opens halfway. Its inner petals stay folded.") : "A flower opens.";
            Feedback.Play(activatedBud.bell ? GardenCue.HoneyOpen : GardenCue.Bloom);
            var shown = before.Clone(); shown.used.Add(id); Paint(shown);
            if (buds.TryGetValue(id, out var blossom))
            {
                if (blossom is HoneyPot pot)
                {
                    float cell = boardSize / Campaign.Board.size;
                    var source = new Vector2((activatedBud.x + .5f) * cell, (activatedBud.y + .35f) * cell);
                    var targets = before.pets.Where(p => before.Active(p) && Rules.Affects(activatedBud, p)).Select(p => new Vector2((p.x + .5f) * cell, (p.y + .5f) * cell)).ToList();
                    activeScent = new HoneyScent(source, targets, cell); board.Add(activeScent);
                    for (float t = 0; t < .55f; t += Time.unscaledDeltaTime) { pot.Pose(t / .2f); activeScent.Pose(t / .55f); yield return null; }
                    pot.Pose(1); activeScent.RemoveFromHierarchy(); activeScent = null;
                }
                else if (blossom is RoseBloom rose)
                {
                    for (float t = 0; t < .6f; t += Time.unscaledDeltaTime) { rose.Pose(t / .6f); yield return null; }
                    rose.Pose(1);
                }
                else if(blossom is BloomFlower flower)
                {
                    for(float t=0;t<.5f;t+=Time.unscaledDeltaTime){flower.Pose(t/.5f);yield return null;}
                    flower.Pose(1);
                }
            }
            yield return WaterDrops(after.events.Where(e => e.type == "water" && e.phase == "bloom"), shown);
            Paint(shown);
            foreach (var frame in after.frames)
            {
                var from = shown.pets.Select(p => p.Clone()).ToList();
                bool moving = frame.pets.Any(p => !frame.bad.Any(v => v.id == p.id) && !Point.Same(p, from.First(v => v.id == p.id)));
                if (after.events.Any(e => (e.type == "stop" || e.type == "gate-stop") && e.phase == frame.phase)) Feedback.Play(GardenCue.Stone);
                if (moving)
                {
                    HideTravelDecor(from, frame.pets);
                    Feedback.Play(frame.phase == "push" ? GardenCue.Jump : GardenCue.Drift);
                    message = frame.phase == "push" ? (Campaign.Board.buds.First(v => v.id == id).bell ? "The sweet scent brings friends one square closer." : "The bloom gives a gentle push.") : "Follow the current, one square."; UpdateControls();
                    for (float t = 0; t < .34f; t += Time.unscaledDeltaTime)
                    {
                        float k = Mathf.SmoothStep(0, 1, t / .34f);
                        foreach (var p in frame.pets)
                        {
                            if (!pets.TryGetValue(p.id, out var node)) continue;
                            var start = from.First(v => v.id == p.id); var end = frame.bad.Any(v => v.id == p.id) ? start : p;
                            var position = Vector2.Lerp(new Vector2(start.x, start.y), new Vector2(end.x, end.y), k);
                            if (frame.phase == "push" && !Point.Same(start, end)) position.y -= Mathf.Sin(k * Mathf.PI) * .12f;
                            PetPosition(node, position);
                        }
                        yield return null;
                    }
                }
                if (frame.phase == "push" && frame.pets.Any(p =>
                    !frame.bad.Any(v => v.id == p.id) && !Point.Same(p, from.First(v => v.id == p.id)) &&
                    !Campaign.Board.ponds.Any(pond => Point.Same(pond, p)))) Feedback.Play(GardenCue.Land);
                if (frame.sunk.Count > shown.sunk.Count) Feedback.Play(GardenCue.Lily);
                if (frame.saved.Count > shown.saved.Count && after.outcome != "won") Feedback.Play(GardenCue.Home);
                shown.pets = frame.pets.Select(p => p.Clone()).ToList(); shown.saved = new List<string>(frame.saved); shown.sunk = new List<string>(frame.sunk); shown.bad = new List<Failure>(frame.bad); shown.frames = after.frames;
                Paint(shown);
                yield return WaterDrops(after.events.Where(e => e.type == "water" && e.phase == frame.phase), shown);
            }
            openingHoneyId = null; openingFlowerId = null; Paint(after); turn = null; message = OutcomeMessage(); UpdateControls(true); if (after.outcome == "won") Feedback.Play(GardenCue.Complete); ReactToTurn(before, after);
        }
        IEnumerator CompactTurnSound(GameState before, GameState after)
        {
            Feedback.Play(Campaign.Board.buds.First(v => v.id == after.used.Last()).bell ? GardenCue.HoneyOpen : GardenCue.Bloom); yield return new WaitForSecondsRealtime(.14f);
            if (after.events.Any(e => e.type == "push" && !after.bad.Any(b => b.id == e.id && b.phase == "push")))
            { Feedback.Play(GardenCue.Jump); yield return new WaitForSecondsRealtime(.24f); }
            if (after.events.Any(e => e.type == "stop" || e.type == "gate-stop")) { Feedback.Play(GardenCue.Stone); yield return new WaitForSecondsRealtime(.1f); }
            if (after.events.Any(e => e.type == "water")) { Feedback.Play(GardenCue.Water); yield return new WaitForSecondsRealtime(.12f); }
            if (after.events.Any(e => e.type == "drift" && !after.bad.Any(b => b.id == e.id && b.phase == "drift")))
            { Feedback.Play(GardenCue.Drift); yield return new WaitForSecondsRealtime(.15f); }
            if (after.sunk.Count > before.sunk.Count) Feedback.Play(GardenCue.Lily);
            if (after.outcome == "won") Feedback.Play(GardenCue.Complete);
            else if (after.saved.Count > before.saved.Count) Feedback.Play(GardenCue.Home);
            ReactToTurn(before, after); quickSound = null;
        }
        void ReactToTurn(GameState before, GameState after)
        {
            if (after.outcome == "failed") Feedback.React(false);
            else if (after.saved.Count > before.saved.Count) Feedback.React(true, CompanionLook.Name(after.saved.Except(before.saved).First(),Campaign.Board.number));
        }
        IEnumerator WaterDrops(IEnumerable<TurnEvent> events, GameState shown)
        {
            foreach (var water in events)
            {
                Feedback.Play(GardenCue.Water);
                float cell = boardSize / Campaign.Board.size;
                var covered = board.Q<OccupiedBud>("occupied-bud-" + water.id);
                var start = new Vector2((water.from.x + .5f) * cell, (water.from.y + .5f) * cell);
                var target = covered != null ? board.WorldToLocal(covered.BlossomWorld) : buds[water.id] is ThirstyBud dryBud ? board.WorldToLocal(dryBud.BlossomWorld) : new Vector2((water.to.x + .5f) * cell, (water.to.y + .42f) * cell);
                var drop = Box("drop", board); drop.name = "watering-drop"; drop.userData = target; drop.pickingMode = PickingMode.Ignore;
                for (float t = 0; t < .42f; t += Time.unscaledDeltaTime)
                {
                    float k = Mathf.Clamp01(t / .42f);
                    var position = Vector2.Lerp(start, target, k) - Vector2.up * (.22f * cell * Mathf.Sin(k * Mathf.PI));
                    drop.style.left = position.x - 6; drop.style.top = position.y - 8;
                    yield return null;
                }
                drop.RemoveFromHierarchy(); if (!shown.watered.Contains(water.id)) shown.watered.Add(water.id);
                // Show the bud changing from thirsty to fresh while the friend is still in place.
                Paint(shown);
                var fresh = board.Q<OccupiedBud>("occupied-bud-" + water.id);
                var art = fresh != null ? fresh.Art : buds[water.id];
                var reviving = art as ThirstyBud; reviving?.PoseWater(0);
                var ring = Box("water-ring", board); ring.pickingMode = PickingMode.Ignore;
                for (float t = 0; t < .24f; t += Time.unscaledDeltaTime)
                {
                    float k = Mathf.Clamp01(t / .24f), radius = cell * Mathf.Lerp(.04f, .11f, k);
                    ring.style.left = target.x - radius; ring.style.top = target.y - radius;
                    ring.style.width = ring.style.height = radius * 2; ring.style.opacity = 1 - k;
                    float size = 1 + .12f * Mathf.Sin(k * Mathf.PI); art.style.scale = new Scale(new Vector3(size, size, 1));
                    reviving?.PoseWater(Mathf.SmoothStep(0,1,k));
                    yield return null;
                }
                reviving?.PoseWater(1); art.style.scale = new Scale(Vector3.one); ring.RemoveFromHierarchy();
            }
        }
        void CancelTurn() { openingHoneyId = null; openingFlowerId = null; activeScent?.RemoveFromHierarchy(); activeScent = null; pieceInspector?.Cancel(); if (turn != null) StopCoroutine(turn); turn = null; if (quickSound != null) StopCoroutine(quickSound); quickSound = null; Feedback?.CancelTurnSounds(); }
        public void Undo() { if (!Ready) return; bool changed = Campaign.Current.moves.Count > 0; CancelTurn(); Campaign.Undo(); state = Campaign.State; hintId = null; message = "Move undone. Try another move."; Paint(state); UpdateControls(); Save(); if (changed) Feedback.Play(GardenCue.Undo); }
        public void Retry() { if (!Ready) return; CancelTurn(); Campaign.Retry(); Mount(); Save(); }
        public void Hint()
        {
            pieceInspector?.Cancel();
            if (!Ready || Busy || overlay != null || state.outcome != "playing") return;
            hintId = hintSolver.NextBloom(state);
            if (hintId == null)
            {
                Paint(state); SetMessage(Campaign.RouteFeedback()); return;
            }
            // Reveal one valid next bloom immediately; the player still makes the move.
            // Keep the legacy hint field/save schema compatible with existing progress.
            Campaign.RevealHint();
            var next = Campaign.Board.buds.First(v => v.id == hintId);
            message = next.bell ? "Open pot " + hintId + " next." : next.echo ? "Open rose " + hintId + (state.used.Contains(hintId) ? " fully next." : " halfway next.") : "Bloom " + hintId + " next.";
            Paint(state); UpdateControls(); Save();
        }
        VisualElement Dialog(string heading, string name)
        {
            lastThinkingTick = -1;
            pieceInspector?.Cancel();
            CloseOverlay();
            modalFocusReturn = root.panel?.focusController.focusedElement as VisualElement;
            overlay = Box("overlay", root); overlay.name = name;
            InsetDialog();
            overlay.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
            overlay.RegisterCallback<PointerUpEvent>(e => e.StopPropagation());
            safe.SetEnabled(false);
            var dialog = Box("dialog", overlay);
            var headingRow = Box("dialog-heading", dialog);
            Text(heading, "dialog-title", headingRow);
            var close = IconButton("close", "Close", () => { if (!cloudBusy) CloseOverlay(); }, headingRow); close.name = "close-dialog";
            var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.AddToClassList("dialog-scroll");
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Auto;
            LevelDropdown.StyleScrollBar(scroll.verticalScroller);
            scroll.contentContainer.AddToClassList("dialog-content"); dialog.Add(scroll);
            close.Focus(); return scroll.contentContainer;
        }
        public void CloseOverlay()
        {
            if (revealingCard != null)
            {
                Campaign.data.unopenedCards.Remove(revealingCard);
                revealingCard = null;
                Save();
            }
            if (overlay != null) completionClockResumed = true;
            overlay?.RemoveFromHierarchy(); overlay = null; safe?.SetEnabled(true);
            if (modalFocusReturn?.panel != null) modalFocusReturn.Focus(); modalFocusReturn = null;
        }
        void Setting(VisualElement parent, string label, string icon, bool value, Action<bool> change)
        {
            var toggle = new Toggle(label) { name = "setting-" + icon, value = value };
            toggle.AddToClassList("settings-toggle"); toggle.Insert(0, new GardenIcon(icon));
            var input = toggle.Q(className: "unity-base-field__input");
            var knob = Box("switch-knob", input); knob.pickingMode = PickingMode.Ignore;
            var stateLabel = Text(value ? "On" : "Off", "switch-state", toggle);
            toggle.EnableInClassList("is-on", value); toggle.tooltip = label + (value ? ": On" : ": Off");
            toggle.RegisterValueChangedCallback(e =>
            {
                toggle.EnableInClassList("is-on", e.newValue); stateLabel.text = e.newValue ? "On" : "Off";
                toggle.tooltip = label + (e.newValue ? ": On" : ": Off"); change(e.newValue); Feedback.Play(GardenCue.Ui); Save();
            });
            parent.Add(toggle);
        }
        public void ShowOptions()
        {
            if (!Ready) return; if (Busy) FinishTurn();
            var dialog = Dialog("Settings", "settings-dialog");
            Setting(dialog, "Music", "music", Campaign.data.music, value => { Campaign.data.music = value; Feedback.Apply(Campaign.data); });
            Setting(dialog, "Sound", "sound", Campaign.data.sound, value => { Campaign.data.sound = value; Feedback.Apply(Campaign.data); });
            Setting(dialog, "Voice", "voice", Campaign.data.voice, value => { Campaign.data.voice = value; Feedback.Apply(Campaign.data); if (value) Feedback.React(true); });
            Setting(dialog, "Vibration", "vibration", Campaign.data.vibration, value => { Campaign.data.vibration = value; Feedback.Apply(Campaign.data); if (value) Feedback.Vibrate(); });
            Text("Voice is the friends' little cheers and oops!", "settings-note", dialog);
            Setting(dialog, "Less motion", "motion", Campaign.data.reducedMotion, value => { Campaign.data.reducedMotion = value; });
            var restart = Button("Restart level", () => { CloseOverlay(); Retry(); }, dialog, "action primary settings-action"); restart.name = "restart-level";
            Button("Choose level", ShowLevelPicker, dialog, "action settings-action").name = "choose-level";
            Button("My cards", ShowAlbum, dialog, "action settings-action").name = "album-button";
            Button("Garden IQ  " + RatingLabel, ShowMastery, dialog, "action settings-action").name = "mastery-button";
            Button("Play with friends", () => ShowFriends(), dialog, "action settings-action").name = "friends-button";
            Button("Garden reminders", ShowReminders, dialog, "action settings-action").name = "reminders-button";
            Button("Account & cloud save", ShowAccount, dialog, "action settings-action").name = "account-button";
#if UNITY_IOS && !UNITY_EDITOR
            Button("Pip's app icon", ShowIconChoices, dialog, "action settings-action").name = "app-icon-button";
#endif
            Text("Developed by Rajesh Jakkawar", "settings-credit", dialog).name = "developer-credit";
        }
        public void ShowLevelPicker()
        {
            if (!Ready) return; if (Busy) FinishTurn();
            var dialog = Dialog("Choose a level", "levels-dialog");
            Text(Campaign.data.earned.Count + " / " + Campaign.levels.Length + " levels completed", "level-progress", dialog).name = "completed-levels-count";
            Text("Finish a garden to open the next. Completed gardens are yours to replay.", "dialog-subtitle", dialog);
            LevelDropdown picker = null;
            Button play = null;
            Action updateLabel = () => {
                int index = picker.SelectedIndex;
                play.text = Campaign.IsCompleted(index) ? "Replay level " + (index + 1) :
                    Campaign.data.progress.First(p => p.id == Campaign.levels[index].id).moves.Count > 0 ? "Continue level " + (index + 1) : "Play level " + (index + 1);
            };
            picker = new LevelDropdown(Campaign, () => { updateLabel(); Feedback.Play(GardenCue.Ui); }); dialog.Add(picker);
            play = Button("", () => SelectLevel(picker.SelectedIndex), dialog, "action primary settings-action"); play.name = "play-selected-level";
            updateLabel();
            Button("Challenge a friend", () => ShowFriends(picker.SelectedIndex), dialog, "action settings-action").name = "level-share";
            int nextUnfinished = Campaign.NextUnfinished;
            if (nextUnfinished >= 0 && nextUnfinished != Campaign.data.active)
                Button("Continue journey \u00b7 Level " + (nextUnfinished + 1), () => SelectLevel(nextUnfinished), dialog, "action settings-action").name = "continue-journey";
            picker.FitToDialog(dialog.GetFirstAncestorOfType<ScrollView>(), overlay);
        }
        public void ShowLevelInfo()
        {
            if (!Ready) return; if (Busy) FinishTurn();
            var b = Campaign.Board;
            var dialog = Dialog("Level " + b.number, "level-info-dialog");
            Text(LevelGuide.ShortName(b), "dialog-subtitle", dialog);
            Text("Hold to explore", "guide-title", dialog);
            Text(PieceHelp.HowTo, "guide-copy inspect-instruction", dialog).name = "inspect-instruction";
            var focus = Box("level-focus", dialog);
            Text(LevelGuide.FocusTitle(b), "guide-title", focus).name = "level-focus-title";
            Text(CompanionLook.Text(b,LevelGuide.FocusText(b)), "guide-copy", focus).name = "level-focus-copy";
            Button("Garden IQ  " + RatingLabel, ShowMastery, dialog, "action settings-action").name = "info-garden-iq";
            var route = Button("Check my route", () => { CloseOverlay(); SetMessage(Campaign.RouteFeedback()); }, dialog, "action settings-action");
            route.name = "check-route"; route.SetEnabled(state.outcome == "playing");
            Button("Let's play", CloseOverlay, dialog, "action primary settings-action").name = "info-play";
        }
        void FinishTurn() { if (!Ready || Campaign == null) return; bool finishing = Busy; CancelTurn(); state = Campaign.State; Paint(state); message = OutcomeMessage(); UpdateControls(finishing); }
        void UpdateScreenTimeout(bool gameActive)
        {
            if (Application.isMobilePlatform)
                Screen.sleepTimeout = gameActive && appFocused && !appPaused
                    ? SleepTimeout.NeverSleep
                    : SleepTimeout.SystemSetting;
        }
        void OnApplicationPause(bool paused)
        {
            if (!appPaused && appFocused) LauncherIcons.Refresh();
            lastThinkingTick = -1;
            appPaused = paused;
            UpdateScreenTimeout(isActiveAndEnabled);
            if (!paused) completionClockResumed = true;
            Feedback?.SetPaused(appPaused || !appFocused);
            if (paused) { intro?.FinishForBackground(); FinishTurn(); Save(); reminders?.Schedule(Campaign); }
            else ReminderForeground();
        }
        void OnApplicationFocus(bool focused)
        {
#if UNITY_EDITOR
            // The isolated fixture explicitly simulates foreground/background transitions.
            // A desktop tool taking focus must not cancel the fixture's simulated phone touch.
            if (!focused && GetComponent<RuntimeSmoke>()?.KeepForegroundForChecks == true) return;
#endif
            if (!appPaused && appFocused && !focused) LauncherIcons.Refresh();
            lastThinkingTick = -1;
            appFocused = focused;
            UpdateScreenTimeout(isActiveAndEnabled);
            if (focused) { completionClockResumed = true; LauncherIcons.Refresh(); }
            Feedback?.SetPaused(appPaused || !appFocused);
            if (!focused) { pieceInspector?.Cancel(); Save(); }
        }
        void OnApplicationQuit()
        {
            UpdateScreenTimeout(false);
            Save();
            reminders?.Schedule(Campaign);
        }
        void OnDisable()
        {
            UpdateScreenTimeout(false);
            // Unity invokes this before a script reload. Save the committed turn before
            // releasing the UI; OnEnable rebuilds it from that save after the reload.
            Save();
            ReleaseRuntime();
        }
        void ReleaseRuntime()
        {
            ++cloudGeneration; cloud = null; cloudBusy = false; syncRunning = false;
            Ready = false;
            pieceInspector?.Dispose(); pieceInspector = null;
            StopAllCoroutines(); turn = null; quickSound = null;
            ClearCelebration();
            intro?.Dispose(); intro = null;
            root?.Clear(); root = null; overlay = null; revealingCard = null;
            pets.Clear(); buds.Clear(); faces.Clear();
            if (document != null) document.panelSettings = null;
            if (audioSource != null) audioSource.Stop();
            Feedback?.Dispose(); Feedback = null;
            if (panel != null) Destroy(panel); panel = null;
            Campaign = null; store = null; state = null; reminders = null;
            previousSafe = default;
        }
        void OnDestroy() { ReleaseRuntime(); }
    }
}
