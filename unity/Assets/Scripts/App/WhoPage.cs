using Cubewise.Cube;
using TMPro;
using UnityEngine;

namespace Cubewise
{
    /* A phone that brothers and sisters share: who's playing now? Each child is a colour of the cube, with how far they've
       come under it, and a tap makes the app theirs. Another child is added in the grown-ups' corner. */
    public sealed class WhoPage : Page
    {
        public override void Build()
        {
            TopBar(Words.Say("who.title"), App.Home);
            var players = Save.Family.players;
            for (int index = 0; index < players.Count; index++)
            {
                int player = players[index];
                var progress = Save.Of(player);
                var key = Ui.Button(Root, "", () => App.Become(player), false, null, 50, 64);
                var rect = key.GetComponent<RectTransform>();
                rect.Pin(0.5f, 1, 460, 400, (index % 2 - 0.5f) * 500, -230 - index / 2 * 440);
                Badge(key.Face.transform, player, 190).Pin(0.5f, 1, 190, 190, 0, -44);
                /* how far they are with the course they're on */
                var learning = progress.Now;
                string far = learning.Finished ? Words.Say(progress.Course.Key("home.master")) : learning.DoneCount == 0 ? Words.Say("who.new")
                    : Words.Say("home.done", learning.DoneCount, progress.Course.Count);
                var label = Ui.Label(key.Face.transform, far, 40, true, TextAlignmentOptions.Center, Ui.Ink);
                label.rectTransform.Fill(24, 26, 24, 250);
                label.enableAutoSizing = true; label.fontSizeMin = 28; label.fontSizeMax = 40;
                /* the one who played last: a line round theirs */
                if (player == Save.Player) Ui.Picture(key.transform, "last", Shapes.Outline(64), Ui.Ink).rectTransform.Fill(-10, -10, -10, -10);
                Motion.Arrive(rect, 0.05f * index);
            }
        }

        /* a child's sign: a little cube on their colour */
        public static RectTransform Badge(Transform parent, int player, float size)
        {
            var disc = Ui.Picture(parent, "badge", Shapes.Disc, Save.Badge(player));
            Ui.Picture(disc.transform, "cube", Shapes.Cube, Save.BadgeInk(player)).rectTransform.Pin(0.5f, 0.5f, size * 0.56f, size * 0.56f);
            return disc.rectTransform;
        }
    }
}
