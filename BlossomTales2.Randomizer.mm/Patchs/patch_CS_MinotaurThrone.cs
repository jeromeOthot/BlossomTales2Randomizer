using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_MinotaurThrone : CS_MinotaurThrone
    {
        private Puppet chrysm;

        public void hoho()
        {
            Game1.Camera.Shake(20f, 0.98f);
            Game1.playSoundCue("blank202");
            Mod_SkipHohoDialog();
        }

        public void goKing()
        {
            Mod_SkipGoKingDialog();
        }

        public void transformChrys()
        {
            Game1.Camera.Shake(8f, 0.95f);
            Game1.playSoundCue("blank187");
            Game1.fadeController.flashScreen_Lights(Color.Purple, null, 0f, 0.8f, 0.4f, reverse: true);
            Game1.makeParticleExplosion(chrysm.getPosition(), Color.Purple, 50, 14, 0.25f);
            Game1.makeLightOrb(chrysm.getPosition(), 10, 0.5f, 0f, 2f);
            Game1.makeRadialLight(chrysm.getPosition(), Color.Purple, 40, 1f);
            chrysm.play("deadTransform");
            Mod_SkipTransformChrysDialog();
        }

        public void focusOnKing()
        {
            focusCameraOnTarget(new Vector2(Game1.CurrentLevel.Width * 32, 680f), 1f, Mod_SkipKingDialog);
            Game1.player.Direction = 1;
        }

        public void powerExplosion()
        {
            Mod_SkipPostFightDialog();
        }

        private void Mod_SkipHohoDialog()
        {
            swordsBack();
        }

        private void Mod_SkipGoKingDialog()
        {
            test();
        }

        private void Mod_SkipTransformChrysDialog()
        {
            focusOnKing();
        }

        private void Mod_SkipKingDialog()
        {
            goblinKingJumpDown();
        }

        private void Mod_SkipPostFightDialog()
        {
            startCast();
        }
    }
}
