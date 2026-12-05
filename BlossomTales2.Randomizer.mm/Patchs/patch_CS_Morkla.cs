using BlossomTales2.Extensions;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    internal class patch_CS_Morkla : CS_Morkla
    {
        public override void Init()
        {
            foreach (Light light in Game1.CurrentLevel.Lights)
            {
                if (light.position.X == 1164f)
                {
                    this.light = light;
                }
            }

            Mod_HandleMorklaWaterState();
        }

        public extern void orig_morklaDone();
        public void morklaDone()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_morklaDone();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_morklaComplete);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        public extern void orig_fishCaught();
        public void fishCaught()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_fishCaught();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_fishCrabsMorkla);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        public void allFishCaught()
        {
            //Skip dialog
            backToLily();
        }

        public extern void orig_placeMorklaInWater();
        public void placeMorklaInWater()
        {
            Game1.CurrentLevel.Grid_Collision[29, 19] = 0;
            Game1.CurrentLevel.Grid_Collision[29, 20] = 0;
            orig_placeMorklaInWater();
        }

        public extern void orig_placeMorklaOutOfWater();
        public void placeMorklaOutOfWater()
        {
            Game1.CurrentLevel.Grid_Collision[29, 19] = 1;
            Game1.CurrentLevel.Grid_Collision[29, 20] = 1;
            orig_placeMorklaOutOfWater();
        }

        public void goTurtle()
        {
            //Skip cutscene stuff
            if (Mod_ShouldPlayMorklaIntro())
                Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_talkToMorkla);
        }

        public extern void orig_piratesPoisoned();
        public void piratesPoisoned()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_piratesPoisoned();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_talkToMorkla);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        public void sink()
        {
            Game1.CurrentLevel.Grid_Collision[29, 19] = 0;
            Game1.CurrentLevel.Grid_Collision[29, 20] = 0;
            //Skip dialogs
            Game1.player.RemovePlayerControls = true;
            lowerMorky();
        }

        public extern void orig_lowerMorky();
        public void lowerMorky()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_lowerMorky();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_crabsCaughtMorkla);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        public override void Update(GameTime gameTime)
        {
            Mod_BaseUpdate(gameTime);
            door.myY = body.myY;
            doorTop.myY = body.myY;
            slimeOverlay.myX = Game1.player.Position.X;
            slimeOverlay.myZ = Game1.player.Position.Z;
            slimeOverlay.myY = Game1.player.Position.Y;
            if (Mod_IsNotFishingCrabs() || Game1.player.CurrentAnimation == Player.Animations.Fishing || Game1.player.CurrentAnimation == Player.Animations.GetItem)
            {
                return;
            }

            int num = 0;
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is FishingSpot)
                {
                    num++;
                }
            }

            if (num < 1)
            {
                fishCaught();
            }
        }

        private void Mod_HandleMorklaWaterState()
        {
            if (Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_crabsCaughtMorkla))
                placeMorklaInWater();
            else
                placeMorklaOutOfWater();
        }

        private bool Mod_ShouldPlayMorklaIntro()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_talkToMorkla);
        }

        private bool Mod_IsNotFishingCrabs()
        {
            return Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_fishCrabsMorkla);
        }

        private void Mod_BaseUpdate(GameTime gameTime)
        {
            //Copy-pasting base because it somehow crash at launch
            tweener.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
            if (focusCam)
            {
                overrideCamera(CameraPosition, 1f);
            }

            for (int i = 0; i < puppets.Count; i++)
            {
                puppets[i].Update(gameTime);
                if (!puppets[i].Alive)
                {
                    puppets.RemoveAt(i);
                    i--;
                }
            }
        }
    }
}
