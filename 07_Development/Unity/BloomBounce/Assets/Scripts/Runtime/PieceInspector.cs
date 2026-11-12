using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Board-level pointer ownership keeps a long press out of Button.Clickable.
    // Short releases alone activate flowers; holds, drags and cancelled touches never do.
    public sealed class PieceInspector : IDisposable
    {
        sealed class Target { public Func<string> describe; public Action tap; public PieceAccent accent; }
        readonly VisualElement root, board;
        readonly Func<bool> canInspect;
        readonly Dictionary<VisualElement, Target> targets = new Dictionary<VisualElement, Target>();
        IVisualElementScheduledItem delay;
        VisualElement selected, layer, caption;
        Label heading, copy;
        readonly Font regularFont, boldFont;
        Color accentColor;
        Target action;
        Vector2 origin;
        int pointer = -1;
        bool shown, cancelled;
        public bool Pressed => pointer >= 0;
        public bool Visible => layer != null;
        internal string LastDismissal { get; private set; }
        const long HoldMilliseconds = 450;

        public PieceInspector(VisualElement root, VisualElement board, Func<bool> canInspect)
        {
            this.root = root; this.board = board; this.canInspect = canInspect;
            regularFont = GardenTypography.Regular;
            boldFont = GardenTypography.Bold;
            root.RegisterCallback<PointerDownEvent>(RootDown, TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(KeyDown, TrickleDown.TrickleDown);
            board.RegisterCallback<PointerDownEvent>(Down, TrickleDown.TrickleDown);
            board.RegisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
            board.RegisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
            board.RegisterCallback<PointerCancelEvent>(Cancelled, TrickleDown.TrickleDown);
            board.RegisterCallback<PointerCaptureOutEvent>(CaptureLost);
            board.RegisterCallback<MouseDownEvent>(StopMouseDown, TrickleDown.TrickleDown);
            board.RegisterCallback<MouseUpEvent>(StopMouseUp, TrickleDown.TrickleDown);
        }
        public void Add(VisualElement node, Func<string> describe, Action tap = null, PieceAccent accent = PieceAccent.Garden)
        {
            node.pickingMode = PickingMode.Position;
            node.AddToClassList("inspectable");
            targets[node] = new Target { describe = describe, tap = tap, accent = accent };
            // The custom annotation replaces desktop hover tooltip cards too.
            node.tooltip = "";
        }
        public void ResetTargets() { Cancel(); targets.Clear(); }
        void RootDown(PointerDownEvent e)
        {
            if (Pressed && e.pointerId != pointer)
            {
                cancelled = true; delay?.Pause(); Hide();
                e.StopImmediatePropagation();
            }
            else if (!Pressed && Visible) { Hide(); e.StopImmediatePropagation(); }
        }
        void Down(PointerDownEvent e)
        {
            if (e.button != 0) return;
            // Even an unavailable/animated flower must not reach its normal click handler.
            e.StopImmediatePropagation();
            if (Pressed || !canInspect()) return;
            var node = e.target as VisualElement;
            while (node != null && node != board && !targets.ContainsKey(node)) node = node.parent;
            if (node == null || node == board || !targets.TryGetValue(node, out action)) return;
            selected = node; pointer = e.pointerId; origin = e.position; cancelled = shown = false;
            board.CapturePointer(pointer);
            delay = board.schedule.Execute(() =>
            {
                if (!Pressed || cancelled || !canInspect() || selected?.panel == null) return;
                shown = true; Show(action.describe());
            }).StartingIn(HoldMilliseconds);
        }
        void Move(PointerMoveEvent e)
        {
            if (e.pointerId != pointer) return;
            e.StopImmediatePropagation();
            // Once revealed, the explanation is latched until the dismissing tap.
            // Finger drift before lifting must not dismiss it or turn the release into a bloom.
            if (shown) return;
            if (Vector2.Distance(origin, e.position) <= 12) return;
            cancelled = true; delay?.Pause(); Hide();
        }
        void Up(PointerUpEvent e)
        {
            if (e.pointerId != pointer) return;
            e.StopImmediatePropagation();
            bool tap = !shown && !cancelled && canInspect() && selected != null && selected.worldBound.Contains(e.position);
            var invoke = action?.tap;
            delay?.Pause(); delay = null;
            int released = pointer; pointer = -1; action = null;
            if (board.HasPointerCapture(released)) board.ReleasePointer(released);
            if (!shown || cancelled) Hide();
            if (tap) invoke?.Invoke();
        }
        void Cancelled(PointerCancelEvent e) { if (e.pointerId == pointer) { e.StopImmediatePropagation(); Cancel(); } }
        void CaptureLost(PointerCaptureOutEvent e) { if (e.pointerId == pointer) Cancel(); }
        void KeyDown(KeyDownEvent e)
        {
            if (e.keyCode == KeyCode.Escape && (Visible || Pressed)) { Cancel(); e.StopImmediatePropagation(); }
        }
        void StopMouseDown(MouseDownEvent e) { e.StopImmediatePropagation(); }
        void StopMouseUp(MouseUpEvent e) { e.StopImmediatePropagation(); }
        void Show(string text)
        {
            Hide();
            if (string.IsNullOrEmpty(text)) return;
            board.AddToClassList("inspecting");
            selected.AddToClassList("inspected-piece");
            layer = new VisualElement { name = "piece-explanation", pickingMode = PickingMode.Ignore };
            layer.AddToClassList("piece-explanation"); root.Add(layer);
            caption = new VisualElement { name = "piece-explanation-copy", pickingMode = PickingMode.Ignore };
            caption.AddToClassList("piece-explanation-copy"); layer.Add(caption);
            int separator = text.IndexOf(" · ", StringComparison.Ordinal);
            heading = new Label(separator < 0 ? "" : text.Substring(0, separator))
                { name = "piece-explanation-name", pickingMode = PickingMode.Ignore, enableRichText = false };
            copy = new Label(separator < 0 ? text : text.Substring(separator + 3))
                { name = "piece-explanation-text", pickingMode = PickingMode.Ignore, enableRichText = false };
            heading.AddToClassList("piece-explanation-name"); copy.AddToClassList("piece-explanation-text");
            // Use the actual bold face for the name; keep the explanation light and readable.
            heading.style.unityFontDefinition = FontDefinition.FromFont(boldFont);
            copy.style.unityFontDefinition = FontDefinition.FromFont(regularFont);
            accentColor=GardenTypography.AccentColor(action.accent);
            heading.style.color=accentColor;
            caption.Add(heading); caption.Add(copy);
            layer.generateVisualContent += DrawLine;
            layer.RegisterCallback<GeometryChangedEvent>(_ => Position());
            caption.RegisterCallback<GeometryChangedEvent>(_ => Position());
            heading.RegisterCallback<GeometryChangedEvent>(_ => Position());
            copy.RegisterCallback<GeometryChangedEvent>(_ => Position());
            Position();
        }
        void Position()
        {
            if (layer == null || selected?.panel == null) return;
            Rect area = board.worldBound, target = selected.worldBound;
            const float inset = 10, gap = 28;
            area = new Rect(area.x + inset, area.y + inset, area.width - inset * 2, area.height - inset * 2);
            float left = target.xMin - gap - area.xMin, right = area.xMax - target.xMax - gap;
            bool beside = Mathf.Max(left, right) >= 155;
            bool onRight = right >= left;
            float width = Mathf.Min(190, beside ? Mathf.Max(left, right) : area.width);
            caption.style.width = width;
            float titleHeight = Mathf.Ceil(heading.MeasureTextSize(heading.text, width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined).y);
            float bodyHeight = Mathf.Ceil(copy.MeasureTextSize(copy.text, width, VisualElement.MeasureMode.Exactly, 0, VisualElement.MeasureMode.Undefined).y);
            if (float.IsNaN(titleHeight) || float.IsNaN(bodyHeight)) return;
            heading.style.height = titleHeight; copy.style.height = bodyHeight;
            float height = titleHeight + 4 + bodyHeight;
            float x, y;
            if (beside)
            {
                x = onRight ? target.xMax + gap : target.xMin - gap - width;
                y = Mathf.Clamp(target.center.y - height / 2, area.yMin, area.yMax - height);
            }
            else
            {
                x = Mathf.Clamp(target.center.x - width / 2, area.xMin, area.xMax - width);
                // If neither side has room, stay immediately above/below the piece.
                float above = target.yMin - area.yMin, below = area.yMax - target.yMax;
                bool placeAbove = above >= height + gap || above >= below;
                y = placeAbove ? target.yMin - gap - height : target.yMax + gap;
                y = Mathf.Clamp(y, area.yMin, area.yMax - height);
            }
            var position = layer.WorldToLocal(new Vector2(x, y));
            caption.style.left = position.x; caption.style.top = position.y;
            caption.style.height = height;
            layer.MarkDirtyRepaint();
        }
        void DrawLine(MeshGenerationContext context)
        {
            if (selected?.panel == null || caption == null || caption.worldBound.height <= 0) return;
            var target = selected.worldBound; var label = caption.worldBound;
            Vector2 start, end;
            if (label.xMin >= target.xMax || label.xMax <= target.xMin)
            {
                bool right = label.xMin >= target.xMax;
                float y = Mathf.Clamp(target.center.y, label.yMin + 8, label.yMax - 8);
                start = new Vector2(right ? target.xMax + 2 : target.xMin - 2, y);
                end = new Vector2(right ? label.xMin - 6 : label.xMax + 6, y);
            }
            else
            {
                bool above = label.center.y < target.center.y;
                float x = Mathf.Clamp(target.center.x, label.xMin + 8, label.xMax - 8);
                start = new Vector2(x, above ? target.yMin - 2 : target.yMax + 2);
                end = new Vector2(x, above ? label.yMax + 6 : label.yMin - 6);
            }
            start = layer.WorldToLocal(start); end = layer.WorldToLocal(end);
            var pen = context.painter2D; pen.lineCap = LineCap.Round;
            // A short, quiet connector; no line across the garden and no popup background.
            pen.lineWidth = 4; pen.strokeColor = new Color(1,.976f,.929f); Trace(pen,start,end);
            pen.lineWidth = 1.5f; pen.strokeColor = accentColor; Trace(pen,start,end);
        }
        static void Trace(Painter2D pen, Vector2 start, Vector2 end)
        { pen.BeginPath(); pen.MoveTo(start); pen.LineTo(end); pen.Stroke(); }
        void Hide([System.Runtime.CompilerServices.CallerMemberName] string caller = null)
        {
            if(layer != null) LastDismissal = caller;
            layer?.RemoveFromHierarchy(); layer = null; caption = null; heading = null; copy = null;
            board.RemoveFromClassList("inspecting");
            selected?.RemoveFromClassList("inspected-piece");
        }
        public void Cancel([System.Runtime.CompilerServices.CallerMemberName] string caller = null)
        {
            delay?.Pause(); delay = null; Hide(caller);
            int released = pointer; pointer = -1; action = null; selected = null; shown = cancelled = false;
            if (released >= 0 && board.HasPointerCapture(released)) board.ReleasePointer(released);
        }
        public void Dispose()
        {
            Cancel(); targets.Clear();
            root.UnregisterCallback<PointerDownEvent>(RootDown, TrickleDown.TrickleDown);
            root.UnregisterCallback<KeyDownEvent>(KeyDown, TrickleDown.TrickleDown);
            board.UnregisterCallback<PointerDownEvent>(Down, TrickleDown.TrickleDown);
            board.UnregisterCallback<PointerMoveEvent>(Move, TrickleDown.TrickleDown);
            board.UnregisterCallback<PointerUpEvent>(Up, TrickleDown.TrickleDown);
            board.UnregisterCallback<PointerCancelEvent>(Cancelled, TrickleDown.TrickleDown);
            board.UnregisterCallback<PointerCaptureOutEvent>(CaptureLost);
            board.UnregisterCallback<MouseDownEvent>(StopMouseDown, TrickleDown.TrickleDown);
            board.UnregisterCallback<MouseUpEvent>(StopMouseUp, TrickleDown.TrickleDown);
        }
    }
}
