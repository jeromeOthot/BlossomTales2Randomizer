using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_HorseMud : CS_HorseMud
    {
        //Private fields to make the code compile
        private Enemy horse;
        private Puppet horseP;
        private Puppet bard;
        private bool showSheet;
        private bool shownotes;
        private bool hasSong;

        public override void Init()
        {
            if (Mod_HasItem())
            {
                hasSong = true;
            }
            if (Game1.EDITING_MODE)
            {
                horse = new Horse(new Vector3(1768f, 0f, 1312f));
                Game1.CurrentLevel.Enemies.Add(horse);
                horseP = new Puppet("horseMud", new Vector3(1768f, 0f, 1312f));
                bard = new Puppet("bard", new Vector3(724f, 0f, 1260f));
                return;
            }
            if (Mod_HasItem())
            {
                foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject is NPC_2 && levelObject.IDNumber == 48)
                    {
                        levelObject.Alive = false;
                    }
                }
                return;
            }
            horse = new Horse(new Vector3(1768f, 0f, 1312f));
            Game1.CurrentLevel.Enemies.Add(horse);
            horseP = new Puppet("horseMud", new Vector3(1768f, 0f, 1312f));
            bard = new Puppet("bard", new Vector3(724f, 0f, 1260f));
        }

        public void addRealHorse()
        {
            //TODO: Don't spawn the horse if we don't have the song.
            Game1.Globals.HorseInMud_State = 2;
            horseP.play("hide");
            Game1.CurrentLevel.LevelObjects.Add(new PlayerHorse(horseP.getPosition(), gettingoff: true));
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is NPC_2 && levelObject.IDNumber == 48)
                {
                    levelObject.Alive = false;
                    bard = new Puppet("bard", levelObject.Position);
                    bard.showShadow = 1;
                    bard.isNPC = true;
                    bard.DialogNum = 148;
                    bard.collide = true;
                    bard.Size = new Vector2(12f, 8f);
                    puppets.Add(bard);
                    bard.play("idle");
                }
                else if (levelObject is PlayerHorse)
                {
                    ((PlayerHorse)levelObject).forceRun = 1;
                }
            }

            Mod_SkipHorseIsSavedDialog();
        }

        public void startLesson()
        {
            //Skip song lesson.
            learntLesson();
        }

        public void learntLesson()
        {
            Mod_GiveSong();
            showSheet = false;
            Game1.player.StopUpdating = false;
            Game1.player.RemovePlayerControls = true;
            Mod_SkipPerformance();
        }

        public void finishBardDialog()
        {
            Game1.player.ClearPlayer();
            Game1.player.Direction = 3;
            Game1.player.SongTimer = 0;
            Mod_SkipFinishDialog();
        }

        private bool Mod_HasItem()
        {
            return Game1Extensions.HasLevelPermaObject("bard_song");
        }

        private void Mod_GiveSong()
        {
            string location = bard.name + "_song";
            RandomizerSingleton.Instance.GiveItemAtLocation(location, Vector3.Zero);
            Game1Extensions.AddLevelPermaObject(location, Vector3.Zero);
        }

        private void Mod_SkipHorseIsSavedDialog()
        {
            tweener.Timer(1f).OnComplete(preLesson);
        }

        private void Mod_SkipPerformance()
        {
            tweener.Timer(2f).OnComplete(finishBardDialog);
        }

        private void Mod_SkipFinishDialog()
        {
            goPlayer();
        }
    }
}
