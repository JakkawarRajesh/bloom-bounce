#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Opt-in development-player checks. Does not touch the player's normal save directory.
    public sealed partial class RuntimeSmoke : MonoBehaviour
    {
        [Serializable] class Report { public bool passed; public int levels; public string[] checks; public string error; public string checkedUtc = DateTime.UtcNow.ToString("o"); }
        BloomGame game;
        string output;
        readonly List<string> checks = new List<string>();
        readonly List<string> runtimeErrors = new List<string>();
        bool simulateForeground = true;
        internal bool KeepForegroundForChecks => simulateForeground;
        bool masteryOnly;
        bool expansionVisualOnly, introOnly, polishOnly, inspectionOnly, honeyOnly;
        static readonly System.Reflection.FieldInfo FocusField = typeof(BloomGame).GetField("appFocused", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        void Update()
        {
            if (!masteryOnly && game != null && game.Ready && game.Root.Q<Button>("keep-card") is Button keep) Submit(keep);
            // The Editor can lose OS focus while Codex reads results. Keep an explicit foreground
            // fixture except in the tests that deliberately simulate focus/background transitions.
            if (simulateForeground && game != null && game.Ready && !(bool)FocusField.GetValue(game))
                game.SendMessage("OnApplicationFocus", true);
        }
        void OnEnable() { Application.logMessageReceived += RecordError; }
        void OnDisable() { Application.logMessageReceived -= RecordError; }
        void RecordError(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                runtimeErrors.Add(message + "\n" + stack);
        }
        static void Require(bool condition, string text) { if (!condition) throw new InvalidOperationException(text); }
        IEnumerator Start()
        {
            Application.runInBackground = true;
            game = GetComponent<BloomGame>();
            var args = Environment.GetCommandLineArgs(); int arg = Array.IndexOf(args, "--bloom-output");
            output = arg >= 0 && arg + 1 < args.Length ? args[arg + 1] : Path.Combine(Application.temporaryCachePath, "BloomSmoke");
#if UNITY_EDITOR
            output = Path.GetFullPath("Logs/RuntimeSmoke");
            string auditStage = UnityEditor.SessionState.GetString("BloomBounce.AuditStage", "");
            if (auditStage.Length > 0) output = Path.GetFullPath("Logs/FeatureAuditDecember04/" + auditStage);
#endif
            Directory.CreateDirectory(output);
#if UNITY_EDITOR
            honeyOnly = UnityEditor.SessionState.GetBool("BloomBounce.FocusHoney", false);
            UnityEditor.SessionState.EraseBool("BloomBounce.FocusHoney");
            inspectionOnly = UnityEditor.SessionState.GetBool("BloomBounce.FocusInspection", false);
            UnityEditor.SessionState.EraseBool("BloomBounce.FocusInspection");
            polishOnly = UnityEditor.SessionState.GetBool("BloomBounce.FocusPolish", false);
            UnityEditor.SessionState.EraseBool("BloomBounce.FocusPolish");
            introOnly = UnityEditor.SessionState.GetBool("BloomBounce.FocusIntro", false);
            UnityEditor.SessionState.EraseBool("BloomBounce.FocusIntro");
            expansionVisualOnly = UnityEditor.SessionState.GetBool("BloomBounce.FocusExpansionUI", false);
            UnityEditor.SessionState.EraseBool("BloomBounce.FocusExpansionUI");
#endif
            string reportName = honeyOnly ? "honey-report.json" : inspectionOnly ? "inspection-report.json" : polishOnly ? "ui-polish-report.json" : introOnly ? "intro-report.json" : expansionVisualOnly ? "expansion-visual-report.json" : "runtime-report.json";
            var routine = args.Contains("--bloom-type-layout-only") ? RunTypography(false) : args.Contains("--bloom-type-only") ? RunTypography() : args.Contains("--bloom-mallow-only") ? RunMallow() : args.Contains("--bloom-hold-release-only") ? RunHoldReleaseChecks() : honeyOnly ? RunHoney() : inspectionOnly ? RunInspection() : polishOnly ? RunPolish() : introOnly ? RunIntro() : expansionVisualOnly ? RunExpansionVisuals() : Run();
            // Flatten nested test iterators so a failed nested assertion writes a report and exits.
            // Letting Unity run those iterators hid exceptions from this outer catch and hung the batch.
            masteryOnly = args.Contains("--bloom-mastery-only");
            if (masteryOnly) routine = RunMastery();
            if (args.Contains("--bloom-portrait-audit")) routine = RunPortraitAudit();
#if UNITY_EDITOR
            if (args.Contains("--bloom-account-ui")) routine = RunAccountUi();
            if (auditStage.Length > 0)
            {
                reportName = "runtime-report.json";
                masteryOnly = auditStage == "mastery";
                switch (auditStage)
                {
                    case "runtime": routine = Run(); break;
                    case "mastery": routine = RunMastery(); break;
                    case "portrait": routine = RunPortraitAudit(); break;
                    case "typography": routine = RunTypography(false); break;
                    case "inspection": routine = RunInspection(); break;
                    case "polish": routine = RunPolish(); break;
                    case "honey": routine = RunHoney(false); break;
                    case "mallow": routine = RunMallow(); break;
                    case "occupied": routine = RunOccupiedBuds(); break;
                    case "garden-features": routine = RunGardenFeatures(); break;
                    case "expansion": routine = RunExpansionVisuals(); break;
                    case "accounts": routine = RunAccountUi(); break;
                    default: throw new InvalidOperationException("Unknown audit stage " + auditStage);
                }
            }
#endif
            var pending = new Stack<IEnumerator>();pending.Push(routine);
            while (pending.Count>0)
            {
                bool more; object current;
                try { Require(runtimeErrors.Count == 0, string.Join("\n", runtimeErrors)); more = pending.Peek().MoveNext(); current = more ? pending.Peek().Current : null; }
                catch (Exception ex) { File.WriteAllText(Path.Combine(output, reportName), JsonUtility.ToJson(new Report { passed = false, error = ex.ToString(), checks = checks.ToArray() }, true)); Debug.LogException(ex); Finish(1); yield break; }
                if (!more) { pending.Pop();continue; }
                if(current is IEnumerator nested) { pending.Push(nested);continue; }
                yield return current;
            }
            File.WriteAllText(Path.Combine(output, reportName), JsonUtility.ToJson(new Report { passed = true, levels = game.Campaign.levels.Length, checks = checks.ToArray() }, true));
            Debug.Log("BLOOM RUNTIME PASSED"); Finish(0);
        }
        static void Finish(int code)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit(code);
#endif
        }
        static void PreviewSize(int width, int height)
        {
#if UNITY_EDITOR
            // Screen.SetResolution does not resize the Editor Game view.
            var assembly = typeof(UnityEditor.Editor).Assembly;
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
            var sizesType = assembly.GetType("UnityEditor.GameViewSizes");
            var sizes = typeof(UnityEditor.ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
            var group = sizesType.GetProperty("currentGroup", flags).GetValue(sizes);
            string label = "Bloom Mobile " + width + "x" + height;
            var texts = (string[])group.GetType().GetMethod("GetDisplayTexts", flags).Invoke(group, null);
            int index = Array.FindIndex(texts, text => text.Contains(label));
            if (index < 0)
            {
                var size = Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"), new object[] { Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeType"), "FixedResolution"), width, height, label });
                group.GetType().GetMethod("AddCustomSize", flags).Invoke(group, new[] { size });
                index = (int)group.GetType().GetMethod("GetTotalCount", flags).Invoke(group, null) - 1;
            }
            var view = UnityEditor.EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
            view.Show();
            view.Focus();
            view.GetType().GetProperty("selectedSizeIndex", flags).SetValue(view, index);
            view.Repaint();
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
#else
            Screen.SetResolution(width, height, false);
