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
    public sealed class BloomGame : MonoBehaviour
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
        Label levelNumber, collection, homes, status, taps;
        Button undo, hint, next, allLevels;
        BloomCelebration celebration;
        int completionLevel = -1;
        bool appPaused, appFocused = true, completionClockResumed;
        VisualElement modalFocusReturn;
        readonly Dictionary<string, VisualElement> pets = new Dictionary<string, VisualElement>();
        readonly List<PetFace> faces = new List<PetFace>();
        readonly Dictionary<string, Image> buds = new Dictionary<string, Image>();
        Coroutine turn, quickSound;
        GameState state;
        float boardSize = 340;
        string hintId, message;
        AudioSource audioSource;
        public GardenFeedback Feedback { get; private set; }
        Rect previousSafe;
        // Hot reload preserves this string so isolated checks keep their temporary save.
        string sessionSaveDirectory;

        void OnEnable()
        {
            if (Application.isPlaying) StartCoroutine(Initialize());
        }
        IEnumerator Initialize()
        {
            Ready = false;
            Application.targetFrameRate = 60;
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
            store = new SaveStore(sessionSaveDirectory);
            Campaign = new Campaign(levels, store.Load());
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
            safe = Box("safe", root); safe.name = "safe-area";
            var header = Box("game-header", safe); header.name = "game-header";
            IconButton("gear", "Settings", ShowOptions, header).name = "settings-button";
            var levelHeading = Button("", ShowLevelPicker, header, "level-heading"); levelHeading.name = "level-heading"; levelHeading.tooltip = "Choose a level";
            Text("LEVEL", "level-eyebrow", levelHeading);
            levelNumber = Text("", "level-number", levelHeading); levelNumber.name = "level-number";
            IconButton("info", "About this level", ShowLevelInfo, header).name = "info-button";
            content = Box("content", safe); content.name = "gameplay-content";
            var stats = Box("row counter", content);
            homes = Text("", "home-progress", stats);
            var collectionPill = Box("row collection-pill", stats);
            Picture("flower", "collection-flower", collectionPill);
            collection = Text("", "small", collectionPill);
            stage = Box("board-stage", content); stage.name = "board-stage";
            board = Box("board", stage); board.name = "garden";
            var dock = Box("play-dock", content); dock.name = "play-dock";
            status = Text("", "status", dock); status.name = "status";
            var actions = Box("row actions", dock); actions.name = "game-actions";
            undo = Button("Undo", Undo, actions, "action", null); undo.name = "undo";
            hint = Button("Hint", Hint, actions); hint.name = "hint";
            next = Button("Next level →", AdvanceNextLevel, actions, "action primary"); next.name = "next";
            allLevels = Button("All levels", ShowLevelPicker, actions, "action primary"); allLevels.name = "all-levels";
            Button("Retry", Retry, actions).name = "retry";
            taps = Text("", "play-caption", dock); taps.name = "play-caption";
            stage.RegisterCallback<GeometryChangedEvent>(_ => ResizeBoard());
            root.RegisterCallback<GeometryChangedEvent>(_ => ApplySafeArea());
            root.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Escape) { if (intro != null) intro.Skip(); else if (Ready) { if (overlay != null) CloseOverlay(); else ShowOptions(); } e.StopPropagation(); } });
            audioSource = gameObject.GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            Feedback = new GardenFeedback(transform, audioSource); Feedback.Apply(Campaign.data);
            Mount(); Save();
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
        }
        public void SelectLevel(int index) { if (!Ready || index < 0 || index >= Campaign.levels.Length) return; CancelTurn(); Campaign.Select(index); CloseOverlay(); Mount(); Save(); }
        void AdvanceNextLevel()
        {
            if (!Ready || state.outcome != "won" || Campaign.data.active >= Campaign.levels.Length - 1) return;
            SelectLevel(Campaign.data.active + 1);
        }
        void Mount()
        {
            ClearCelebration();
            hintId = null; state = Campaign.State; levelNumber.text = Campaign.Board.number.ToString();
            message = Campaign.Current.moves.Count == 0 ? Campaign.Board.intro : OutcomeMessage();
            ResizeBoard(); Paint(state); UpdateControls();
        }
        void Update()
        {
            Feedback?.Tick(Time.unscaledDeltaTime);
            if (!Ready) return;
            TickCompletion();
            foreach (var face in faces) face.Pose(Time.unscaledTime, Campaign.data.reducedMotion);
            if (Screen.safeArea != previousSafe) ApplySafeArea();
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
            if (root == null || safe == null) return;
            previousSafe = Screen.safeArea;
            float scale = root.resolvedStyle.width / Math.Max(1, Screen.width);
            safe.style.paddingTop = (Screen.height - previousSafe.yMax) * scale;
            safe.style.paddingBottom = previousSafe.y * scale;
            safe.style.paddingLeft = previousSafe.x * scale;
            safe.style.paddingRight = (Screen.width - previousSafe.xMax) * scale;
            ResizeBoard();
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
            board.Clear(); pets.Clear(); buds.Clear(); faces.Clear(); board.style.width = boardSize; board.style.height = boardSize;
            var b = Campaign.Board;
            for (int y = 0; y < b.size; y++) for (int x = 0; x < b.size; x++)
            {
                var p = new Point(x, y); var tile = Box("tile", board); TilePosition(tile, p); tile.pickingMode = PickingMode.Ignore;
                if (s.bad.Any(v => Point.Same(v, p))) tile.AddToClassList("danger");
                var pond = b.ponds.FirstOrDefault(v => Point.Same(v, p));
                if (pond != null) { Picture("pond", "terrain", tile); if (b.lilies.Any(v => Point.Same(v, p)) && !s.sunk.Contains(p.Key)) Picture("lily", "terrain", tile); Text("Water " + pond.waters, "water-name", tile); }
                if (b.rocks.Any(v => Point.Same(v, p))) Picture("rock", "terrain", tile);
                var current = b.currents.FirstOrDefault(v => Point.Same(v, p));
                if (current != null) { tile.AddToClassList("current"); Text(current.dir == "up" ? "↑" : current.dir == "down" ? "↓" : current.dir == "left" ? "←" : "→", "arrow", tile); }
                var owner = b.pets.FirstOrDefault(v => Point.Same(v.home, p));
                if (owner != null) { Picture(owner.id.ToLowerInvariant() + "-home", "home-image", tile); Text(owner.id + " home", "tile-name", tile); if (s.saved.Contains(owner.id)) Text("✓", "home-check", tile); }
            }
            foreach (var bud in b.buds)
            {
                string id = bud.id; var button = Button("", () => PlayBud(id), board, "bud", null); button.name = "bud-" + id; TilePosition(button, bud);
                bool used = s.used.Contains(id), dry = bud.thirsty && !s.watered.Contains(id), occupied = s.pets.Any(p => s.Active(p) && Point.Same(p, bud));
                var art = Picture(used ? "flower" : dry ? "thirsty" : "bud", "bud-image", button); buds[id] = art; art.style.opacity = occupied ? .18f : 1;
                if (!occupied) Text(id, "bud-label", button);
                if (bud.thirsty && !used && !occupied) Text(dry ? "Thirsty" : "Watered", "bud-state", button);
                button.tooltip = (occupied ? "Occupied" : used ? "Open flower" : dry ? "Thirsty bud" : "Bloom bud") + " " + id;
                if (hintId == id) button.AddToClassList("hinted");
            }
            foreach (var p in s.pets.Where(s.Active))
            {
                var pos = DisplayPosition(p, s); var node = Box("pet", board); node.pickingMode = PickingMode.Ignore;
                if (b.ponds.Any(v => Point.Same(v, pos))) node.AddToClassList("on-water");
                if (b.currents.Any(v => Point.Same(v, pos))) node.AddToClassList("on-current");
                bool sad = s.bad.Any(v => v.id == p.id) || s.outcome == "failed" && s.bad.Count == 0;
                var face = new PetFace(p.id, sad); node.Add(face); face.Pose(Time.unscaledTime, Campaign.data.reducedMotion); faces.Add(face);
                Text(p.id, "pet-name", node); PetPosition(node, new Vector2(pos.x, pos.y)); pets[p.id] = node;
            }
            homes.text = s.saved.Count + " / " + b.pets.Length + " home";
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
            taps.text = Campaign.Current.moves.Count + " blooms  ·  Take your time";
            status.text = message; status.EnableInClassList("failed", !Busy && state.outcome == "failed"); status.EnableInClassList("won", won);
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
                string reason = state.bad.Count > 0 ? state.bad[0].reason : state.reason;
                return reason + (reason.Contains("Undo") ? "" : " Undo or retry.");
            }
            if (state.outcome == "won") return Campaign.data.earned.Count == Campaign.levels.Length ? "All 12 gardens complete! Choose any level to play again." : "Everyone home! " + Campaign.Board.charm + " collected.";
            return "Your garden is ready to continue.";
        }
        void SetMessage(string text) { message = text; UpdateControls(); }
        public void PlayBud(string id)
        {
            if (!Ready || Busy || overlay != null || state.outcome != "playing") return;
            var b = Campaign.Board; var bud = b.buds.FirstOrDefault(v => v.id == id); if (bud == null) return;
            if (bud.thirsty && !state.watered.Contains(id)) { Feedback.Play(GardenCue.Unavailable); SetMessage("Bud " + id + " is thirsty. Make a ripple at the pond marked Water " + id + "."); return; }
            var before = state; var after = Campaign.Play(id);
            if (after == null) { Feedback.Play(GardenCue.Unavailable); SetMessage("Choose an unused, unoccupied bud directly beside a friend."); return; }
            state = after; hintId = null; Save();
            if (quickSound != null) { StopCoroutine(quickSound); quickSound = null; Feedback.CancelTurnSounds(); }
            Feedback.Vibrate();
            if (Campaign.data.reducedMotion) { Paint(state); message = OutcomeMessage(); UpdateControls(true); quickSound = StartCoroutine(CompactTurnSound(before, after)); return; }
            turn = StartCoroutine(AnimateTurn(before, after, id)); UpdateControls();
        }
        IEnumerator AnimateTurn(GameState before, GameState after, string id)
        {
            message = "A flower opens…"; Feedback.Play(GardenCue.Bloom);
            var shown = before.Clone(); shown.used.Add(id); Paint(shown);
            if (buds.TryGetValue(id, out var blossom))
                for (float t = 0; t < .24f; t += Time.unscaledDeltaTime) { float k = Mathf.Lerp(.75f, 1, Mathf.Clamp01(t / .24f)); blossom.style.scale = new Scale(new Vector3(k, k, 1)); yield return null; }
            yield return WaterDrops(after.events.Where(e => e.type == "water" && e.phase == "bloom"), shown);
            Paint(shown);
            foreach (var frame in after.frames)
            {
                var from = shown.pets.Select(p => p.Clone()).ToList();
                bool moving = frame.pets.Any(p => !frame.bad.Any(v => v.id == p.id) && !Point.Same(p, from.First(v => v.id == p.id)));
                if (after.events.Any(e => e.type == "stop" && e.phase == frame.phase)) Feedback.Play(GardenCue.Stone);
                if (moving)
                {
                    Feedback.Play(frame.phase == "push" ? GardenCue.Jump : GardenCue.Drift);
                    message = frame.phase == "push" ? "The bloom gives a gentle push." : "Follow the current, one square."; UpdateControls();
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
            Paint(after); turn = null; message = OutcomeMessage(); UpdateControls(true); if (after.outcome == "won") Feedback.Play(GardenCue.Complete); ReactToTurn(before, after);
        }
        IEnumerator CompactTurnSound(GameState before, GameState after)
        {
            Feedback.Play(GardenCue.Bloom); yield return new WaitForSecondsRealtime(.14f);
            if (after.events.Any(e => e.type == "push" && !after.bad.Any(b => b.id == e.id && b.phase == "push")))
            { Feedback.Play(GardenCue.Jump); yield return new WaitForSecondsRealtime(.24f); }
            if (after.events.Any(e => e.type == "stop")) { Feedback.Play(GardenCue.Stone); yield return new WaitForSecondsRealtime(.1f); }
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
            else if (after.saved.Count > before.saved.Count) Feedback.React(true, after.saved.Except(before.saved).First());
        }
        IEnumerator WaterDrops(IEnumerable<TurnEvent> events, GameState shown)
        {
            foreach (var water in events)
            {
                Feedback.Play(GardenCue.Water);
                var drop = Box("drop", board); drop.pickingMode = PickingMode.Ignore;
                for (float t = 0; t < .3f; t += Time.unscaledDeltaTime)
                {
                    float k = Mathf.Clamp01(t / .3f); float cell = boardSize / Campaign.Board.size;
                    drop.style.left = (Mathf.Lerp(water.from.x, water.to.x, k) + .5f) * cell - 6;
                    drop.style.top = (Mathf.Lerp(water.from.y, water.to.y, k) + .5f - .3f * Mathf.Sin(k * Mathf.PI)) * cell - 8;
                    yield return null;
                }
                drop.RemoveFromHierarchy(); if (!shown.watered.Contains(water.id)) shown.watered.Add(water.id);
            }
        }
        void CancelTurn() { if (turn != null) StopCoroutine(turn); turn = null; if (quickSound != null) StopCoroutine(quickSound); quickSound = null; Feedback?.CancelTurnSounds(); }
        public void Undo() { if (!Ready) return; bool changed = Campaign.Current.moves.Count > 0; CancelTurn(); Campaign.Undo(); state = Campaign.State; hintId = null; message = "Move undone. Try another bloom."; Paint(state); UpdateControls(); Save(); if (changed) Feedback.Play(GardenCue.Undo); }
        public void Retry() { if (!Ready) return; CancelTurn(); Campaign.Retry(); Mount(); Save(); }
        public void Hint()
        {
            if (!Ready || Busy || state.outcome != "playing") return;
            var solution = new Solver(Campaign.Board).Solve(state);
            if (solution.path == null) { SetMessage(Campaign.RouteFeedback()); return; }
            Campaign.Current.hint = Math.Min(3, Campaign.Current.hint + 1);
            if (Campaign.Current.hint == 1) message = Campaign.Board.hints[0];
            else if (Campaign.Current.hint == 2)
            {
                var move = Rules.Step(Campaign.Board, state, solution.path[0]);
                var pushes = move.events.Where(e => e.type == "push").Select(e => e.id + " " + (e.to.x > e.from.x ? "right" : e.to.x < e.from.x ? "left" : e.to.y > e.from.y ? "down" : "up")).ToArray();
                message = pushes.Length > 0 ? "Look for a bloom that moves " + string.Join(" and ", pushes) + "." : "Look for a useful bloom beside the friend waiting at the rock.";
            }
            else { hintId = solution.path[0]; message = "Try bud " + hintId + "."; Paint(state); }
            UpdateControls(); Save();
        }
        VisualElement Dialog(string heading, string name)
        {
            CloseOverlay();
            modalFocusReturn = root.panel?.focusController.focusedElement as VisualElement;
            overlay = Box("overlay", root); overlay.name = name;
            overlay.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
            overlay.RegisterCallback<PointerUpEvent>(e => e.StopPropagation());
            safe.SetEnabled(false);
            var dialog = Box("dialog", overlay);
            var headingRow = Box("dialog-heading", dialog);
            Text(heading, "dialog-title", headingRow);
            var close = IconButton("close", "Close", CloseOverlay, headingRow); close.name = "close-dialog";
            var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.AddToClassList("dialog-scroll");
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden; dialog.Add(scroll);
            close.Focus(); return scroll.contentContainer;
        }
        public void CloseOverlay()
        {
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
            Text("Make the garden feel like you.", "dialog-subtitle", dialog);
            Setting(dialog, "Music", "music", Campaign.data.music, value => { Campaign.data.music = value; Feedback.Apply(Campaign.data); });
            Setting(dialog, "Sound", "sound", Campaign.data.sound, value => { Campaign.data.sound = value; Feedback.Apply(Campaign.data); });
            Setting(dialog, "Voice", "voice", Campaign.data.voice, value => { Campaign.data.voice = value; Feedback.Apply(Campaign.data); if (value) Feedback.React(true); });
            Setting(dialog, "Vibration", "vibration", Campaign.data.vibration, value => { Campaign.data.vibration = value; Feedback.Apply(Campaign.data); if (value) Feedback.Vibrate(); });
            Text("Voice is Pip & Nori’s little cheers and oops!", "settings-note", dialog);
            Setting(dialog, "Less motion", "motion", Campaign.data.reducedMotion, value => { Campaign.data.reducedMotion = value; });
            var restart = Button("Restart level", () => { CloseOverlay(); Retry(); }, dialog, "action primary settings-action"); restart.name = "restart-level";
            Button("Choose level", ShowLevelPicker, dialog, "action settings-action").name = "choose-level";
            Text("Developed by Rajesh Jakkawar", "settings-credit", dialog).name = "developer-credit";
        }
        public void ShowLevelPicker()
        {
            if (!Ready) return; if (Busy) FinishTurn();
            var dialog = Dialog("Choose a level", "levels-dialog");
            Text(Campaign.data.earned.Count + " / " + Campaign.levels.Length + " levels completed", "level-progress", dialog).name = "completed-levels-count";
            Text("Replay a completed garden from the beginning. Your completed levels and charms stay collected.", "dialog-subtitle", dialog);
            var picker = new DropdownField(Campaign.levels.Select((b, i) => b.number + " · " + b.name + (Campaign.IsCompleted(i) ? " · Completed" : "")).ToList(), Campaign.data.active);
            picker.AddToClassList("picker"); picker.name = "level-picker"; dialog.Add(picker);
            var play = Button("", () => SelectLevel(picker.index), dialog, "action primary settings-action"); play.name = "play-selected-level";
            Action updateLabel = () => play.text = Campaign.IsCompleted(picker.index) ? "Replay level " + (picker.index + 1) :
                Campaign.data.progress.First(p => p.id == Campaign.levels[picker.index].id).moves.Count > 0 ? "Continue level " + (picker.index + 1) : "Play level " + (picker.index + 1);
            updateLabel();
            picker.RegisterValueChangedCallback(_ => { updateLabel(); Feedback.Play(GardenCue.Ui); });
            int nextUnfinished = Campaign.NextUnfinished;
            if (nextUnfinished >= 0 && nextUnfinished != Campaign.data.active)
                Button("Continue journey · Level " + (nextUnfinished + 1), () => SelectLevel(nextUnfinished), dialog, "action settings-action").name = "continue-journey";
        }
        public void ShowLevelInfo()
        {
            if (!Ready) return; if (Busy) FinishTurn();
            var b = Campaign.Board;
            var dialog = Dialog("Level " + b.number, "level-info-dialog");
            Text(b.name, "dialog-subtitle", dialog);
            var focus = Box("level-focus", dialog);
            Text(LevelGuide.FocusTitle(b), "guide-title", focus).name = "level-focus-title";
            Text(LevelGuide.FocusText(b), "guide-copy", focus).name = "level-focus-copy";
            Text("Garden charm · " + b.charm + (Campaign.data.earned.Contains(b.id) ? " · Collected" : " · Bring everyone home"), "settings-note", dialog);
            if (state.bad.Count > 1) Text(state.reason, "guide-copy", dialog);
            var route = Button("Check my route", () => { CloseOverlay(); SetMessage(Campaign.RouteFeedback()); }, dialog, "action settings-action");
            route.name = "check-route"; route.SetEnabled(state.outcome == "playing");
            Text("Swipe up to explore the rules ↓", "guide-scroll-hint", dialog);
            Text("HOW THIS GARDEN WORKS", "guide-eyebrow", dialog);
            foreach (var card in LevelGuide.Cards(b))
            {
                var row = Box("guide-card", dialog);
                if (card.art != null) Picture(card.art, "guide-art", row);
                else Text("→", "guide-current", row);
                var copy = Box("guide-content", row);
                Text(card.title, "guide-title", copy); Text(card.text, "guide-copy", copy);
            }
            Button("Let’s play", CloseOverlay, dialog, "action primary settings-action").name = "info-play";
        }
        void FinishTurn() { if (!Ready || Campaign == null) return; bool finishing = Busy; CancelTurn(); state = Campaign.State; Paint(state); message = OutcomeMessage(); UpdateControls(finishing); }
        void OnApplicationPause(bool paused) { appPaused = paused; if (!paused) completionClockResumed = true; Feedback?.SetPaused(appPaused || !appFocused); if (paused) { intro?.Skip(); FinishTurn(); Save(); } }
        void OnApplicationFocus(bool focused) { appFocused = focused; if (focused) completionClockResumed = true; Feedback?.SetPaused(appPaused || !appFocused); if (!focused) Save(); }
        void OnApplicationQuit() { Save(); }
        void OnDisable()
        {
            // Unity invokes this before a script reload. Save the committed turn before
            // releasing the UI; OnEnable rebuilds it from that save after the reload.
            Save();
            ReleaseRuntime();
        }
        void ReleaseRuntime()
        {
            Ready = false;
            StopAllCoroutines(); turn = null; quickSound = null;
            ClearCelebration();
            intro?.Dispose(); intro = null;
            root?.Clear(); root = null; overlay = null;
            pets.Clear(); buds.Clear(); faces.Clear();
            if (document != null) document.panelSettings = null;
            if (audioSource != null) audioSource.Stop();
            Feedback?.Dispose(); Feedback = null;
            if (panel != null) Destroy(panel); panel = null;
            Campaign = null; store = null; state = null;
            previousSafe = default;
        }
        void OnDestroy() { ReleaseRuntime(); }
    }
}
