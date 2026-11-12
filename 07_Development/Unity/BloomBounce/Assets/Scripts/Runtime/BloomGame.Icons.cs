using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UIElements;
namespace BloomBounce
{
    public sealed partial class BloomGame
    {
        bool iconChangePending;
        void ShowIconChoices()
        {
            if (!Ready) return;
            var dialog = Dialog("Pip's app icon", "icon-dialog");
            Text("Choose a little sky for Pip. Your phone will confirm the change.", "dialog-subtitle", dialog);
            var choices = Box("icon-choices", dialog); choices.name = "icon-choices";
            foreach (string theme in new[] { "Morning", "Afternoon", "Night" })
            {
                string chosen = theme;
                Button(theme == "Night" ? "Sleeping Pip" : theme + " Pip", () =>
                {
                    if (iconChangePending) return;
                    iconChangePending = true; choices.SetEnabled(false);
                    LauncherIcons.Choose(chosen, gameObject.name);
                }, choices, "action settings-action");
            }
            choices.SetEnabled(!iconChangePending);
            Text("", "settings-note", dialog).name = "icon-result";
        }
        [Preserve] public void OnLauncherIconChanged(string result)
        {
            iconChangePending = false;
            root?.Q("icon-choices")?.SetEnabled(true);
            var label = root?.Q<Label>("icon-result");
            if (label != null) label.text = result == "success" ? "Pip's new look is ready." : "Your phone couldn't change the icon. Please try again.";
        }
    }
}
