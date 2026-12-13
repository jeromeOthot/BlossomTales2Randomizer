using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using MonoMod;

namespace BlossomTales2
{
    internal class patch_CS_CanyonTown : CS_CanyonTown
    {
        //Private fields to make the code compile.
        private Puppet beggar;

        public extern void orig_Init();
        public override void Init()
        {
            if (Game1.Globals.beggarState < 5)
            {
                beggar = new Puppet("beggar", new Vector3(980f, 0f, 1616f));
                beggar.play("sit");
                beggar.collide = true;
                beggar.isNPC = true;
                beggar.DialogNum = 163;
                puppets.Add(beggar);
                puppetList.Add(beggar);
            }
            //Removed the mayor cutscene initialization
        }

        public void beggarComplete()
        {
            Game1.player.RemovePlayerControls = true;
            Mod_SkipBeggarDialog();
        }

        [MonoModPatch("<transformBeggar>b__5_1")]
        public void transformBeggarLambda()
        {
            Mod_SkipFairyDialog();
        }

        public void giveHeart()
        {
            Mod_GiveItem();
            const float mod_Timer = 2f;
            tweener.Timer(mod_Timer).OnBegin(Mod_SkipFairyPostItemDialog);
        }

        private void Mod_GiveItem()
        {
            Vector3 positionOffset = beggar.getPosition();
            positionOffset.Y = 0f;
            RandomizerSingleton.Instance.GiveItemAtLocation(beggar.name, positionOffset);
        }

        private void Mod_SkipBeggarDialog()
        {
            transformBeggar();
        }

        private void Mod_SkipFairyDialog()
        {
            giveHeart();
        }

        private void Mod_SkipFairyPostItemDialog()
        {
            flyAway();
        }
    }
}
