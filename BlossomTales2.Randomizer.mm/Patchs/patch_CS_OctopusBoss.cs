using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    internal class patch_CS_OctopusBoss : CS_OctopusBoss
    {
        public override void Init()
        {
            if (!Game1.Globals.Def_BossOctopus)
            {
                Game1.SwitchBGMusic("stop", 0.01f);
                Game1.Gui.HideHud = true;
                Game1.player.RemovePlayerControls = true;
                Game1.player.EnteringDoor = false;
                Game1.player.EnteringDoorAmount = 0;
                focusCameraOnTarget(new Vector2(Game1.CurrentLevel.Width * 32, 640f), 2.5f, shutDoor);
                Game1.player.MoveToPosition(new Vector3(Game1.CurrentLevel.Width * 32, 0f, 768f), 1);
            }
            else
            {
                Chest chest = new Chest(new Vector3(Game1.CurrentLevel.Width * 32, 0f, Game1.CurrentLevel.Height * 32));
                chest.IDNumber = 21;
                if (Mod_HasOpenedBossChest())
                {
                    chest.Frame = 7;
                }
                Game1.CurrentLevel.LevelObjects.Add(chest);
            }
        }

        public void shutDoor()
        {
            //Skip dialog
            throwRock();
        }

        public void raiseOctopus()
        {
            DoorGate doorGate = new DoorGate(new Vector3(864f, 0f, 968f));
            doorGate.Velocity.X = 2f;
            doorGate.Velocity.Y = 1f;
            doorGate.Row = 2;
            Game1.CurrentLevel.LevelObjects.Add(doorGate);
            Game1.Camera.Shake(12f, 0.96f);
            Game1.playSoundCue("blank180");
            Game1.CurrentLevel.Enemies.Add(new BossOctopus(new Vector3(Game1.CurrentLevel.Width * 32, 0f, 512f)));
            Game1.makeParticleExplosion(new Vector3(Game1.CurrentLevel.Width * 32, 0f, 512f), new Color(175, 224, 255), 100, 10);
            Game1.makeParticleExplosion(new Vector3(Game1.CurrentLevel.Width * 32, 0f, 512f), Color.White, 100, 10);
            Game1.playSoundCue("blank057");
            tweener.Timer(1f).OnComplete(delegate
            {
                Mod_RaiseOctopusDialog();
                // tweener.Timer(1f).Repeat(1).OnBegin(delegate
                // {
                //     Game1.playSoundCue("blank147");
                // });
            });
        }

        public void finalOctoDialog()
        {
            Mod_FinalOctoDialog();
            tweener.Timer(1f).Repeat(2).OnBegin(delegate
            {
                Game1.playSoundCue("blank147");
            });
        }

        internal void achoo()
        {
            Game1.player.RemovePlayerControls = true;
            Mod_PostBossAchoo();
        }

        internal void switchMaps()
        {
            Game1.FadeOut = true;
            Game1.TransitionType = Game1.Transitions.FadeBlack;
            Game1.FadeAlpha = 1;
            Game1.FadeNewLevelName = "jungles-24x20.tmx";
            Mod_SwitchMaps();
        }

        private void Mod_RaiseOctopusDialog()
        {
            finalOctoDialog();
        }

        private void Mod_FinalOctoDialog()
        {
             goPlayer();
        }

        private void Mod_PostBossAchoo()
        {
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_morklaGetEyes);
            tweener.Timer(1f).OnComplete(switchMaps);
        }

        private bool Mod_HasOpenedBossChest()
        {
            return Game1Extensions.HasLevelPermaObject("Chest");
        }

        private void Mod_SwitchMaps()
        {
            //Skipping the cutscene and exit the dungeon like a regular map.
            Game1.FadeAlpha = 255;
            Game1.FadeNewDoorNumber = 4;
            Game1.FadeNewDoorType = 0;
            Game1.player.RemovePlayerControls = false;
            Game1.fadeController.Clear();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_morklaComplete);
        }
    }
}
