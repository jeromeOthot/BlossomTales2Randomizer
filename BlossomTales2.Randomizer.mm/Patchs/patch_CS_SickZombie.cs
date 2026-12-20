using BlossomTales2.Randomizer.mm;
using MonoMod;

namespace BlossomTales2
{
    public class patch_CS_SickZombie : CS_SickZombie
    {
        private Puppet zombie;

        public void zombieTalk()
        {
            if (Game1.Globals.sickZombieState == 0)
            {
                //Mod to give potion on first talk if we have it.
                if (Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Fire))
                {
                    foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                    {
                        if (levelObject is Sign)
                        {
                            levelObject.Alive = false;
                        }
                    }
                    //Skip dialog and return early
                    Mod_SkipGivePotionDialog();
                    return;
                }

                Game1.Globals.sickZombieState = 1;
                Game1.Dialoger.AddLine("Zombie: Oh, bro, I am so cold! I feel a chill straight to my bones!!!");
                Game1.Dialoger.AddLine("Zombie: Say, bro, could you get me something to warm up? A <O>Dragonheart <O>Potion, perhaps?");
                if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Fire))
                {
                    Game1.Dialoger.AddLine("Zombie: What's that? You don't know how to make a <O>Dragonheart <O>Potion?");
                    Game1.Dialoger.AddLine("Zombie: That's a true bummer, bro.");
                }
            }
            else
            {
                if (Game1.Globals.sickZombieState != 1)
                {
                    return;
                }
                if (Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Fire))
                {
                    foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                    {
                        if (levelObject is Sign)
                        {
                            levelObject.Alive = false;
                        }
                    }

                    Mod_SkipGivePotionDialog();
                }
                else
                {
                    Game1.Dialoger.AddLine("Zombie: I could go for one of those way rad <O>Dragonheart <O>Potions! I'm so cold!!!");
                }
            }
        }

        [MonoModPatch("<drinkPotion>b__5_0")]
        private void drinkPotionLambda()
        {
            zombie.play("curedInBed");
            Mod_SkipDrinkDialog();
        }

        [MonoModPatch("<jumpOut>b__6_1")]
        private void jumpOutLambda()
        {
            zombie.showShadow = 1;
            Mod_SkipJumpOutDialog();
        }

        public void giveHeart()
        {
            Game1.player.RemovePlayerControls = false;
            Mod_GiveItem();
            Game1.Globals.sickZombieState = 2;
        }

        private void Mod_SkipGivePotionDialog()
        {
            drinkPotion();
        }

        private void Mod_SkipDrinkDialog()
        {
            jumpOut();
        }

        private void Mod_SkipJumpOutDialog()
        {
            burn();
        }

        private void Mod_GiveItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(zombie.name, zombie.getPosition());
        }

        [MonoModPatch("<>c__DisplayClass7_0")]
        class patch_BurnLambda
        {
            [MonoModPatch("<>4__this")]
            private CS_SickZombie _this;

            [MonoModPatch("<burn>b__3")]
            public void BurnLambda()
            {
                Mod_SkipDialog();
            }

            private void Mod_SkipDialog()
            {
                _this.giveHeart();
            }
        }
    }
}


