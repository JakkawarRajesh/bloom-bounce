using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    // A bud peeks out beside a friend's feet. The approved friend sprite stays full size.
    // This is a view of the same board piece, not an extra playable flower.
    public sealed class OccupiedBud : VisualElement
    {
        public string Id { get; }
        public bool Dry { get; }
        public VisualElement Art { get; }
        public Label Letter { get; }
        readonly bool honey;

        public OccupiedBud(Bud bud, GameState state)
        {
            Id = bud.id; Dry = Rules.NeedsWater(bud) && !state.watered.Contains(Id); honey = bud.bell;
            name = "occupied-bud-" + Id; AddToClassList("occupied-bud"); pickingMode = PickingMode.Ignore;
            bool spent = Rules.Spent(state, bud);
            Art = honey ? (VisualElement)new HoneyPot(spent) : bud.echo ? new RoseBloom(state.used.Count(id => id == Id)) : bud.thirsty && !spent ? new ThirstyBud(!Dry, true) : new BloomFlower(spent);
            Art.AddToClassList("occupied-bud-art"); Art.pickingMode = PickingMode.Ignore; Add(Art);
            Letter = new Label(Id) { pickingMode = PickingMode.Ignore };
            Letter.AddToClassList("occupied-bud-letter"); Add(Letter);
        }

        public Vector2 BlossomWorld
        {
            get
            {
                if (Art is ThirstyBud thirsty) return thirsty.BlossomWorld;
                var rect = Art.worldBound;
                float size = Mathf.Min(rect.width, rect.height);
                return rect.center + new Vector2(honey ? 0 : -.09f, honey ? -.2f : -.08f) * size;
            }
        }
    }
}
