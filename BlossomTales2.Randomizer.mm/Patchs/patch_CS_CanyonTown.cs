using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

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
            //Remove the mayor cutscene initialization
        }

        public void giveHeart()
        {
            Mod_GiveItem();
            tweener.Timer(3f).OnBegin(delegate
            {
                Game1.Dialoger.AddLine("Beggar Fairy: Farewell.", flyAway);
            });
        }

        private void Mod_GiveItem()
        {
            Vector3 positionOffset = beggar.getPosition();
            positionOffset.Y = 0f;
            RandomizerSingleton.Instance.GiveItemAtLocation(beggar.name, positionOffset);
        }
    }
}
