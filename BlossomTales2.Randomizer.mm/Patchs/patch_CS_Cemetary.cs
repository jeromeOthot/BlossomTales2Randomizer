using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Reflection;
using MonoMod;

namespace BlossomTales2
{
    internal class patch_CS_Cemetery : CS_Cemetery
    {
        //Private fields to make the code compile.
        private Puppet lanternGuy;
        private Puppet doorPuppet;
        private Puppet ghostDrink;

        public override void Init()
        {
            Game1.fadeController.flashScreen(Color.Black, null, 0f, 0f, 0f, reverse: false, 0);
            if (Game1.Globals.ghostRejuvPotionState == 2)
            {
                foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject is NPC_2)
                    {
                        levelObject.IDNumber = 4;
                        (levelObject as NPC_2).isGhost = 0;
                    }
                }
            }

            Mod_HandleLanternGuy();
            Mod_HandleDoorAndTorches();
        }

        //Rework of the original Init to handle the door and torches,
        //because the original code was very coupled with the progression.
        private void Mod_HandleDoorAndTorches()
        {
            if (!Game1Extensions.HasLevelPermaObject("tombDoor"))
            {
                doorPuppet = new Puppet("tombDoor", new Vector3(1280f, 0f, 472f));
                doorPuppet.Zdepth = 36.4f;
                puppets.Add(doorPuppet);
                Game1.CurrentLevel.LevelObjects.Add(new CollisionRect(new Vector3(1248f, 0f, 448f)));
                foreach (Light light in Game1.CurrentLevel.Lights)
                {
                    if (light.position.X == 1164f)
                    {
                        light.position.X -= 5000f;
                        light.minOpacity = 0;
                        light.maxOpacity = 0;
                        light.opacity = 0f;
                    }
                }
            }
            else
            {
                foreach (LevelObject levelObject2 in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject2 is Brazier)
                    {
                        levelObject2.Frame = 1;
                        ((Brazier)levelObject2).flameScale = 4f;
                    }
                }
            }
        }

        //Rework of the original Init to handle the lantern guy,
        //because the original code was very coupled with the progression.
        private void Mod_HandleLanternGuy()
        {
            if (!Game1Extensions.HasLevelPermaObject("lanternGuy"))
            {
                lanternGuy = new Puppet("lanternGuy", new Vector3(1036f, 0f, 660f));
                lanternGuy.isNPC = true;
                lanternGuy.DialogNum = 70;
                lanternGuy.play("sitEyesClosed");
                puppets.Add(lanternGuy);
            }
            else
            {
                EraseNPCStuff();
            }
        }

        public void wakeUpLanternGuy()
        {
            //Skip dialog
            Game1.player.RemovePlayerControls = true;
            giveLantern();
        }

        public void giveLantern()
        {
            lanternGuy.play("stand");
            Mod_GiveLanternItem();
            for (int i = 0; i < Game1.CurrentLevel.Lights.Count; i++)
            {
                if (Game1.CurrentLevel.Lights[i].position.X == 740f)
                {
                    Game1.CurrentLevel.Lights.RemoveAt(i);
                }
            }

            EraseNPCStuff();
            Mod_SkipLanternDialog();
        }

        public void rejuvPotionFound()
        {
            Mod_SkipPotionDialog();
        }

        public extern void orig_runOff();
        public void runOff()
        {
            orig_runOff();
            Game1.player.RemovePlayerControls = false;
        }

        private void Mod_GiveLanternItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(lanternGuy.name, lanternGuy.getPosition());
            Game1Extensions.AddLevelPermaObject(lanternGuy.name, lanternGuy.getPosition());
        }

        private void Mod_SkipLanternDialog()
        {
            tweener.Timer(2f).OnComplete(runOff);
        }

        public extern void orig_openDoor();
        private void openDoor()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_openDoor();

            Game1.Globals.MainQuestObjective = mainGameObjective;
            Game1Extensions.AddLevelPermaObject(doorPuppet.name, doorPuppet.getPosition());
        }

        //This method exists only to make the code compile.
        private extern void orig_EraseNPCStuff();
        private void EraseNPCStuff()
        {
            orig_EraseNPCStuff();
        }

        public void giveEnergyPiece()
        {
            Game1.player.RemovePlayerControls = false;
            Game1.Globals.ghostRejuvPotionState = 2;
            Mod_GiveGhostItem();
        }

        private void Mod_GiveGhostItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(ghostDrink.name, Vector3.Zero);
        }

        private void Mod_SkipPotionDialog()
        {
            drinkPotion();
        }

        [MonoModPatch("<>c__DisplayClass14_0")]
        class patch_DrinkPotionLambda
        {
            [MonoModPatch("<>4__this")]
            private CS_Cemetery _this;

            [MonoModPatch("<drinkPotion>b__3")]
            public void DrinkPotionLambda()
            {
                Mod_SkipDialog();
            }

            private void Mod_SkipDialog()
            {
                _this.giveEnergyPiece();
            }
        }
    }
}
