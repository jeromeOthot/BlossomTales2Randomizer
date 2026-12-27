using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using MonoMod;

namespace BlossomTales2
{
    public class patch_CS_UFO : CS_UFO
    {
        //Private field to make code compile.
        private Puppet lily;

        public extern void orig_lowerLilyInShip();
        public void lowerLilyInShip()
        {
            orig_lowerLilyInShip();

            //Randomize enemies instead of choosing.
            foreach (Enemy enemy in Game1.CurrentLevel.Enemies)
                enemy.Row = Game1.RandomNumber.Next(0,2);
        }

        [MonoModPatch("<lowerLilyInShip>b__7_1")]
        public void lowerLilyInShipLambda()
        {
            lily.play("idleDown");
            Mod_SkipEnemyChoice();
        }

        public void goUfo()
        {
            Game1.player.RemovePlayerControls = true;
            Game1.player.MoveToPosition(new Vector3(1444f, 0f, 480f), 3);
            //Removed dialog and moved to end of method to keep order of operations.
            focusCameraOnTarget(new Vector2(1433f, 432f), 1f);
            Game1.Gui.HideHud = true;
            Game1.Gui.HudOpacity = 0f;
            Mod_SkipUfoDialog();
        }

        [MonoModPatch("<goLight>b__16_0")]
        public void goLightLambda()
        {
            Mod_SkipLightDialog();
        }

        public void getEnergy()
        {
            Game1.player.RemovePlayerControls = true;
            Game1.Globals.ufoState = 2;
            Mod_GiveItem();
            tweener.Timer(5f).OnComplete(delegate
            {
                returnToBlossom();
            });
        }

        private void Mod_GiveItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("aliens", Vector3.Zero);
        }

        private void Mod_SkipUfoDialog()
        {
            goLight();
        }

        private void Mod_SkipLightDialog()
        {
            lift();
        }

        private void Mod_SkipEnemyChoice()
        {
            goPlayerInShip();
        }
    }
}
