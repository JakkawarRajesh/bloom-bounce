using System;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;
namespace BloomBounce
{
    // In-panel list avoids the native dropdown popup's oversized width and horizontal pan.
    public sealed class LevelDropdown : VisualElement
    {
        readonly Campaign campaign;
        readonly Button toggle;
        readonly Label selection;
        readonly GardenIcon chevron;
        readonly ScrollView choices;
        readonly Action changed;
        readonly Button[] rows;
        public int SelectedIndex { get; private set; }
        public bool Expanded => choices.style.display.value == DisplayStyle.Flex;
        public LevelDropdown(Campaign campaign, Action changed)
        {
            this.campaign = campaign; this.changed = changed;
            name = "level-picker"; AddToClassList("level-dropdown");
            SelectedIndex = campaign.IsUnlocked(campaign.data.active) ? campaign.data.active : Math.Max(0, campaign.NextUnfinished);
            toggle = new Button(ToggleList) { name = "level-picker-toggle", tooltip = "Choose a level" };
            toggle.AddToClassList("level-picker-toggle"); Add(toggle);
            selection = new Label { pickingMode = PickingMode.Ignore }; selection.AddToClassList("level-picker-value"); toggle.Add(selection);
            chevron = new GardenIcon("chevron"); toggle.Add(chevron);
            choices = new ScrollView(ScrollViewMode.Vertical) { name = "level-options", horizontalScrollerVisibility = ScrollerVisibility.Hidden, verticalScrollerVisibility = ScrollerVisibility.Auto };
            StyleScrollBar(choices.verticalScroller);
            choices.AddToClassList("level-options"); choices.contentContainer.AddToClassList("level-options-content");
            choices.style.display = DisplayStyle.None; Add(choices);
            rows = new Button[campaign.levels.Length];
            for (int i = 0; i < rows.Length; i++)
            {
                int index = i; bool available = campaign.IsUnlocked(i), complete = campaign.IsCompleted(i);
                var row = new Button(() => Choose(index)) { name = "level-option-" + (i + 1), tooltip = available ? LevelGuide.ShortName(campaign.levels[i]) : "Finish level " + (campaign.NextUnfinished + 1) + " to keep going" };
                row.AddToClassList("level-option"); row.EnableInClassList("is-locked", !available); row.SetEnabled(available);
                var number = new Label((i + 1).ToString()) { pickingMode = PickingMode.Ignore }; number.AddToClassList("option-number"); row.Add(number);
                var title = new Label(LevelGuide.ShortName(campaign.levels[i])) { pickingMode = PickingMode.Ignore }; title.AddToClassList("option-title"); row.Add(title);
                var state = new Label(complete ? "Done" : available ? "Play" : "Locked") { pickingMode = PickingMode.Ignore }; state.AddToClassList("option-state"); row.Add(state);
                if (!available) { var icon = new GardenIcon("lock"); icon.AddToClassList("option-lock"); row.Add(icon); }
                rows[i] = row; choices.Add(row);
            }
            choices.RegisterCallback<GeometryChangedEvent>(_ => { if (Expanded) choices.ScrollTo(rows[SelectedIndex]); });
            RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Escape && Expanded) { Collapse(); e.StopImmediatePropagation(); } });
            UpdateSelection();
        }
        internal static void StyleScrollBar(Scroller scrollbar)
        {
            scrollbar.AddToClassList("level-scrollbar");
            scrollbar.lowButton.style.display = DisplayStyle.None;
            scrollbar.highButton.style.display = DisplayStyle.None;
        }
        internal void FitToDialog(ScrollView body, VisualElement overlay)
        {
            void Fit(GeometryChangedEvent evt)
            {
                if (!Expanded || choices.layout.height <= 0) return;
                // Keep the actions in view. Only the list needs to scroll when there is
                // room for at least two rows; on shorter screens the body can still scroll.
                float otherContent = body.contentContainer.layout.height - choices.layout.height;
                float unusedHeight = overlay.contentRect.height - body.parent.layout.height;
                float space = body.contentViewport.layout.height + unusedHeight - otherContent;
                if (!float.IsFinite(space)) return;
                float height = Mathf.Clamp(Mathf.Floor(space) - 2, 106, 212);
                if (Mathf.Abs(height - choices.layout.height) > 1) choices.style.height = height;
            }
            body.contentViewport.RegisterCallback<GeometryChangedEvent>(Fit);
            body.contentContainer.RegisterCallback<GeometryChangedEvent>(Fit);
        }
        void ToggleList()
        {
            if (Expanded) Collapse();
            else { choices.style.display = DisplayStyle.Flex; chevron.style.rotate = new Rotate(new Angle(180)); choices.schedule.Execute(() => choices.ScrollTo(rows[SelectedIndex])); }
        }
        public void Collapse() { choices.style.display = DisplayStyle.None; chevron.style.rotate = new Rotate(new Angle(0)); toggle.Focus(); }
        public bool Choose(int index)
        {
            if (!campaign.IsUnlocked(index)) return false;
            SelectedIndex = index; UpdateSelection(); Collapse(); changed?.Invoke(); return true;
        }
        void UpdateSelection()
        {
            selection.text = "Level " + (SelectedIndex + 1) + "  ·  " + LevelGuide.ShortName(campaign.levels[SelectedIndex]);
            for (int i = 0; i < rows.Length; i++) rows[i].EnableInClassList("is-selected", i == SelectedIndex);
        }
    }
}
