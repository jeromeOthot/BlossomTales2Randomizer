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
    }
}
