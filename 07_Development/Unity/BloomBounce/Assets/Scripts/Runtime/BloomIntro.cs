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
        public bool SkipRequested { get; private set; }
        public bool ReducedMotion { get; }
        readonly VisualElement host, card, pip, bud, bloom, surprise, sleepy;
        readonly VisualElement[] petals = new VisualElement[7];
        readonly Label caption;
        readonly Action bloomSound;
        bool disposed, sounded;

        public BloomIntro(VisualElement parent, bool reducedMotion, Action onBloom = null)
        {
            host = parent; ReducedMotion = reducedMotion; bloomSound = onBloom;
            View = Box("intro-screen", parent); View.name = "launch-intro";
            View.focusable = true;
            View.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
            View.RegisterCallback<PointerUpEvent>(e => { Skip(); e.StopImmediatePropagation(); });
            View.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Escape || e.keyCode == KeyCode.Space || e.keyCode == KeyCode.Return)
                { Skip(); e.StopImmediatePropagation(); }
            });
            View.RegisterCallback<GeometryChangedEvent>(Resize);
            Box("intro-cloud intro-cloud-left", View);
            Box("intro-cloud intro-cloud-right", View);
            card = Box("intro-content", View);
            Text("A TINY GARDEN ADVENTURE", "intro-eyebrow", card);
            Text("Bloom", "intro-title", card);
            Text("Bounce", "intro-title intro-title-bottom", card);
            var stage = Box("intro-stage", card); stage.name = "intro-stage";
            stage.pickingMode = PickingMode.Ignore;
            Box("intro-halo", stage);
            Box("intro-ground", stage);
            pip = Picture("pip", "intro-pip", stage);
            bud = Picture("bud", "intro-bud", stage);
            bloom = Picture("flower", "intro-flower", stage);
            sleepy = Text("z z z", "intro-sleepy", stage);
            surprise = Text("!", "intro-surprise", stage);
            for (int i = 0; i < petals.Length; i++)
            {
                petals[i] = Box("intro-petal", stage);
                petals[i].style.backgroundColor = i % 2 == 0 ? new Color(1, .70f, .77f) : new Color(.97f, .78f, .38f);
            }
            caption = Text("Shh… the garden is snoozing.", "intro-caption", card);
            caption.name = "intro-caption";
            Text("Little blooms. Big adventures.", "intro-tagline", card);
            var skip = new Button(Skip) { text = "Tap anywhere to skip", name = "intro-skip" };
            skip.AddToClassList("intro-skip"); card.Add(skip);
            Pose(0); View.Focus();
        }

        public void Skip() { SkipRequested = true; }

        public IEnumerator Play()
        {
            float duration = ReducedMotion ? .45f : 2.65f;
            while (!disposed && !SkipRequested && Elapsed < duration)
            {
                Pose(Elapsed);
                if (!ReducedMotion && !sounded && Elapsed >= 1.32f)
                { sounded = true; bloomSound?.Invoke(); }
                yield return null;
                Elapsed += Time.unscaledDeltaTime;
            }
            // Keep intercepting touches until the transition is complete.
            for (float t = 0; !disposed && t < .16f; t += Time.unscaledDeltaTime)
            { View.style.opacity = 1 - t / .16f; yield return null; }
        }

        void Pose(float t)
        {
            if (ReducedMotion)
            {
                bud.style.opacity = 0; bloom.style.opacity = 1;
                sleepy.style.opacity = 0; surprise.style.opacity = 0;
                caption.text = "Your little garden is ready.";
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
            sleepy.style.opacity = 1 - Mathf.Clamp01((t - .82f) / .35f);
            surprise.style.opacity = Mathf.Clamp01((t - 1.38f) / .12f) * (1 - Mathf.Clamp01((t - 2.0f) / .25f));
            surprise.style.translate = new Translate(0, -Mathf.Sin(recoil * Mathf.PI) * 8, 0);
            float burst = Mathf.Clamp01((t - 1.34f) / .72f);
            for (int i = 0; i < petals.Length; i++)
            {
                float angle = (-165 + i * 29) * Mathf.Deg2Rad;
                petals[i].style.left = 223 + Mathf.Cos(angle) * (18 + burst * 51);
                petals[i].style.top = 121 + Mathf.Sin(angle) * (20 + burst * 55) + burst * burst * 30;
                petals[i].style.opacity = burst > 0 && burst < 1 ? (1 - burst) * .95f : 0;
                petals[i].style.rotate = new Rotate(new Angle(i * 37 + burst * 90));
            }
            caption.text = t < .78f ? "Shh… the garden is snoozing." : t < 1.3f ? "Just one tiny nudge…" : t < 2.05f ? "Oops. Big bloom!" : "Let’s bounce!";
        }

        void Resize(GeometryChangedEvent e)
        {
            float scale = host.resolvedStyle.width / Mathf.Max(1, Screen.width);
            if (float.IsNaN(scale) || scale <= 0) return;
            View.style.paddingTop = 12 + (Screen.height - Screen.safeArea.yMax) * scale;
            View.style.paddingBottom = 12 + Screen.safeArea.y * scale;
            View.style.paddingLeft = 16 + Screen.safeArea.x * scale;
            View.style.paddingRight = 16 + (Screen.width - Screen.safeArea.xMax) * scale;
        }
        static VisualElement Box(string classes, VisualElement parent)
        {
            var node = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (var name in classes.Split(' ')) node.AddToClassList(name);
            parent.Add(node);
            if (classes == "intro-screen") node.pickingMode = PickingMode.Position;
            return node;
        }
        static Label Text(string text, string classes, VisualElement parent)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (var name in classes.Split(' ')) label.AddToClassList(name);
            parent.Add(label); return label;
        }
        static Image Picture(string asset, string classes, VisualElement parent)
        {
            var image = new Image { image = ArtBank.Get(asset), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            image.AddToClassList(classes); parent.Add(image); return image;
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true; View.UnregisterCallback<GeometryChangedEvent>(Resize); View.RemoveFromHierarchy();
        }
    }
}
