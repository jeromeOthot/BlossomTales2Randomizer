using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_LabSlime : CS_LabSlime
    {
        public void talkAboutSlime()
        {
            //Skip dialog.
        }

        public void giveHeartPiece()
        {
            Mod_SkipDialog();
        }

        public void getHeart()
        {
            Mod_GiveItem();
            Game1.Globals.labSlimeState = 2;
        }

        private void Mod_SkipDialog()
        {
            getHeart();
        }

        private void Mod_GiveItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("labSlime", Vector3.Zero);
        }
    }
}
