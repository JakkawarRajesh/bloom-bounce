using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // Sprite poses preserve the approved character outlines and affect only the face.
    public sealed class PetFace : Image
    {
        readonly string friend;
        readonly string artwork;
        public string DisplayName { get; }
        public string ArtKey => artwork;
        string pose;
        public bool Sad { get; }
        public bool Blinking { get; private set; }

        public PetFace(string id, bool sad, int level = 1)
        {
            friend = id.ToLowerInvariant(); Sad = sad;
            artwork = CompanionLook.Art(id, level); DisplayName = CompanionLook.Name(id, level);
            name = "face-" + friend;
            scaleMode = ScaleMode.ScaleToFit; pickingMode = PickingMode.Ignore;
            AddToClassList("pet-image");
        }

        public void Pose(float clock, bool reducedMotion)
        {
            // Different periods keep the pair from blinking in synchrony.
            float phase = Mathf.Repeat(clock + (friend == "nori" ? 1.8f : 0), friend == "nori" ? 5.3f : 4.1f);
            Blinking = !reducedMotion && phase < .19f;
            string eyelids = !Blinking ? "" : phase < .045f || phase > .145f ? "-half" : "-blink";
            string next = artwork + (Sad ? "-sad" : "") + eyelids;
            if (pose == next) return;
            pose = next; image = ArtBank.Get(next);
        }
    }
}
