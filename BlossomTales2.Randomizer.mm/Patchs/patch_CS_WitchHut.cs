using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BlossomTales2
{
    internal class patch_CS_WitchHut : CS_WitchHut
    {
        public void Init()
        {
            if (Game1.Globals.Witch_State >= 2)
            {
                return;
            }
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is NPC_2)
                {
                    ((NPC_2)levelObject).TotalWayPoints = 1;
                    ((NPC_2)levelObject).Position = new Vector3(512f, 0f, 292f);
                }
            }

            //Added if to trigger the cutscene only once.
            if (Game1.Globals.Witch_State == 1)
            {
                foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject is NPC_2)
                    {
                        ((NPC_2)levelObject).TotalWayPoints = 3;
                    }
                }
                return;
            }

            Game1.Gui.HideHud = true;
            Game1.player.Se = SpriteEffects.None;
            Game1.player.RemovePlayerControls = true;
            Game1.player.EnteringDoorAmount = 0;
            Game1.player.EnteringDoor = false;
            Game1.player.MoveToPosition(Game1.player.Position + new Vector3(0f, 0f, -64f), 1);
            tweener.Timer(0.5f).OnComplete(delegate
            {
                Game1.Dialoger.AddLine("Witch: Well, it's about time! You are exceptionally late, my dear.", Mod_SkipInitDialog);
            });
        }

        public void walkUp()
        {
            GameLogger.LogInfo("walkUp");
            Game1.player.MoveToPosition(Game1.player.Position + new Vector3(0f, 0f, -100f), 1);
            tweener.Timer(1f).OnComplete(delegate
            {
                //Remove dialog and skip tutorial.
                Mod_GiveRecipe1();
            });
        }

        public extern void orig_cutsceneOver();
        public void cutsceneOver()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_cutsceneOver();
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        public void DidYouBring()
        {
            if (Mod_CheckHasJar())
            {
                Game1.Dialoger.AddLine("Witch: Great! I'm glad someone read the course syllabus. Let's proceed.", Mod_HasJarDialog);
            }
            else
            {
                //Removed some dialog and end cutscene.
                Game1.Dialoger.AddLine("Witch: It was written in bold letters on the front page of the course syllabus!", Mod_NoJarDialog);
            }
        }

        public void moveToSpots()
        {
            if (Game1.player.Position.X < (float)(Game1.CurrentLevel.Width * 32))
            {
                Game1.player.MoveToPosition(new Vector3(Game1.CurrentLevel.Width * 32 - 116, 0f, Game1.CurrentLevel.Height * 32), 2);
                foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject is NPC_2)
                    {
                        ((NPC_2)levelObject).waitTimer = 0;
                        ((NPC_2)levelObject).disablePlayerInteraction = 3000;
                        ((NPC_2)levelObject).wayPointPosition[0] = new Vector2(508f, 300f);
                        ((NPC_2)levelObject).wayPointPosition[1] = new Vector2(508f, 300f);
                        ((NPC_2)levelObject).wayPointPosition[2] = new Vector2(508f, 300f);
                    }
                }
            }
            else
            {
                Game1.player.MoveToPosition(new Vector3(Game1.CurrentLevel.Width * 32 + 116, 0f, Game1.CurrentLevel.Height * 32), 4);
                foreach (LevelObject levelObject2 in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject2 is NPC_2)
                    {
                        ((NPC_2)levelObject2).waitTimer = 0;
                        ((NPC_2)levelObject2).disablePlayerInteraction = 3000;
                        ((NPC_2)levelObject2).wayPointPosition[0] = new Vector2(508f, 300f);
                        ((NPC_2)levelObject2).wayPointPosition[1] = new Vector2(508f, 300f);
                        ((NPC_2)levelObject2).wayPointPosition[2] = new Vector2(508f, 300f);
                    }
                }
            }

            //Added case for first potion.
            if (Game1.Globals.Witch_State < 1)
            {
                tweener.Timer(1f).OnComplete(Mod_GiveRecipe1);
            }
            else if (Game1.Globals.Witch_State == 5)
            {
                tweener.Timer(1f).OnComplete(Mod_GiveRecipe2);
            }
            else
            {
                tweener.Timer(1f).OnComplete(Mod_GiveRecipe3);
            }
        }

        private void Mod_GiveRecipe1()
        {
            GameLogger.LogInfo("Mod_GiveRecipe1");
            if (RandomizerSettings.GamePlay.RandomizeRecipe.HasValue &&
                RandomizerSettings.GamePlay.RandomizeRecipe.Value)
            {
                GameLogger.LogInfo("Setting true");
                RandomizerSingleton singleton = RandomizerSingleton.Instance;
                var item = singleton.GetItemAtLocation("witchHut.tmx", $"Recipe_1", Vector3.Zero);
                singleton.GiveItem(item);
            }
            else
            {
                GameLogger.LogInfo("Setting FALSE");
                Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.NewRecipe, 1);
                if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Health))
                {
                    GameLogger.LogInfo("NEW RECIPE !!");
                    Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.NewRecipe, 1);
                    Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_Health);
                }
            }
            Game1.Globals.Witch_State = 2;
            Game1.Gui.HideHud = false;
            Game1.Dialoger.AddLine("Witch: Great! See you next time.", cutsceneOver);
        }

        private void Mod_GiveRecipe2()
        {
            if (RandomizerSettings.GamePlay.RandomizeRecipe.HasValue &&
                RandomizerSettings.GamePlay.RandomizeRecipe.Value)
            {
                RandomizerSingleton singleton = RandomizerSingleton.Instance;
                var item = singleton.GetItemAtLocation("witchHut.tmx", $"Recipe_2", Vector3.Zero);
                singleton.GiveItem(item);
            }
            else
            {
                Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.NewRecipe, 1);
                if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_DoubleDamage))
                {
                    Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_DoubleDamage);
                }
            }
            continueLesson2();
        }

        public void Mod_GiveRecipe3()
        {
            if (RandomizerSettings.GamePlay.RandomizeRecipe.HasValue &&
                RandomizerSettings.GamePlay.RandomizeRecipe.Value)
            {
                RandomizerSingleton singleton = RandomizerSingleton.Instance;
                var item = singleton.GetItemAtLocation("witchHut.tmx", $"Recipe_3", Vector3.Zero);
                singleton.GiveItem(item);
            }
            else
            {
                Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.NewRecipe, 1);
                if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_SlowTime))
                {
                    Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_SlowTime);
                }
            }
            continueLesson4();
        }

        private bool Mod_CheckHasJar()
        {
            return Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Empty)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Health)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_ReduceCost)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_DoubleDamage)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_SlowTime)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_BubbleShield)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_ArmorOrbs)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Resurrection)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Ghost)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Fire)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Speedster)
                   || Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Sludge);
        }

        private void Mod_SkipInitDialog()
        {
            Game1.Globals.BorrowedJar = false;
            DidYouBring();
        }

        private void Mod_HasJarDialog()
        {
            walkUp();
        }

        private void Mod_NoJarDialog()
        {
            Game1.player.RemovePlayerControls = false;
            Game1.Gui.HideHud = false;
            Game1.Globals.Witch_State = 1;
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is NPC_2)
                {
                    ((NPC_2)levelObject).TotalWayPoints = 3;
                }
            }
        }
    }
}
