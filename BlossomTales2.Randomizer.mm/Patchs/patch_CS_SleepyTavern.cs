using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_SleepyTavern : CS_SleepyTavern
    {
        //Private fields to make the code compile.
        private Puppet bard;
        private bool showSheet;
        private bool shownotes;

        internal void bardDialog()
        {
            int num = 0;
            if (Game1.player.Inventory.Contains(EquipableItem.ItemList.Guitar))
            {
                num = 1;
            }
            else if (Game1.player.Inventory.Contains(EquipableItem.ItemList.Accordian))
            {
                num = 2;
            }
            if (Game1.Globals.BlossomdaleBard_State == 0)
            {
                Game1.Globals.BlossomdaleBard_State = 1;
                if (num == 0)
                {
                    Game1.Dialoger.AddLine("Bard: Hi <B>Lily. I'm just taking a break.");
                    return;
                }
                Game1.player.RemovePlayerControls = true;
                Mod_SkipBardDialog();
                Game1.Globals.BlossomdaleBard_State = 2;
            }
            else if (Game1.Globals.BlossomdaleBard_State == 1)
            {
                if (num == 0)
                {
                    Game1.Dialoger.AddLine("Bard: My fingers need a rest.");
                    return;
                }
                Game1.player.RemovePlayerControls = true;
                Mod_SkipBardDialog();
                Game1.Globals.BlossomdaleBard_State = 2;
            }
            else if (Game1.Globals.BlossomdaleBard_State == 2)
            {
                Game1.Dialoger.AddLine("Bard: You are welcome.");
            }
        }

        public void startLesson()
        {
            //Skip lesson
            learntLesson();
        }

        public void learntLesson()
        {
            Mod_GiveSong();
            showSheet = false;
            Game1.player.StopUpdating = false;
            Game1.player.RemovePlayerControls = true;
            Mod_SkipPerformance();
        }

        public void finishBardDialog()
        {
            Game1.player.ClearPlayer();
            Game1.player.Direction = 3;
            Game1.player.SongTimer = 0;
            Mod_SkipPostLessonDialog();
        }

        private void Mod_SkipBardDialog()
        {
            startLesson();
        }

        private void Mod_GiveSong()
        {
            string location = bard.name + "_song";
            RandomizerSingleton.Instance.GiveItemAtLocation(location, Vector3.Zero);
            Game1Extensions.AddLevelPermaObject(location, Vector3.Zero);
        }

        private void Mod_SkipPerformance()
        {
            tweener.Timer(2f).OnComplete(finishBardDialog);
        }

        private void Mod_SkipPostLessonDialog()
        {
            goPlayer();
        }
    }
}