#endif
        }
        IEnumerator Settle() { for (int i = 0; i < game.Campaign.levels.Length; i++) yield return null; }
        IEnumerator Capture(string name) { yield return Settle(); ScreenCapture.CaptureScreenshot(Path.Combine(output, name + ".png")); yield return Settle(); }
        IEnumerator ReopenFromDisk()
        {
            // Rebuild the actual runtime from its isolated save using the cold-launch path.
            game.enabled = false;
            typeof(BloomGame).GetField("launchIntroShown", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(game, false);
            game.enabled = true;
            float deadline = Time.realtimeSinceStartup + 6;
            while (!game.Ready && Time.realtimeSinceStartup < deadline) { game.Intro?.FinishForBackground(); yield return null; }
            SendMessage("OnApplicationPause", false); SendMessage("OnApplicationFocus", true);
        }
        static void Submit(Button button)
        {
            using (var submit = NavigationSubmitEvent.GetPooled()) { submit.target = button; button.SendEvent(submit); }
        }
        static List<string> InvalidLandingPath(Level board, string friend)
        {
            var pending = new Queue<Tuple<GameState, List<string>>>();
            var visited = new HashSet<string>();
            pending.Enqueue(Tuple.Create(Rules.Initial(board), new List<string>()));
            while (pending.Count > 0)
            {
                var item = pending.Dequeue();
                if (!visited.Add(Rules.Key(item.Item1))) continue;
                foreach (var bud in board.buds)
                {
                    var next = Rules.Step(board, item.Item1, bud.id);
                    if (ReferenceEquals(next, item.Item1)) continue;
                    var path = new List<string>(item.Item2) { bud.id };
                    if (next.bad.Any(b => b.id == friend)) return path;
                    if (next.outcome == "playing") pending.Enqueue(Tuple.Create(next, path));
                }
            }
            throw new InvalidOperationException("No invalid-landing fixture for " + friend);
        }
        void Layout()
        {
            var garden = game.Root.Q<VisualElement>("garden");
            Require(garden.worldBound.width > 250 && garden.worldBound.width <= game.Root.worldBound.width, "Board fits portrait width.");
            Require(game.Root.Q<ScrollView>() == null, "Gameplay has no scrolling container.");
            var safe = game.Root.Q("safe-area");
            var stage = game.Root.Q("board-stage");
            var footer = game.Root.Q("play-caption");
            Require(garden.worldBound.yMin >= stage.worldBound.yMin - 1 && garden.worldBound.yMax <= stage.worldBound.yMax + 1, "Board fits the available HEIGHT.");
            Require(footer.worldBound.yMax <= game.Root.worldBound.yMax - safe.resolvedStyle.paddingBottom + 1, "All controls and footer stay above the bottom safe inset.");
            Require(game.Root.Q("game-header").worldBound.yMin >= safe.resolvedStyle.paddingTop - 1, "Header stays below the top safe inset.");
            var status = game.Root.Q<Label>("status");
            var textSize = status.MeasureTextSize(status.text, status.contentRect.width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined);
            Require(textSize.y <= status.contentRect.height + 1, "Complete status/hint text fits without clipping.");
            foreach (var button in game.Root.Q("game-actions").Query<Button>().ToList().Where(b => b.resolvedStyle.display != DisplayStyle.None))
            {
                Require(button.worldBound.height >= 44 && button.worldBound.width >= 44, "Footer controls retain usable touch targets.");
                Require(button.worldBound.yMin >= garden.worldBound.yMax, "Controls never overlap the board.");
            }
            foreach (var bud in game.Campaign.Board.buds)
            {
                var button = game.Root.Q<Button>("bud-" + bud.id);
                Require(button.worldBound.width >= 44 && button.worldBound.height >= 44, "Touch target at least 44 panel units.");
                if (game.Campaign.State.outcome == "playing")
                {
                    var hit = game.Root.panel.Pick(button.worldBound.center);
                    var occupant = game.Campaign.State.pets.FirstOrDefault(p => game.Campaign.State.Active(p) && Point.Same(p,bud));
                    var target = occupant == null ? (VisualElement)button : game.Root.Q("pet-"+occupant.id);
                    Require(hit == target || target.Contains(hit), occupant == null ? "Empty bud receives touches: " + bud.id : "An occupying friend receives inspection instead of the hidden bud.");
                }
            }
        }
        // Render fixtures intentionally mark preceding gardens complete in this isolated test save.
        // Production entry points never bypass Campaign.IsUnlocked. RunPolish exercises fresh locks separately.
        void PrepareLevelForChecks(int index)
        {
            for (int i = 0; i < index; i++) if (!game.Campaign.IsCompleted(i)) game.Campaign.data.earned.Add(game.Campaign.levels[i].id);
            game.SelectLevel(index);
        }
        IEnumerator RunExpansionVisuals()
        {
            float readyDeadline = Time.realtimeSinceStartup + 8;
            while (!game.Ready && Time.realtimeSinceStartup < readyDeadline) { game.Intro?.FinishForBackground(); yield return null; }
            Require(game.Ready && game.Intro == null, "Focused visual checks start after the intro releases input.");
            game.Campaign.data.reducedMotion = true;
            foreach (var size in new[] { new Vector2Int(360, 640), new Vector2Int(390, 844), new Vector2Int(430, 932) })
            {
                PreviewSize(size.x, size.y); yield return Settle();
                foreach (int index in new[] { 12, 16, 20, 23 })
                {
                    PrepareLevelForChecks(index); game.Retry(); yield return Settle(); Layout();
                    foreach (var bud in game.Campaign.Board.buds.Where(v => v.echo))
                    {
                        bool occupied = game.Campaign.State.pets.Any(p => game.Campaign.State.Active(p) && Point.Same(p, bud));
                        var badge = game.Root.Q<Button>("bud-" + bud.id).Q<Label>(className: "echo-count");
                        Require(occupied ? badge == null : badge != null && badge.text == "0/2", "Rose starts with zero completed opening steps and never overlays a friend.");
                    }
                    yield return Capture("expansion-final-" + (index + 1) + "-" + size.x);
                }
                var safe = game.Root.Q("safe-area"); safe.style.paddingTop = 44; safe.style.paddingBottom = 34;
                yield return Settle(); Layout(); yield return Capture("expansion-final-safe-" + size.x);
                safe.style.paddingTop = 0; safe.style.paddingBottom = 0;
                checks.Add("New mechanic icons, echo counters, picking, >=44 touch targets, no scrolling and safe-inset fit at " + size.x + "x" + size.y);
            }
            PrepareLevelForChecks(23); game.Retry();
            foreach (var id in new Solver(game.Campaign.Board).Solve(game.Campaign.State).path)
            {
                game.PlayBud(id); yield return null;
                foreach (var bud in game.Campaign.Board.buds.Where(v => v.echo))
                {
                    var state = game.Campaign.State;
                    bool occupied = state.pets.Any(p => state.Active(p) && Point.Same(p, bud));
                    var badge = game.Root.Q<Button>("bud-" + bud.id).Q<Label>(className: "echo-count");
                    Require(occupied ? badge == null : badge != null && badge.text == state.used.Count(v => v == bud.id) + "/2", "Rose counter shows completed opening steps after every move.");
                }
            }
            Require(game.Campaign.State.outcome == "won", "Final level still wins with counter visibility changes.");
            checks.Add("Rose 0/2 -> 1/2 -> 2/2 across a complete final-level route; character labels remain unobstructed.");
        }

        IEnumerator RunIntro()
        {
            PreviewSize(390, 844);
            yield return null;
            Require(game.Intro != null && !game.Ready, "Cold launch starts with the branded intro.");
            var originalProgress = JsonUtility.ToJson(game.Campaign.data);
            game.PlayBud("C");
            Require(JsonUtility.ToJson(game.Campaign.data) == originalProgress, "Gameplay is gated while the intro is visible.");
            // Observe the actual cold-start coroutine, including a real main-thread hitch.
            // Static Pose() screenshots cannot catch an entrance that skips over all its frames.
            float deadline = Time.realtimeSinceStartup + 10;
            float previousIntroTime = game.Intro.Elapsed;
            int movingPipFrames = 0, openingFrames = 0, movingTitleFrames = 0;
            bool injectedHitch = false, arrivalCaptured = false, hopCaptured = false;
            while (game.Intro != null && game.Intro.Elapsed < 1.9f && Time.realtimeSinceStartup < deadline)
            {
                var welcome = game.Intro;
                Require(welcome.Elapsed - previousIntroTime <= .051f, "A startup hitch must not skip the flower animation.");
                previousIntroTime = welcome.Elapsed;
                var titleLabels = welcome.View.Query<Label>().ToList();
                Require(titleLabels.Count == 2 && titleLabels[0].text == "Bloom" && titleLabels[1].text == "Bounce" && welcome.View.Query<Button>().ToList().Count == 0, "Only the Bloom Bounce name is shown; no captions or skip buttons.");
                if (titleLabels.All(word => word.resolvedStyle.opacity > .1f && Mathf.Abs(word.style.scale.value.value.x - 1) > .005f)) movingTitleFrames++;
                var character = welcome.View.Q("intro-pip");
                var flower = welcome.View.Q("intro-flower");
                if (Mathf.Abs(character.style.translate.value.y.value) > 1) movingPipFrames++;
                if (flower.resolvedStyle.opacity > .1f && Mathf.Abs(flower.style.scale.value.value.x - 1) > .005f) openingFrames++;
                if (!arrivalCaptured && welcome.Elapsed >= .12f)
                { arrivalCaptured = true; ScreenCapture.CaptureScreenshot(Path.Combine(output, "intro-arrival.png")); }
                if (!hopCaptured && welcome.Elapsed >= 1.55f)
                { hopCaptured = true; ScreenCapture.CaptureScreenshot(Path.Combine(output, "intro-hop.png")); }
                if (!injectedHitch && welcome.Elapsed >= .25f)
                { injectedHitch = true; System.Threading.Thread.Sleep(180); }
                yield return null;
            }
            Require(injectedHitch && movingPipFrames >= 8 && openingFrames >= 5 && movingTitleFrames >= 8, "The title animates, Pip hops and the flower opens over multiple rendered frames.");
            Require(game.Intro != null, "Intro remains visible through the flower reveal.");
            ScreenCapture.CaptureScreenshot(Path.Combine(output, "intro-bloom.png"));
            while (!game.Ready && Time.realtimeSinceStartup < deadline) yield return null;
            Require(game.Ready && game.Intro == null && game.Root.Q("launch-intro") == null, "Intro hands off automatically to the game.");
            Require(JsonUtility.ToJson(game.Campaign.data) == originalProgress, "Intro preserves campaign and selected level.");
            var reduced = new BloomIntro(game.Root, true);
            Require(reduced.View.Q("intro-flower").style.opacity.value == 1, "Less motion shows the open flower immediately.");
            Require(reduced.View.Q("intro-pip").style.translate.value.y.value == 0, "Less motion keeps Pip still.");
            Require(reduced.View.Query<Label>().ToList().All(word => word.style.scale.value.value == Vector3.one && word.style.translate.value.y.value == 0), "Less motion keeps the brand title still.");
            float reducedStarted = Time.realtimeSinceStartup;
            yield return reduced.Play(); reduced.Dispose();
            Require(Time.realtimeSinceStartup - reducedStarted < 1.5f, "Reduced motion uses a brief static welcome.");
            var skipped = new BloomIntro(game.Root, false);
            yield return Settle();
            var underlyingBud = game.Root.Q<Button>("bud-C");
            var picked = game.Root.panel.Pick(underlyingBud.worldBound.center);
            Require(picked == skipped.View || skipped.View.Contains(picked), "Intro intercepts touches above the game.");
            using (var release = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, button = 0, mousePosition = skipped.View.worldBound.center })) { release.target = skipped.View; skipped.View.SendEvent(release); }
            Require(!skipped.FinishedEarly, "A release carried over from another screen does not skip the intro.");
            using (var press = PointerDownEvent.GetPooled(new Event { type = EventType.MouseDown, button = 0, mousePosition = skipped.View.worldBound.center })) { press.target = skipped.View; skipped.View.SendEvent(press); }
            using (var tap = PointerUpEvent.GetPooled(new Event { type = EventType.MouseUp, button = 0, mousePosition = skipped.View.worldBound.center })) { tap.target = skipped.View; skipped.View.SendEvent(tap); }
            Require(!skipped.FinishedEarly, "Tapping does not skip the intro.");
            using (var key = KeyDownEvent.GetPooled(new Event { type = EventType.KeyDown, keyCode = KeyCode.Escape })) { key.target = skipped.View; skipped.View.SendEvent(key); }
            Require(!skipped.FinishedEarly, "Escape does not skip the intro.");
            yield return skipped.Play(); skipped.Dispose();
            // These standalone preview intros run after the actual welcome released the board.
            // Allow only foreground clock advancement; every other saved field must still match.
            var expected = JsonUtility.FromJson<SaveData>(originalProgress);
            expected.progress[expected.active].attempt.seconds = game.Campaign.Current.attempt.seconds;
            Require(JsonUtility.ToJson(game.Campaign.data) == JsonUtility.ToJson(expected), "Intro touches never play a hidden flower.");
            SendMessage("OnApplicationPause", true); SendMessage("OnApplicationPause", false);
            SendMessage("OnApplicationFocus", true);
            yield return null;
            Require(game.Intro == null && game.Ready, "Returning from the background does not replay the intro.");
            foreach (var size in new[] { new Vector2Int(360, 640), new Vector2Int(430, 932), new Vector2Int(844, 390) })
            {
                PreviewSize(size.x, size.y); yield return Settle();
                var welcome = new BloomIntro(game.Root, true); yield return Settle();
                var content = welcome.View.Q("intro-content");
                var bounds = welcome.View.worldBound;
                Require(content.worldBound.xMin >= bounds.xMin + welcome.View.resolvedStyle.paddingLeft - 1 &&
                    content.worldBound.xMax <= bounds.xMax - welcome.View.resolvedStyle.paddingRight + 1 &&
                    content.worldBound.yMin >= bounds.yMin + welcome.View.resolvedStyle.paddingTop - 1 &&
                    content.worldBound.yMax <= bounds.yMax - welcome.View.resolvedStyle.paddingBottom + 1,
                    "Entire intro fits the available screen, including short Editor viewports.");
                ScreenCapture.CaptureScreenshot(Path.Combine(output, "intro-fit-" + size.x + "x" + size.y + ".png"));
                yield return null;
                Require(welcome.View.Query<Button>().ToList().Count == 0, "No skip control at any screen size.");
                welcome.Dispose();
            }
            PreviewSize(390, 844);
            checks.Add(movingPipFrames + " moving Pip frames and " + openingFrames + " opening flower frames, " + movingTitleFrames + " moving title frames; only brand text, no skip, hitch-safe motion, automatic handoff, input shielding, reduced motion, responsive fit and unchanged progress.");
        }
        IEnumerator Run()
        {
            var introChecks = RunIntro();
            while (introChecks.MoveNext()) yield return introChecks.Current;
            yield return Settle(); game.Campaign.data.reducedMotion = true; game.Campaign.data.sound = false;
            for (int i = 0; i < 3; i++)
            {
                PrepareLevelForChecks(i);
                foreach (var id in new Solver(game.Campaign.Board).Solve(game.Campaign.State).path) { game.PlayBud(id); yield return null; }
                Require(game.Campaign.State.outcome == "won", "Complete level " + (i + 1) + " before closing the app.");
            }
            Require(game.CompletionPending && game.Campaign.Board.number == 3, "Close while level 3's celebration is still pending.");
            yield return ReopenFromDisk();
            Require(game.Ready && game.Campaign.Board.number == 4 && game.Campaign.State.outcome == "playing" && game.Campaign.Current.moves.Count == 0, "Cold runtime reload starts level 4 after completing 1–3.");
            Require(game.Campaign.data.earned.Count == 3 && Enumerable.Range(0, 3).All(game.Campaign.IsCompleted), "All three completion records survive the disk reload.");
            yield return Capture("resume-after-three-levels");
            string fourthMove = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path[0];
            game.PlayBud(fourthMove); yield return null;
            yield return ReopenFromDisk();
            Require(game.Ready && game.Campaign.Board.number == 4 && game.Campaign.Current.moves.SequenceEqual(new[] { fourthMove }), "Closing mid-level resumes the unfinished move history.");
            game.ShowLevelPicker(); yield return Settle();
            Require(game.Root.Q<Label>("completed-levels-count").text == "3 / " + game.Campaign.levels.Length + " levels completed", "Chooser displays saved completion count.");
            var replayPicker = game.Root.Q<LevelDropdown>("level-picker"); replayPicker.Choose(0);
            Require(replayPicker.Q<Button>("level-option-1").Q<Label>(className: "option-state").text == "Done" && replayPicker.Q<Button>("level-option-4").Q<Label>(className: "option-state").text == "Play", "Chooser marks completed levels accurately.");
            Require(game.Root.Q<Button>("play-selected-level").text == "Replay level 1", "Completed selection offers replay.");
            yield return Capture("completed-level-chooser");
            Submit(game.Root.Q<Button>("play-selected-level"));
            Require(game.Campaign.Board.number == 1 && game.Campaign.State.outcome == "playing" && game.Campaign.Current.moves.Count == 0 && game.Campaign.data.earned.Count == 3, "Actual replay button starts a clean board while retaining all completions.");
            game.PlayBud(new Solver(game.Campaign.Board).Solve(game.Campaign.State).path[0]); yield return null;
            game.ShowLevelPicker(); Submit(game.Root.Q<Button>("play-selected-level"));
            Require(game.Campaign.Current.moves.Count == 0 && !game.CompletionPending, "Selecting an old level again resets a partial replay without showing a solved state.");
            game.ShowLevelPicker(); yield return Settle();
            Require(game.Root.Q<Button>("continue-journey") != null, "Previous-level players can return to their main journey.");
            Submit(game.Root.Q<Button>("continue-journey"));
            Require(game.Campaign.Board.number == 4 && game.Campaign.Current.moves.SequenceEqual(new[] { fourthMove }) && game.Campaign.data.earned.Count == 3, "Continue journey restores the unfinished fourth level without losing completion records.");
            checks.Add("Disk-backed cold reopen after 1–3 starts 4, mid-level moves persist, completed labels/count, actual Replay button resets old attempts and Continue journey resumes level 4");
            foreach (var size in new[] { new Vector2Int(390, 844), new Vector2Int(360, 640), new Vector2Int(430, 932) })
            {
                PreviewSize(size.x, size.y); yield return Settle();
                Require(Screen.width == size.x && Screen.height == size.y, "Requested portrait resolution applied.");
                PrepareLevelForChecks(0); yield return Settle(); Layout();
                var header = game.Root.Q("game-header");
                var number = game.Root.Q<Label>("level-number");
                Require(Mathf.Abs(number.worldBound.center.x - game.Root.worldBound.center.x) < 2, "Level number stays centered.");
                Require(game.Root.Q("level-picker") == null, "Large level dropdown is absent from the game header.");
                foreach (var name in new[] { "settings-button", "info-button" })
                {
                    var control = game.Root.Q<Button>(name);
                    Require(control.worldBound.width >= 44 && control.worldBound.height >= 44, "Header touch targets.");
                    Require(header.worldBound.Contains(control.worldBound.center), "Header icons stay inside safe header.");
                }
                Require(header.worldBound.height <= 82, "Compact header leaves room for the board.");
                Submit(game.Root.Q<Button>("settings-button")); yield return Settle();
                Require(game.Root.Q("settings-dialog") != null, "Gear opens settings.");
                foreach (var key in new[] { "music", "sound", "voice", "vibration" })
                {
                    var toggle = game.Root.Q<Toggle>("setting-" + key);
                    Require(toggle != null && toggle.worldBound.height >= 44, "Comfortable setting touch target: " + key);
                    Require(toggle.worldBound.xMin >= 0 && toggle.worldBound.xMax <= game.Root.worldBound.width, "Settings fit phone width.");
                }
                yield return Capture("settings-" + size.x + "x" + size.y);
                Submit(game.Root.Q<Button>("close-dialog")); yield return Settle();
                Require(game.Root.Q("settings-dialog") == null, "Close icon dismisses settings.");
                yield return Capture("level-01-" + size.x + "x" + size.y); checks.Add("Portrait layout and picking " + size.x + "x" + size.y);
                PrepareLevelForChecks(game.Campaign.levels.Length - 1); game.Retry(); yield return Settle(); Layout();
                game.Hint(); yield return Settle(); Layout();
                yield return Capture("mobile-board-" + size.x + "x" + size.y);
                var safe = game.Root.Q("safe-area");
                safe.style.paddingTop = 44; safe.style.paddingBottom = 34;
                yield return Settle(); Layout();
                yield return Capture("safe-area-" + size.x + "x" + size.y);
                safe.style.paddingTop = 0; safe.style.paddingBottom = 0;
                foreach (var id in new Solver(game.Campaign.Board).Solve(game.Campaign.State).path) { game.PlayBud(id); yield return null; }
                yield return Settle(); Layout();
                Require(game.CompletionPending && !game.Celebrating, "Reduced motion keeps Pip and sparkles still while progression waits.");
                Require(game.Root.Q(className: "celebration-card") == null && game.Root.Q("admire-garden") == null, "There is no completion card or dismiss button.");
                var actor = game.Root.Q(className: "celebration-actor");
                var victoryPip = game.Root.Q<Image>("victory-pip");
                Require(victoryPip.image == ArtBank.Get("pip"), "Celebration reuses the unchanged Pip artwork.");
                var layers = victoryPip.parent.Children().ToList();
                Require(layers.IndexOf(game.Root.Q("victory-sparkles")) < layers.IndexOf(victoryPip), "The sparkle burst is drawn BEHIND Pip.");
                Require(actor.worldBound.yMin >= game.Root.Q("board-stage").worldBound.yMin - 1 && actor.worldBound.yMax <= game.Root.Q("board-stage").worldBound.yMax + 1, "Pip celebration fits the board stage.");
                Require(game.Root.Q<Button>("all-levels").resolvedStyle.display == DisplayStyle.Flex, "Final level offers the level chooser.");
                safe.style.paddingTop = 44; safe.style.paddingBottom = 34;
                yield return Settle(); Layout();
                Require(actor.worldBound.yMin >= game.Root.Q("board-stage").worldBound.yMin - 1 && actor.worldBound.yMax <= game.Root.Q("board-stage").worldBound.yMax + 1, "Pip celebration also fits with notch and home-indicator insets.");
                safe.style.paddingTop = 0; safe.style.paddingBottom = 0;
                yield return Capture("mobile-victory-" + size.x + "x" + size.y);
                game.Undo(); yield return Settle(); Layout();
                Require(game.Root.Q("level-celebration") == null, "Undo removes completion effects and restores gameplay.");
            }
            checks.Add("Full-height gameplay, six-by-six board, readable hints, simulated notch/home insets, reduced-motion completion and controls fit all three portrait sizes without scrolling");
            PreviewSize(390, 844); yield return Settle();
            game.ShowOptions(); yield return Settle();
            var progressBeforeSettings = string.Join(",", game.Campaign.Current.moves);
            game.PlayBud("C"); Require(string.Join(",", game.Campaign.Current.moves) == progressBeforeSettings, "Settings block hidden board taps.");
            var musicToggle = game.Root.Q<Toggle>("setting-music");
            var soundToggle = game.Root.Q<Toggle>("setting-sound");
            var voiceToggle = game.Root.Q<Toggle>("setting-voice");
            var vibrationToggle = game.Root.Q<Toggle>("setting-vibration");
            musicToggle.value = false; voiceToggle.value = false; soundToggle.value = false; vibrationToggle.value = false;
            Require(!game.Feedback.MusicPlaying && !game.Feedback.React(true), "Muted music and voice stop playing.");
            musicToggle.value = true; yield return null;
            Require(game.Feedback.MusicPlaying && !game.Campaign.data.sound && !game.Campaign.data.voice, "Music is independent of sound and voice.");
            musicToggle.value = false; voiceToggle.value = true;
            Require(game.Feedback.VoicePlaying && !game.Feedback.MusicPlaying && !game.Campaign.data.sound, "Voice previews independently.");
            voiceToggle.value = false;
            Require(!game.Feedback.VoicePlaying && !game.Campaign.data.vibration, "Voice stops immediately; vibration preference is retained.");
            game.CloseOverlay();
            Submit(game.Root.Q<Button>("level-heading")); yield return Settle();
            Require(game.Root.Q("levels-dialog") != null, "Level heading opens level chooser.");
            game.Root.Q<LevelDropdown>("level-picker").Choose(10);
            Submit(game.Root.Q<Button>("play-selected-level")); yield return Settle();
            Require(game.Campaign.Board.number == 11 && game.Root.Q<Label>("level-number").text == "11", "Chooser updates the actual level and centered number.");
            yield return Capture("header-level-11");
            for (int i = 0; i < game.Campaign.levels.Length; i++)
            {
                PrepareLevelForChecks(i); Submit(game.Root.Q<Button>("info-button")); yield return Settle();
                Require(game.Root.Q<Label>("level-focus-copy").text == LevelGuide.FocusText(game.Campaign.Board), "Info follows selected level.");
                if (i == 0) Require(!game.Root.Query<Label>().ToList().Any(l => l.text == "One-use lily crossing"), "Early info does not teach absent mechanics.");
                if (i == 3 || i == 10 || i == 12 || i == 16 || i == 20) yield return Capture("level-info-" + (i + 1));
                game.CloseOverlay();
            }
            checks.Add("Compact centered header, gear/info/close/chooser buttons, all four independent saved settings, level-specific rules for 24 gardens");
            PrepareLevelForChecks(10); game.Retry();
            var pipFace = game.Root.Q<PetFace>("face-pip");
            var noriFace = game.Root.Q<PetFace>("face-nori");
            pipFace.Pose(.08f, false); noriFace.Pose(.08f, false);
            Require(pipFace.Blinking && !noriFace.Blinking, "Pip and Nori blink independently.");
            Require(pipFace.image.name == "pip-blink", "Closed eyelid texture is displayed.");
            pipFace.Pose(.4f, false); Require(!pipFace.Blinking && pipFace.image.name == "pip", "Eyes reopen after the brief blink.");
            pipFace.Pose(.08f, true); Require(!pipFace.Blinking, "Reduced motion keeps eyes still.");
            foreach (var friend in new[] { "Pip", "Nori" })
            {
                PrepareLevelForChecks(friend == "Pip" ? 0 : 2);
                game.Retry(); game.Campaign.data.reducedMotion = friend == "Nori";
                foreach (var id in InvalidLandingPath(game.Campaign.Board, friend))
                {
                    game.PlayBud(id);
                    float deadlineForMove = Time.realtimeSinceStartup + 5;
                    while (game.Busy && Time.realtimeSinceStartup < deadlineForMove) yield return null;
                    Require(!game.Busy, "Expression playtest turn completes.");
                }
                Require(game.Campaign.State.bad.Any(b => b.id == friend), "Character attempted an invalid landing.");
                var face = game.Root.Q<PetFace>("face-" + friend.ToLowerInvariant());
                Require(face != null && face.Sad, "Invalid landing gives the affected friend a sad expression.");
                face.Pose(.4f, true);
                Require(face.image.name == friend.ToLowerInvariant() + "-sad", "Sad face texture reaches the UI.");
                yield return Capture(friend.ToLowerInvariant() + "-wrong-landing");
                game.Undo();
                Require(game.Root.Query<PetFace>().ToList().All(f => !f.Sad), "Undo restores happy faces.");
                game.Retry(); Require(game.Root.Query<PetFace>().ToList().All(f => !f.Sad), "Retry resets expressions.");
            }
            game.Campaign.data.reducedMotion = true;
            checks.Add("Independent blink/half/closed poses, reduced-motion still eyes, actual invalid landings for Pip and Nori, sad texture rendering and undo/retry recovery");
            var heard = new List<GardenCue>();
            Action<GardenCue> recordCue = cue => heard.Add(cue);
            game.Feedback.CuePlayed += recordCue;
            PrepareLevelForChecks(game.Campaign.levels.Length - 1); game.Retry();
            SendMessage("OnApplicationFocus", true);
            game.Campaign.data.sound = true; game.Campaign.data.music = true; game.Campaign.data.reducedMotion = false;
            game.Feedback.Apply(game.Campaign.data);
            Require(Mathf.Abs(Resources.Load<AudioClip>("Audio/bloom").length - 1) < .001f, "Magical bloom asset lasts exactly one second.");
            Require(Resources.Load<AudioClip>("Audio/ui").length < .2f, "Droplet button cue stays short.");
            Submit(game.Root.Q<Button>("info-button")); yield return Settle();
            Require(heard.Contains(GardenCue.Ui), "Actual info button triggers the new droplet cue.");
            heard.Clear(); Submit(game.Root.Q<Button>("close-dialog"));
            Require(heard.SequenceEqual(new[] { GardenCue.Ui }), "Close button plays one droplet cue.");
            heard.Clear();
            foreach (string id in new Solver(game.Campaign.Board).Solve(game.Campaign.State).path)
            {
                game.PlayBud(id);
                float timeout = Time.realtimeSinceStartup + 5;
                while (game.Busy && Time.realtimeSinceStartup < timeout) yield return null;
                Require(!game.Busy, "Audio must not delay or block a turn.");
                Require(game.Feedback.CurrentMusicVolume <= GardenFeedback.MusicGain + .001f, "Music stays below its quiet gain ceiling.");
            }
            Require(game.Campaign.State.outcome == "won", "Animated audio playtest reaches home.");
            Require(game.Celebrating && game.Root.Q("victory-pip") != null, "Winning starts Pip's happy hop and sparkle burst.");
            float burstDeadline = Time.realtimeSinceStartup + 3;
            while (game.CompletionElapsed < .45f && Time.realtimeSinceStartup < burstDeadline) yield return null;
            Require(game.CompletionElapsed >= .45f, "Pip celebration plays while the game has focus.");
            yield return Capture("animated-victory");
            float celebrationDeadline = Time.realtimeSinceStartup + 4;
            while (game.CompletionPending && Time.realtimeSinceStartup < celebrationDeadline) yield return null;
            Require(!game.CompletionPending && game.Root.Q("level-celebration") == null, "The entire performance cleans itself up.");
            Require(game.Campaign.Board.number == game.Campaign.levels.Length && game.Campaign.State.outcome == "won", "Final level stays complete without attempting an absent level or looping to level 1.");
            foreach (var cue in new[] { GardenCue.Bloom, GardenCue.Jump, GardenCue.Water, GardenCue.Stone, GardenCue.Lily, GardenCue.Drift, GardenCue.Complete })
                Require(heard.Contains(cue), "Real gameplay triggers the matching audio: " + cue);
            int afterWin = heard.Count;
            game.PlayBud("A"); Require(heard.Count == afterWin, "Finished level taps do not replay gameplay sounds.");
            PrepareLevelForChecks(1); game.Retry(); heard.Clear();
            game.PlayBud("D"); game.PlayBud("D");
            Require(heard.SequenceEqual(new[] { GardenCue.Unavailable }), "Invalid taps have one gentle, throttled cue and no bloom/jump.");
            game.Campaign.data.sound = false; game.Feedback.Apply(game.Campaign.data);
            Require(!game.Feedback.EffectsPlaying && !game.Feedback.Play(GardenCue.Jump), "Sound off immediately silences both effects channels.");
            game.Campaign.data.music = false; game.Feedback.Apply(game.Campaign.data);
            Require(!game.Feedback.MusicPlaying && game.Feedback.CurrentMusicVolume == 0, "Music off immediately silences the track.");
            game.Feedback.CuePlayed -= recordCue;
            game.Campaign.data.reducedMotion = true;
            checks.Add("Piano-only music at quiet gain, one-second magical bloom, droplet buttons, real bloom/jump/water/stone/lily/current/completion events, throttled invalid taps and independent immediate mute");
            for (int i = 0; i < game.Campaign.levels.Length; i++)
            {
                PrepareLevelForChecks(i); game.Retry(); yield return Settle(); Layout();
                if (i >= 12) yield return Capture("chapter-two-level-" + (i + 1));
                SendMessage("OnApplicationFocus", true);
                var solution = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
                foreach (var id in solution) { game.PlayBud(id); yield return null; }
                Require(game.Campaign.State.outcome == "won", "Runtime solution level " + (i + 1));
                Require(game.Campaign.data.earned.Contains(game.Campaign.Board.id), "Runtime reward.");
                Require(game.Root.Q("level-celebration") != null, "Every level gets a completion reveal.");
                var next = game.Root.Q<Button>("next"); Require((next.resolvedStyle.display != DisplayStyle.None) == (i < game.Campaign.levels.Length - 1), "Next level availability.");
                game.Undo(); Require(game.Campaign.State.outcome != "won", "Undo win."); game.PlayBud(solution.Last());
                Require(game.Campaign.data.earned.Count(id => id == game.Campaign.Board.id) == 1, "Runtime repeated reward is safe.");
                if (i == game.Campaign.levels.Length - 1) yield return Capture("level-12-complete");
                float autoDeadline = Time.realtimeSinceStartup + 4;
                while (game.CompletionPending && Time.realtimeSinceStartup < autoDeadline) yield return null;
                Require(!game.CompletionPending, "Automatic completion sequence finishes for level " + (i + 1) + "; elapsed=" + game.CompletionElapsed + ", frame=" + Time.unscaledDeltaTime + ", focus=" + typeof(BloomGame).GetField("appFocused", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(game));
                Require(game.Campaign.data.active == Math.Min(i + 1, game.Campaign.levels.Length - 1), "Each level automatically advances exactly once; final level stays complete.");
                if (i < game.Campaign.levels.Length - 1) Require(game.Campaign.State.outcome == "playing", "The next garden is playable.");
            }
            checks.Add("All 24 solutions and Pip celebrations, automatic progression through 1–24, reduced-motion progression, undo/repeated rewards, final level stops without wrapping");
            game.ShowLevelPicker(); yield return Settle();
            game.Root.Q<LevelDropdown>("level-picker").Choose(0);
            Require(game.Root.Q<Button>("play-selected-level").text == "Replay level 1", "All-complete chooser still offers a replay.");
            Submit(game.Root.Q<Button>("play-selected-level")); yield return Settle();
            Require(!game.CompletionPending && game.Root.Q("level-celebration") == null && game.Campaign.State.outcome == "playing" && game.Campaign.Current.moves.Count == 0, "Reopening a completed level starts a fresh playable board without a celebration or automatic navigation.");
            yield return new WaitForSecondsRealtime(BloomCelebration.Duration + .2f);
            Require(game.Campaign.Board.number == 1, "An old level opened for replay stays available to play.");
            var firstSolution = new Solver(game.Campaign.Board).Solve(game.Campaign.State).path;
            foreach (var id in firstSolution) { game.PlayBud(id); yield return null; }
            Submit(game.Root.Q<Button>("next"));
            Require(game.Campaign.Board.number == 2, "Next-level button advances the actual campaign.");
            Require(game.Campaign.State.outcome == "playing" && game.Campaign.data.earned.Count == game.Campaign.levels.Length, "An already completed next garden restarts while its charm is retained.");
            PrepareLevelForChecks(0); game.Retry();
            foreach (var id in firstSolution) { game.PlayBud(id); yield return null; }
            game.ShowOptions(); float heldTime = game.CompletionElapsed;
            yield return new WaitForSecondsRealtime(BloomCelebration.Duration + .2f);
            Require(game.Campaign.Board.number == 1 && Mathf.Abs(game.CompletionElapsed - heldTime) < .001f, "Settings freeze the celebration and automatic progression.");
            game.CloseOverlay(); SendMessage("OnApplicationPause", true);
            yield return new WaitForSecondsRealtime(.25f);
            Require(Mathf.Abs(game.CompletionElapsed - heldTime) < .001f, "Background pause freezes the countdown.");
            simulateForeground = false;
            SendMessage("OnApplicationPause", false); SendMessage("OnApplicationFocus", false);
            yield return new WaitForSecondsRealtime(.25f);
            Require(Mathf.Abs(game.CompletionElapsed - heldTime) < .001f, "Focus loss also freezes automatic progression.");
            simulateForeground = true; SendMessage("OnApplicationFocus", true);
            float resumedDeadline = Time.realtimeSinceStartup + 4;
            while (game.CompletionPending && Time.realtimeSinceStartup < resumedDeadline) yield return null;
            Require(game.Campaign.Board.number == 2, "Returning to the game resumes progression once.");
            foreach (var cancel in new[] { "undo", "retry", "choose", "next" })
            {
                PrepareLevelForChecks(0); game.Retry();
                foreach (var id in firstSolution) { game.PlayBud(id); yield return null; }
                if (cancel == "undo") game.Undo();
                else if (cancel == "retry") game.Retry();
                else if (cancel == "choose") PrepareLevelForChecks(4);
                else Submit(game.Root.Q<Button>("next"));
                int chosen = game.Campaign.data.active;
                Require(!game.CompletionPending, "Action cancels pending progression: " + cancel);
                yield return new WaitForSecondsRealtime(BloomCelebration.Duration + .2f);
                Require(game.Campaign.data.active == chosen, "No delayed extra level jump after " + cancel);
            }
            checks.Add("No card, unchanged Pip, sparkles behind him, timed cleanup, settings/background/focus suspension, completed-level replays start fresh, undo/retry/chooser/manual-next cancel delayed navigation");
            PrepareLevelForChecks(8); game.Retry(); yield return Capture("level-09-two-ponds");
            PrepareLevelForChecks(10); game.Retry(); foreach (string id in new[] { "F", "C", "D", "E" }) game.PlayBud(id);
            yield return Capture("level-11-current");
            PrepareLevelForChecks(0); game.Retry(); game.Campaign.data.reducedMotion = false;
            game.PlayBud("C"); Require(game.Busy, "Animation starts."); yield return null; game.Undo();
            Require(!game.Busy && game.Campaign.Current.moves.Count == 0, "Undo cancels animation and restores turn.");
            game.PlayBud("C"); PrepareLevelForChecks(1); Require(!game.Busy && game.Campaign.Board.number == 2, "Navigation cancels animation.");
            game.Retry(); var count = game.Campaign.Current.moves.Count; game.PlayBud("D"); Require(game.Campaign.Current.moves.Count == count, "Dry tap costs no turn.");
            game.PlayBud("E"); SendMessage("OnApplicationPause", true); Require(!game.Busy && game.Campaign.Current.moves.Count == 1, "Pause commits consistent turn.");
            checks.Add("Animated undo, navigation, harmless dry tap and pause");
            var committedProgress = JsonUtility.ToJson(game.Campaign.data);
            simulateForeground = false;
            game.enabled = false;
            Require(!game.Ready && game.Campaign == null && !game.Busy, "Disabled game releases runtime state.");
            SendMessage("OnApplicationPause", true); SendMessage("OnApplicationFocus", false);
            game.enabled = true;
            Require(!game.Ready, "UI is not ready during its initialization frame.");
            SendMessage("OnApplicationPause", true); SendMessage("OnApplicationFocus", false);
            yield return Settle();
            Require(game.Ready && game.Root.panel != null, "Re-enabled game rebuilds its UI.");
            Require(JsonUtility.ToJson(game.Campaign.data) == committedProgress, "Re-enable preserves the committed campaign and isolated save.");
            Require(game.GetComponents<UIDocument>().Length == 1 && game.GetComponents<AudioSource>().Length == 1, "Re-enable does not duplicate UI or audio components.");
            Require(!game.Campaign.data.music && !game.Campaign.data.voice && !game.Campaign.data.vibration && !game.Campaign.data.sound, "All four settings survive a save/reload.");
            Require(game.GetComponentsInChildren<AudioSource>().Length == 4, "Re-enable keeps music, voice and exactly two capped effects channels.");
            Layout();
            checks.Add("Pause/focus while disabled and initializing, re-enable restores progress without duplicate components");
            int beforeChallengeLevel = game.Campaign.data.active;
            string earnedBeforeChallenge = string.Join(",", game.Campaign.data.earned);
            game.ShowLevelPicker(); yield return Settle();
            game.Root.Q<LevelDropdown>("level-picker").Choose(3);
            Submit(game.Root.Q<Button>("level-share")); yield return Settle();
            Require(game.Root.Q<Label>("challenge-code").text == FriendChallenges.Code(game.Campaign.levels[3]), "Share uses the chosen level without navigating.");
            Require(game.Campaign.data.active == beforeChallengeLevel, "Previewing a share preserves the current game.");
            yield return Capture("friend-challenge");
            Submit(game.Root.Q<Button>("enter-challenge")); yield return Settle();
            game.Root.Q<TextField>("challenge-input").value = "incorrect";
            Submit(game.Root.Q<Button>("preview-challenge")); yield return Settle();
            Require(game.Root.Q("challenge-entry-dialog") != null && game.Campaign.data.active == beforeChallengeLevel, "Bad code cannot navigate.");
            game.Root.Q<TextField>("challenge-input").value = FriendChallenges.Code(game.Campaign.levels[3]);
            Submit(game.Root.Q<Button>("preview-challenge")); yield return Settle();
            Require(game.Root.Q("challenge-preview-dialog") != null && game.Campaign.data.active == beforeChallengeLevel, "Valid code shows confirmation before replacing moves.");
            yield return Capture("friend-challenge-preview");
            Submit(game.Root.Q<Button>("play-challenge")); yield return Settle();
            Require(game.Campaign.data.active == 3 && game.Campaign.Current.moves.Count == 0 && game.Campaign.State.outcome == "playing", "Accepted challenge starts fresh.");
            Require(string.Join(",", game.Campaign.data.earned) == earnedBeforeChallenge, "Accepting a challenge preserves collected charms.");
            game.Campaign.data.earned.Remove(game.Campaign.levels[3].id);
            foreach (var size in new[] { new Vector2Int(360, 640), new Vector2Int(390, 844) }) {
                PreviewSize(size.x, size.y); yield return Settle();
                game.ShowReminders(); yield return Settle();
                Require(game.Root.Q("reminders-dialog") != null, "Reminder settings open.");
                Require(!game.Campaign.data.gardenReminders, "No silent notification opt-in.");
                game.Root.Q<DropdownField>("reminder-time").index = 0;
                Require(game.Campaign.data.reminderHour == 9, "Preferred reminder time saves.");
                var bounds = game.Root.Q("reminders-dialog").Q(className: "dialog").worldBound;
                Require(bounds.yMin >= 0 && bounds.yMax <= game.Root.worldBound.yMax + 1, "Reminders fit the viewport.");
                yield return Capture("garden-reminders-" + size.x);
                game.CloseOverlay();
                Layout();
            }
            checks.Add("Friend challenge share preview, invalid-code rejection, confirmation, fresh start with charms retained, opt-in reminders and preferred time at two phone sizes");

            yield return Settle();
        }
    }
}
#endif
