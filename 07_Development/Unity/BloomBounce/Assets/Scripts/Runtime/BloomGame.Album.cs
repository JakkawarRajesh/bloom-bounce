using System;
using System.Linq;
using BloomBounce.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace BloomBounce
{
    public sealed partial class BloomGame
    {
        sealed class FriendCard
        {
            public readonly string name, title, story, greeting, number;
            public FriendCard(string name, string title, string story, string greeting, string number)
            {
                this.name = name; this.title = title; this.story = story; this.greeting = greeting; this.number = number;
            }
        }

        static readonly FriendCard[] albumFriends = {
            new FriendCard("Pip", "Meadow hopper", "Pip counts the stepping stones on the way home. There’s always time for one more hop.", "One more bounce?", "01"),
            new FriendCard("Nori", "Lily keeper", "Nori waits on the lily until Pip is safely across. Then come two little ear wiggles.", "You go first!", "02"),
            new FriendCard("Mallow", "Moonlit dreamer", "Mallow follows the smell of honey and saves the sunniest doorstep for a nap.", "Five more petals…", "03")
        };
        string revealingCard;

        static string Friendship(int n) => n >= 8 ? "Best friends" : n >= 4 ? "Good friends" : "We’ve met";
        int GardensWith(FriendCard card) => Campaign.levels.Count(b => Campaign.data.earned.Contains(b.id) &&
            b.pets.Any(p => CompanionLook.Name(p.id, b.number) == card.name));
        string FriendshipNews()
        {
            foreach (var friend in Campaign.Board.pets)
            {
                var card = albumFriends.FirstOrDefault(c => c.name == CompanionLook.Name(friend.id, Campaign.Board.number));
                if (card == null) continue;
                int n = GardensWith(card);
                if (n == 4 || n == 8) return card.name + " · " + Friendship(n) + "!";
            }
            return null;
        }

        VisualElement AlbumPage(bool memories)
        {
            var body = Dialog(memories ? "Garden memories" : "My cards", memories ? "memories-dialog" : "album-dialog");
            var tabs = Box("album-tabs", body);
            var friends = Button("Friends", ShowAlbum, tabs, "album-tab");
            var keepsakes = Button("Memories", ShowMemories, tabs, "album-tab");
            var selected = memories ? keepsakes : friends;
            selected.AddToClassList("selected-tab"); selected.SetEnabled(false);
            return body;
        }

        public void ShowAlbum()
        {
            if (!Ready) return;
            if (Busy) FinishTurn();
            var body = AlbumPage(false);
            var binder = Box("binder", body);
            foreach (var card in albumFriends.Where(c => Campaign.data.cards.Contains(c.name)))
            {
                var slot = Button("", () => ShowFriendCard(card, false), binder, "binder-slot");
                slot.name = "card-" + card.name.ToLowerInvariant(); slot.tooltip = "Open " + card.name + "’s card";
                DrawCard(slot, card, false, true);
            }
            if (binder.childCount == 0) Text("Bring a friend home to collect your first card.", "guide-copy", body);
        }

        void RevealNextCard()
        {
            var card = albumFriends.FirstOrDefault(c => c.name == Campaign.data.unopenedCards[0]);
            if (card != null) ShowFriendCard(card, true);
            else { Campaign.data.unopenedCards.RemoveAt(0); Save(); }
        }

        VisualElement DrawCard(VisualElement parent, FriendCard card, bool back, bool mini)
        {
            string art = card.name.ToLowerInvariant();
            var rim = Box("trading-card card-" + art + (mini ? " mini-card" : ""), parent);
            var paper = Box("card-paper", rim);
            var heading = Box("card-heading", paper);
            Text(back ? "Bloom Bounce" : card.name, "card-name", heading);
            Text(card.number, "print-number", heading);
            var picture = Box("card-window", paper);
            picture.Add(new CardLandscape(art));
            Picture(back ? art + "-home" : art, "card-illustration", picture);
            if (back)
            {
                Text("Home notes", "card-title", paper);
                Text(card.story, "card-story", paper);
            }
            else
            {
                Text(card.title, "card-title", paper);
                if (!mini) Text("“" + card.greeting + "”", "card-story", paper);
            }
            var footer = Box("card-footer", paper);
            Text(mini ? Friendship(GardensWith(card)) : "Friends of the Garden", "card-imprint", footer);
            return rim;
        }

        void ShowFriendCard(FriendCard card, bool reward)
        {
            if (!Campaign.data.cards.Contains(card.name)) return;
            var body = Dialog(reward ? "New friend card!" : "Friend card", reward ? "reward-card-dialog" : "friend-card-dialog");
            if (reward) revealingCard = card.name;
            bool back = reward && !Campaign.data.reducedMotion;
            bool moving = false;
            Button face = null;
            void PaintCard() { face.Clear(); DrawCard(face, card, back, false); }
            void Flip(bool entrance)
            {
                if (moving) return;
                if (!entrance) Feedback.React(true, card.name);
                if (Campaign.data.reducedMotion) { back = !back; PaintCard(); return; }
                moving = true;
                double start = Time.realtimeSinceStartupAsDouble;
                bool swapped = false;
                IVisualElementScheduledItem task = null;
                task = face.schedule.Execute(() => {
                    float t = Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - start) / (entrance ? .72f : .4f));
                    if (!swapped && t >= .5f) { back = !back; PaintCard(); swapped = true; }
                    float turn = Mathf.Abs(Mathf.Cos(t * Mathf.PI));
                    face.style.scale = new Scale(new Vector3(Mathf.Max(.035f, turn), 1, 1));
                    face.style.rotate = new Rotate(entrance ? Mathf.Lerp(-6, 0, t) : 0);
                    if (t >= 1) { moving = false; task.Pause(); }
                }).Every(16);
            }
            face = Button("", () => Flip(false), body, "card-in-hand");
            face.tooltip = "Turn " + card.name + "’s card over";
            PaintCard();
            if (back) Flip(true);
            Text("Tap card to turn it over", "card-instruction", body);
            if (reward) Button("Keep card", CloseOverlay, body, "action primary settings-action").name = "keep-card";
            else Button("Back to cards", ShowAlbum, body, "action settings-action");
        }

        void ShowMemories()
        {
            var body = AlbumPage(true);
            int shown = 0;
            void Memory(int number, string title, string art)
            {
                var level = Campaign.levels.FirstOrDefault(b => b.number == number);
                bool finale = art == "pip-home";
                if (level == null || (finale ? Campaign.NextUnfinished >= 0 : !Campaign.data.earned.Contains(level.id))) return;
                shown++;
                var row = Box("album-row", body);
                VisualElement icon;
                if (art == "rose") { icon = new RoseBloom(2); row.Add(icon); }
                else if (art == "leaf") { icon = new GardenGlyph("leaf", true); row.Add(icon); }
                else icon = Picture(art, "", row);
                icon.AddToClassList("album-thumb");
                var copy = Box("guide-content", row);
                Text(title, "guide-title", copy);
                Text(finale ? "Every garden complete" : "Earned in Level " + number, "guide-copy", copy);
            }
            Memory(2, "The first ripple", "pond");
            Memory(4, "A stone to lean on", "rock");
            Memory(7, "Across the lily pad", "lily");
            Memory(17, "Keeper of the gate", "leaf");
            Memory(21, "Petal by petal", "rose");
            Memory(24, "Everyone home", "pip-home");
            if (shown == 0) Text("Your garden memories will appear here.", "guide-copy", body);
        }
    }
}
