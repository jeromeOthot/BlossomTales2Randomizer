using System;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_TreeLord : CS_TreeLord
    {

        internal void treeLordSpeak()
        {
            if (!Mod_HaveReceivedSeedItem())
            {
                Game1.Dialoger.AddLine("Tree Lord: Lo and behold, a true knight blessed by King Orchid himself. Have you come to aid me?", "treeLord_help", new string[2] { "Yes", "No" });
            }
            else if (Mod_HaveNotPlantedAllTrees())
            {
                string[] array = new string[3] { "Tree Lord: I need you to plant my tree babies. Thank you.", "Tree Lord: Look for the best soil you can find!", "Tree Lord: There were once so many of us. Now only I remain." };
                Game1.Dialoger.AddLine(array[Game1.RandomNumber.Next(array.Length)]);
            }
            else if (Game1.Globals.TreeLord_State == 10)
            {
                Game1.Dialoger.AddLine("Tree Lord: Excellent work! My kind now has a fighting chance. Please accept this with my blessing, knight.", giveHeart);
            }
            else if (Game1.Globals.TreeLord_State == 11)
            {
                Game1.Dialoger.AddLine("Tree Lord: Sweet young knights have helped me in the past, and I'm sure this won't be the last time. Farewell!");
            }
        }

        public void giveHeart()
        {
            Game1.Globals.TreeLord_State = 11;
            Mod_GiveHeart();
            tweener.Timer(3f).OnComplete(moreTalkingHeart);
        }

        private void Mod_GiveHeart()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("treeLordReward", Vector3.Zero);
        }

        private bool Mod_HaveReceivedSeedItem()
        {
            return Game1Extensions.HasLevelPermaObject("treeLordGiftAcorns");
        }

        private bool Mod_HaveNotPlantedAllTrees()
        {
            return Game1.Globals.TreeLord_State < 10;
        }
    }
}
