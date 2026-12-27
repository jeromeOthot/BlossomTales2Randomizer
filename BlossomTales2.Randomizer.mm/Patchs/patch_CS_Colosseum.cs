using System;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_Colosseum : CS_Colosseum
    {
        //Private fields to make the code compile.
        private int currentRount;

        public void round1Talk()
        {
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is DoorGate)
                {
                    levelObject.Velocity.Y = 1f;
                }
            }
            currentRount = 1;
            ModSkipRoundDialog(moveCamThenSpawn);
        }

        public void round2Talk()
        {
            currentRount = 2;
            ModSkipRoundDialog(round2Talk2);
        }

        public void round2Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price1", "Announcer: But can she handle a swarm of wild mosquitos?!", "Announcer: Psst! Do you want to continue?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Psst! Do you want to continue?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round3Talk()
        {
            currentRount = 3;
            ModSkipRoundDialog(round3Talk2);
        }

        public void round3Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price2", "Announcer: What's this? A pack of wild wolves entered the restaurant and placed their order... fresh human!", "Announcer: Hey! Are you ready for the next round?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Hey! Are you ready for the next round?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round4Talk()
        {
            currentRount = 4;
            ModSkipRoundDialog(round4Talk2);
        }

        public void round4Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price3", "Announcer: Oh my! It's a gang of ruthless, toothless pirates ready to teach the landlubber a lesson!", "Announcer: Psst! Want to keep going?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Psst! Want to keep going?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round5Talk()
        {
            currentRount = 5;
            ModSkipRoundDialog(round5Talk2);
        }

        public void round5Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price4", "Announcer: Up next is a smack of dreaded electric jellyfish! Yes, smack is the correct term. Look it up!", "Announcer: Hey! Still got some fight in ya?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Hey! Still got some fight in ya?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round6Talk()
        {
            currentRount = 6;
            ModSkipRoundDialog(round6Talk2);
        }

        public void round6Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price5", "Announcer: Folks, we've got undead skeletons in the house, and they've got a bone to pick with our fighter!", "Announcer: Psst! Do you want to keep going?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Psst! Do you want to keep going?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round7Talk()
        {
            currentRount = 7;
            ModSkipRoundDialog(round7Talk2);
        }

        public void round7Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price6", "Announcer: Up next; a cacti horde! Will they be on point fighting on their home turf?", "Announcer: Hey! Do you want to continue?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Hey! Do you want to continue?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round8Talk()
        {
            currentRount = 8;
            ModSkipRoundDialog(round8Talk2);
        }

        public void round8Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price7", "Announcer: Will our fighter finally croak to giant frogs with some serious indigestion?!", "Announcer: Psst! Ready to keep going?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Psst! Ready to keep going?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round9Talk()
        {
            currentRount = 9;
            ModSkipRoundDialog(round9Talk2);
        }

        public void round9Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price8", "Announcer: Wow! We've got scythe-wielding specters looking to do what they do best; harvest souls!", "Announcer: Hey! Do you want to continue?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Hey! Do you want to continue?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void round10Talk()
        {
            currentRount = 10;
            ModSkipRoundDialog(round10Talk2);
        }

        public void round10Talk2()
        {
            if (RandomizerSettings.GamePlay.RandomizeColiseumCoins)
            {
                Mod_NextRound("price9", "Announcer: Final battle time! Can undead axe knights cut her winning streak short?", "Announcer: Psst! Are you sure you want to do this?");
            }
            else
            {
                Game1.player.ChangeGoldAmountReflection(5);
                //Removed dialogs
                Game1.Dialoger.AddLine("Announcer: Psst! Are you sure you want to do this?", "colosseumNextRound", new string[2] { "Yes", "No" });
            }
        }

        public void postRound()
        {
            Game1.Gui.HideHud = true;
            Game1.SwitchBGMusic("stop");
            Mod_SkipFirstItemDialog();
        }

        public void giveHeart()
        {
            Mod_GiveFirstItem();
            tweener.Timer(3f).OnComplete(Mod_SkipSecondItemDialog);
        }

        public void giveCrystal()
        {
            Mod_GiveSecondItem();
            tweener.Timer(3f).OnComplete(keepTalking);
        }

        public void keepTalking()
        {
            Game1.Globals.Colosseum_State = 10;
            Mod_SkipPostDialog();
        }

        private void ModSkipRoundDialog(Action nextRound)
        {
            nextRound();
        }

        private void Mod_SkipFirstItemDialog()
        {
            giveHeart();
        }

        private void Mod_GiveFirstItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("prize_heart", Vector3.Zero);
        }

        private void Mod_SkipSecondItemDialog()
        {
            giveCrystal();
        }

        private void Mod_GiveSecondItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("prize_crystal", Vector3.Zero);
        }

        private void Mod_SkipPostDialog()
        {
            throwGifts();
        }

        private void Mod_NextRound(string itemLocation, string line1, string line2)
        {
            if (!Game1Extensions.HasLevelPermaObject(itemLocation))
            {
                RandomizerSingleton.Instance.GiveItemAtLocation(itemLocation, Vector3.Zero);
                Game1Extensions.AddLevelPermaObject(itemLocation, Vector3.Zero);
            }

            Game1.Dialoger.AddLine(line2, "colosseumNextRound", new [] { "Yes", "No" });
        }
    }
}
