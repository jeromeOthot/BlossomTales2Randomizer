using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    internal class patch_CS_JungleJigsaw : CS_JungleJigsaw
    {
        public void focusOnArch()
        {
            Mod_SkipCameraFocusOnArch();
        }

        public void archtalk()
        {
            Mod_SkipRewardDialog();
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is DragableGeneric)
                {
                    ((DragableGeneric)levelObject).Locked = true;
                }
            }
        }

        public void giveShovel()
        {
            focusCam = false;
            Game1.player.CamOffset = Vector2.Zero;
            Game1.player.HasMoved = false;
            Game1.Globals.ArchJungle_State = 3;
            Mod_GiveItem();
        }

        private void Mod_SkipCameraFocusOnArch()
        {
            archtalk();
        }

        private void Mod_SkipRewardDialog()
        {
            snapPuzzle();
            giveShovel();
        }

        private void Mod_GiveItem()
        {
            //Don't register position.
            RandomizerSingleton.Instance.GiveItemAtLocation("archJungle", Vector3.Zero);
            Game1Extensions.AddLevelPermaObject("archJungle", Vector3.Zero);
        }
    }
}
