using BlossomTales2.Extensions;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_GenieBoss : CS_GenieBoss
    {
        //Private field to make the code compile
        private Vector3 startpos;

        public override void Init()
        {
            if (Game1.Globals.Portal_Temple < 3)
            {
                Game1.Globals.Portal_Temple = 3;
            }
            if (Mod_HasNotDefeatedGenie() && !Game1.Globals.playedGenieIntro && !Game1.Globals.Def_BossDjinn)
            {
                focusCameraOnTarget(new Vector2(Game1.CurrentLevel.Width * 32, 576f), 2f, littleTalk);
            }
            Chest chest = new Chest(startpos);
            if (!Game1.Globals.Def_BossDjinn)
            {
                chest.IDNumber = 101;
            }
            else if (!Mod_HasOpenedBossChest())
            {
                chest.IDNumber = 22;
            }
            else
            {
                chest.Frame = 7;
            }
            Game1.CurrentLevel.LevelObjects.Add(chest);
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is CameraOverrider)
                {
                    levelObject.Position.X += 2000f;
                }
                if (levelObject is RaisingWall)
                {
                    levelObject.Size.Y = 0f;
                    levelObject.Frame = 0;
                }
            }
        }

        public void genieTalk()
        {
            Mod_SkipGenieTalk();
        }

        public void postFight()
        {
            Game1.Gui.HideHud = true;
            Game1.player.Direction = 3;
            Mod_SkipPostFightDialogs();
        }

        public void changeLevel()
        {
            Game1.player.CamOffset = Vector2.Zero;
            Game1.player.HasMoved = false;
            Game1.FadeOut = true;
            Game1.TransitionType = Game1.Transitions.FadeBlack;
            Mod_SkipChrysBaseballScene();
        }

        private bool Mod_HasNotDefeatedGenie()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.canyons_fightGolem);
        }

        private bool Mod_HasOpenedBossChest()
        {
            return Game1Extensions.HasLevelPermaObject("Chest");
        }

        private void Mod_SkipGenieTalk()
        {
            startTheFight();
        }

        private void Mod_SkipPostFightDialogs()
        {
            tweener.Timer(1f).OnComplete(changeLevel);
        }

        private void Mod_SkipChrysBaseballScene()
        {
            //Copy-pasted from CS_ChrysBaseball
            Game1.FadeAlpha = 255;
            Game1.FadeNewLevelName = "overworld-16x20.tmx";
            Game1.FadeNewDoorNumber = 1;
            Game1.FadeNewDoorType = 0;
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.canyons_fightGolem);
            Game1.player.RemovePlayerControls = false;
            Game1.fadeController.Clear();
        }
    }
}
