using System.Collections.Generic;
using BlossomTales2.Extensions;
using Microsoft.Xna.Framework;
using MonoMod;

namespace BlossomTales2
{
    public class patch_CS_BridgeConstructionBettyCave : CS_BridgeConstructionBettyCave
    {
        //Private fields to make the code compile.
        private bool hasCompleted;
        private int minoTimer;
        private Puppet betty;

        [MonoModConstructor]
        public void ctor()
        {
            Mod_BaseCtor();

            if (Mod_IsObjectiveNotSaveBetty())
            {
                foreach (Enemy enemy in Game1.CurrentLevel.Enemies)
                {
                    enemy.Alive = false;
                }
                {
                    foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                    {
                        if (levelObject is NPC_2)
                        {
                            levelObject.Alive = false;
                        }
                    }
                    return;
                }
            }
            moveLily();
        }

        public void goBetty()
        {
            betty.bounce();
            Mod_SkipPreFightDialog();
        }

        public void speakBetty()
        {
            Game1.player.Direction = 1;
            betty.play("idleDown");
            betty.bounce();
            Mod_SpeakBetty();
        }

        public override void Update(GameTime gameTime)
        {
            if (Mod_IsObjectiveSaveBetty())
            {
                if (Game1.CurrentLevel.Enemies.Count > 0)
                {
                    if (minoTimer <= 0)
                    {
                        Game1.CurrentLevel.Enemies[Game1.RandomNumber.Next(Game1.CurrentLevel.Enemies.Count)].Velocity.Y = 3f;
                        minoTimer = Game1.RandomNumber.Next(100, 500);
                    }
                    else
                    {
                        minoTimer -= (int)((float)gameTime.ElapsedGameTime.Milliseconds * Game1.TimeDelta);
                    }
                }
                else if (!hasCompleted)
                {
                    hasCompleted = true;
                    thankYou();
                }
            }
            if (focusCam)
            {
                foreach (Wolf enemy in Game1.CurrentLevel.Enemies)
                {
                    enemy.Update(gameTime);
                }
            }

            Mod_BaseUpdate(gameTime);
        }

        private void Mod_BaseCtor()
        {
            CutSceneName = "";
            tweener = new Tweener();
            Running = true;
            puppets = new List<Puppet>();
            CameraPosition = Vector2.Zero;
            mapHeight = Game1.CurrentLevel.Height * 64;
            mapCenter = new Vector2(Game1.CurrentLevel.Width * 64 / 2, Game1.CurrentLevel.Height * 64 / 2);
            puppetList = new List<Puppet>();
        }

        private void Mod_BaseUpdate(GameTime gameTime)
        {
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

        private bool Mod_IsObjectiveNotSaveBetty()
        {
            return !(Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_headToConstruction) && !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_saveBetty));
        }

        private bool Mod_IsObjectiveSaveBetty()
        {
            return Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_headToConstruction) && !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_saveBetty);
        }

        private void Mod_SkipPreFightDialog()
        {
            howl();
        }

        private void Mod_SpeakBetty()
        {
            leaveBetty();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.dark_saveBetty);
        }
    }
}
