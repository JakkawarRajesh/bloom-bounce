using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // A brief Pip performance over the garden, without a card or dismiss button.
    // BloomGame owns navigation; this view only animates and reports completion.
    public sealed class BloomCelebration : IDisposable
    {
        public const float Duration = 2.3f;
        readonly VisualElement view, actor, pip, shadow, glow;
        readonly VisualElement[] sparkles = new VisualElement[24];
        bool motion;
        public float Elapsed { get; private set; }
        public bool Finished { get; private set; }
        public bool Animating => motion && !Finished;

        public BloomCelebration(VisualElement parent, bool reducedMotion)
        {
            motion = !reducedMotion;
            view = Add(parent, "celebration"); view.name = "level-celebration";
            actor = Add(view, "celebration-actor");
            glow = Add(actor, "celebration-glow");
            var burst = Add(actor, "celebration-sparkles"); burst.name = "victory-sparkles";
            Color[] colors = { new Color(1,.76f,.24f), new Color(1,.59f,.69f), new Color(.39f,.74f,.65f), new Color(1,.88f,.49f) };
            for (int i = 0; i < sparkles.Length; i++)
            {
                var sparkle = new Sparkle(colors[i % colors.Length]);
                sparkle.AddToClassList("celebration-sparkle"); burst.Add(sparkle);
                float size = i % 3 == 0 ? 20 : i % 3 == 1 ? 13 : 9;
                sparkle.style.width = size; sparkle.style.height = size;
                sparkles[i] = sparkle;
            }
            shadow = Add(actor, "celebration-shadow");
            pip = new Image { name = "victory-pip", image = ArtBank.Get("pip"), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            pip.AddToClassList("celebration-pip"); actor.Add(pip);
            Pose();
        }
        static VisualElement Add(VisualElement parent, string cls)
        {
            var element = new VisualElement { pickingMode = PickingMode.Ignore };
            element.AddToClassList(cls); parent.Add(element); return element;
        }
        public void Tick(float delta, bool reducedMotion)
        {
            if (Finished) return;
            if (reducedMotion) motion = false;
            Elapsed += Mathf.Max(0, delta);
            Pose();
            Finished = Elapsed >= Duration;
        }
        void Pose()
        {
            // Scale the performance, rather than the board, on shorter phone screens.
            float available = Mathf.Min(view.parent.contentRect.width, view.parent.contentRect.height);
            float fit = available > 0 ? Mathf.Min(1, available / 290f) : 1;
            actor.style.scale = new Scale(new Vector3(fit, fit, 1));
            float fade = motion ? 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.05f, Duration, Elapsed)) : 1;
            view.style.opacity = fade;
            float firstHop = Mathf.Sin(Mathf.Clamp01((Elapsed - .12f) / .55f) * Mathf.PI);
            float secondHop = Mathf.Sin(Mathf.Clamp01((Elapsed - .84f) / .48f) * Mathf.PI);
            float hop = motion ? firstHop * 29 + secondHop * 19 : 0;
            float squash = motion ? Mathf.Sin(Mathf.Clamp01(Elapsed / .18f) * Mathf.PI) * .07f : 0;
            pip.style.translate = new Translate(0, -hop, 0);
            pip.style.scale = new Scale(new Vector3(1 + squash - hop * .001f, 1 - squash + hop * .001f, 1));
            pip.style.rotate = new Rotate(motion ? -firstHop * 7 + secondHop * 6 : 0);
            float ground = 1 - hop * .009f;
            shadow.style.scale = new Scale(new Vector3(ground, ground, 1));
            shadow.style.opacity = .65f - hop * .007f;
            float halo = motion ? 1 + Mathf.Sin(Mathf.Clamp01(Elapsed / .9f) * Mathf.PI) * .15f : 1;
            glow.style.scale = new Scale(new Vector3(halo, halo, 1));
            for (int i = 0; i < sparkles.Length; i++)
            {
                float angle = i * 2.39996f;
                float progress = Mathf.Clamp01((Elapsed - .10f - (i % 3) * .035f) / 1.45f);
                float distance = motion ? Mathf.Lerp(25, 105 + (i % 4) * 9, 1 - Mathf.Pow(1 - progress, 3)) : 102 + (i % 4) * 9;
                float size = i % 3 == 0 ? 20 : i % 3 == 1 ? 13 : 9;
                sparkles[i].style.left = 145 + Mathf.Cos(angle) * distance - size / 2;
                sparkles[i].style.top = 137 + Mathf.Sin(angle) * distance - size / 2 + (motion ? 18 * progress * progress : 0);
                sparkles[i].style.rotate = new Rotate(i * 29 + (motion ? progress * 70 : 0));
                float fadeOut = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.65f, 1, progress));
                sparkles[i].style.opacity = motion ? Mathf.Clamp01(progress * 9) * fadeOut : .8f;
                float twinkle = motion ? .75f + .25f * Mathf.Sin(progress * Mathf.PI) : 1;
                sparkles[i].style.scale = new Scale(new Vector3(twinkle, twinkle, 1));
            }
        }
        public void Dispose() { Finished = true; view.RemoveFromHierarchy(); }

        // Four-point stars, painted behind Pip. No replacement character art is needed.
        sealed class Sparkle : VisualElement
        {
            public Sparkle(Color color)
            {
                pickingMode = PickingMode.Ignore;
                generateVisualContent += context =>
                {
                    var painter = context.painter2D; painter.fillColor = color;
                    float w = contentRect.width, h = contentRect.height;
                    painter.BeginPath();
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = -Mathf.PI / 2 + i * Mathf.PI / 4;
                        float radius = i % 2 == 0 ? .5f : .14f;
                        var point = new Vector2(w * (.5f + Mathf.Cos(angle) * radius), h * (.5f + Mathf.Sin(angle) * radius));
                        if (i == 0) painter.MoveTo(point); else painter.LineTo(point);
                    }
                    painter.ClosePath(); painter.Fill();
                };
            }
        }
    }
}
