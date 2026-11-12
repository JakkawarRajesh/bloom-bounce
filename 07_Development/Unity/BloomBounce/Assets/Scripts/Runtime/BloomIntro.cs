using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // A short welcome, never a pretend loading percentage or a gate on saved progress.
    public sealed class BloomIntro : IDisposable
    {
        public VisualElement View { get; }
        public float Elapsed { get; private set; }
        public bool FinishedEarly { get; private set; }
        public bool ReducedMotion { get; }
        readonly VisualElement host, card, pip, bud, bloom;
        readonly VisualElement[] petals = new VisualElement[7];
        readonly Label bloomTitle, bounceTitle;
        readonly Action bloomSound;
        bool disposed, sounded;

        public BloomIntro(VisualElement parent, bool reducedMotion, Action onBloom = null)
        {
            host = parent; ReducedMotion = reducedMotion; bloomSound = onBloom;
            View = Box("intro-screen", parent); View.name = "launch-intro";
            View.focusable = true;
            // Consume input for the brief animation; taps and keys never skip or play a hidden bud.
            View.RegisterCallback<PointerDownEvent>(e => e.StopImmediatePropagation());
            View.RegisterCallback<PointerUpEvent>(e => e.StopImmediatePropagation());
            View.RegisterCallback<PointerCancelEvent>(e => e.StopImmediatePropagation());
            View.RegisterCallback<KeyDownEvent>(e => e.StopImmediatePropagation());
            View.RegisterCallback<NavigationSubmitEvent>(e => e.StopImmediatePropagation());
            View.RegisterCallback<GeometryChangedEvent>(Resize);
            card = Box("intro-content", View); card.name = "intro-content";
            card.RegisterCallback<GeometryChangedEvent>(Resize);
            bloomTitle = new Label("Bloom") { name = "intro-title-bloom", pickingMode = PickingMode.Ignore };
            bloomTitle.AddToClassList("intro-title"); card.Add(bloomTitle);
            bounceTitle = new Label("Bounce") { name = "intro-title-bounce", pickingMode = PickingMode.Ignore };
            bounceTitle.AddToClassList("intro-title"); bounceTitle.AddToClassList("intro-title-bottom"); card.Add(bounceTitle);
            var stage = Box("intro-stage", card); stage.name = "intro-stage";
            stage.pickingMode = PickingMode.Ignore;
            Box("intro-halo", stage);
            Box("intro-ground", stage);
            pip = Picture("pip", "intro-pip", stage); pip.name = "intro-pip";
            bud = Picture("bud", "intro-bud", stage);
            bloom = Picture("flower", "intro-flower", stage); bloom.name = "intro-flower";
            for (int i = 0; i < petals.Length; i++)
            {
                petals[i] = Box("intro-petal", stage);
                petals[i].style.backgroundColor = i % 2 == 0 ? new Color(1, .70f, .77f) : new Color(.97f, .78f, .38f);
            }
            Pose(0); View.Focus();
        }

        // Lifecycle cleanup only, never bound to a button, key or touch.
        public void FinishForBackground() { FinishedEarly = true; }

        public IEnumerator Play()
        {
            float duration = ReducedMotion ? .45f : 2.65f;
            // Let UI Toolkit lay out and paint once before timing the entrance.
            while (!disposed && !FinishedEarly &&
                (View.panel == null || !(card.resolvedStyle.width > 0) || !(card.resolvedStyle.height > 0)))
                yield return null;
            if (!disposed && !FinishedEarly) yield return null;
            while (!disposed && !FinishedEarly && Elapsed < duration)
            {
                Pose(Elapsed);
                if (!ReducedMotion && !sounded && Elapsed >= 1.32f)
                { sounded = true; bloomSound?.Invoke(); }
                yield return null;
                // Loading, shader warm-up or resuming the Editor must not eat the entrance.
                Elapsed += Mathf.Clamp(Time.unscaledDeltaTime, 0, .05f);
            }
            // Keep intercepting touches until the transition is complete.
            for (float t = 0; !disposed && t < .16f; t += Mathf.Clamp(Time.unscaledDeltaTime, 0, .05f))
            { View.style.opacity = 1 - t / .16f; yield return null; }
        }

        void Pose(float t)
        {
            PoseTitle(bloomTitle, ReducedMotion ? 1 : t / .76f, 6, -3);
            PoseTitle(bounceTitle, ReducedMotion ? 1 : (t - .18f) / .96f, 12, 5);
            if (ReducedMotion)
            {
                bud.style.opacity = 0; bloom.style.opacity = 1;
                foreach (var petal in petals) petal.style.opacity = 0;
                return;
            }
            float arrival = Mathf.Clamp01(t / .72f);
            float nudge = Mathf.Sin(Mathf.Clamp01((t - .78f) / .48f) * Mathf.PI);
            float recoil = Mathf.Clamp01((t - 1.36f) / .5f);
            float hop = Mathf.Sin(arrival * Mathf.PI) * 17 + Mathf.Sin(recoil * Mathf.PI) * 26;
            pip.style.translate = new Translate(Mathf.Lerp(-20, 0, arrival) + nudge * 13 - recoil * 5, -hop, 0);
            float squash = nudge * .045f - Mathf.Sin(recoil * Mathf.PI) * .04f;
            pip.style.scale = new Scale(new Vector3(1 + squash, 1 - squash, 1));
            pip.style.rotate = new Rotate(new Angle(-nudge * 7 + Mathf.Sin(recoil * Mathf.PI) * 9));
            float opening = Mathf.Clamp01((t - 1.3f) / .43f);
            bud.style.opacity = 1 - Mathf.Clamp01(opening * 3);
            bud.style.rotate = new Rotate(new Angle(Mathf.Sin(t * 23) * 9 * nudge));
            float pop = opening < .7f ? Mathf.Lerp(.35f, 1.12f, opening / .7f) : Mathf.Lerp(1.12f, 1, (opening - .7f) / .3f);
            bloom.style.scale = new Scale(new Vector3(pop, pop, 1));
            bloom.style.opacity = Mathf.Clamp01(opening * 4);
            float burst = Mathf.Clamp01((t - 1.34f) / .72f);
            for (int i = 0; i < petals.Length; i++)
            {
                float angle = (-165 + i * 29) * Mathf.Deg2Rad;
                petals[i].style.left = 223 + Mathf.Cos(angle) * (18 + burst * 51);
                petals[i].style.top = 121 + Mathf.Sin(angle) * (20 + burst * 55) + burst * burst * 30;
                petals[i].style.opacity = burst > 0 && burst < 1 ? (1 - burst) * .95f : 0;
                petals[i].style.rotate = new Rotate(new Angle(i * 37 + burst * 90));
            }
        }

        static void PoseTitle(Label word, float progress, float height, float tilt)
        {
            float t = Mathf.Clamp01(progress);
            float rise = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .6f));
            float size = t < .6f ? Mathf.Lerp(.72f, 1.07f, rise) : Mathf.Lerp(1.07f, 1, Mathf.SmoothStep(0, 1, (t - .6f) / .4f));
            float hop = Mathf.Sin(t * Mathf.PI);
            word.style.opacity = Mathf.Clamp01(t / .24f);
            word.style.translate = new Translate(0, t >= 1 ? 0 : (1 - rise) * 14 - hop * height, 0);
            word.style.scale = new Scale(new Vector3(size, size, 1));
            word.style.rotate = new Rotate(new Angle(t >= 1 ? 0 : hop * (1 - t) * tilt));
        }

        void Resize(GeometryChangedEvent e)
        {
            float scale = host.resolvedStyle.width / Mathf.Max(1, Screen.width);
            if (float.IsNaN(scale) || scale <= 0) return;
            View.style.paddingTop = 12 + (Screen.height - Screen.safeArea.yMax) * scale;
            View.style.paddingBottom = 12 + Screen.safeArea.y * scale;
            View.style.paddingLeft = 16 + Screen.safeArea.x * scale;
            View.style.paddingRight = 16 + (Screen.width - Screen.safeArea.xMax) * scale;
            // Also fit the welcome in a short Editor viewport or a phone with large safe insets.
            float width = View.resolvedStyle.width - View.resolvedStyle.paddingLeft - View.resolvedStyle.paddingRight;
            float height = View.resolvedStyle.height - View.resolvedStyle.paddingTop - View.resolvedStyle.paddingBottom;
            if (width > 0 && height > 0 && card.layout.width > 0 && card.layout.height > 0)
            {
                float fit = Mathf.Min(1, Mathf.Min(width / card.layout.width, height / card.layout.height));
                card.style.scale = new Scale(new Vector3(fit, fit, 1));
            }
        }
        static VisualElement Box(string classes, VisualElement parent)
        {
            var node = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (var name in classes.Split(' ')) node.AddToClassList(name);
            parent.Add(node);
            if (classes == "intro-screen") node.pickingMode = PickingMode.Position;
            return node;
        }
        static Image Picture(string asset, string classes, VisualElement parent)
        {
            var image = new Image { image = ArtBank.Get(asset), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            image.AddToClassList(classes); parent.Add(image); return image;
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; View.UnregisterCallback<GeometryChangedEvent>(Resize);
            card.UnregisterCallback<GeometryChangedEvent>(Resize); View.RemoveFromHierarchy();
        }
    }
}
