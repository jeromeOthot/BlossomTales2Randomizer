using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_CupGame : CS_CupGame
    {
        //Private fields to make the code compile.
        private float cp1x;
        private float cp2x;
        private float cp3x;
        private int goldCup = 3;
        private bool showGold;

        internal void PickedUpCup(int x)
        {
            if (Game1.Globals.CampCups_State == 1 && ((x == (int)cp1x && goldCup == 1) || (x == (int)cp2x && goldCup == 2) || (x == (int)cp3x && goldCup == 3)))
            {
                DialogLibrary.RunLine(141);
                //Remove state update to prevent minigame from being playable again when dialog is skipped.
            }
            else if (Game1.Globals.CampCups_State == 1)
            {
                Game1.Globals.CampCups_State = 2;
                DialogLibrary.RunLine(142);
            }
        }

        internal void GiveGold()
        {
            Game1.Globals.CampCups_State = 10;
            showGold = false;
            Game1.player.PickedUpObject = false;
            if (Game1.player.PickedObject != null)
            {
                Game1.player.PickedObject.Alive = false;
            }
            Game1.player.PickedObject = null;
            Game1.player.ClearPlayer();
            Mod_GiveItem();
        }

        private void Mod_GiveItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("campCups", Vector3.Zero);
        }
    }
}
