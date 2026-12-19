using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_HunterTroll : HunterTroll
    {
        //Empty constructor to make the code compile.
        public patch_HunterTroll(Vector3 position) : base(position)
        {
        }

        public void launchDialog()
        {
            Mod_SkipDialog1();
        }

        public void launchDialog2()
        {
            Mod_SkipDialog2();
        }

        private void Mod_SkipDialog1()
        {
            movePlayer();
        }

        private void Mod_SkipDialog2()
        {
            theend();
        }
    }
}
