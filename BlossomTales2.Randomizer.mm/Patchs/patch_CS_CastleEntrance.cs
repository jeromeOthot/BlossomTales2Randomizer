using BlossomTales2.Extensions;

namespace BlossomTales2
{
    public class patch_CS_CastleEntrance : CS_CastleEntrance
    {
        internal void walkUp()
        {
            Mod_SkipDialog();
        }

        public extern void orig_goPlayer();
        public void goPlayer()
        {
            orig_goPlayer();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.lab_findCastleEntrance);
        }

        private void Mod_SkipDialog()
        {
            goPlayer();
        }
    }
}
