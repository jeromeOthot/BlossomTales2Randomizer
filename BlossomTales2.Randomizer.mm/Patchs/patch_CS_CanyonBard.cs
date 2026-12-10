using System;
using System.Collections.Generic;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_CanyonBard : CS_CanyonBard
    {
        //Private fields for compilation
        private Puppet cage;
        private Puppet bard;
        private bool showSheet;
        private bool shownotes;

        public override void Init()
        {
            if (Mod_HasNotSavedBard())
            {
                cage = new Puppet("cage", new Vector3(720f, 0f, 1288f));
                cage.Zdepth -= 20f;
                bard = new Puppet("bard", new Vector3(724f, 0f, 1260f));
                puppets.AddRange(new List<Puppet> { cage, bard });
                puppetList.AddRange(new List<Puppet> { cage, bard });
                AnimTile animTile = AnimationsTypes.ReturnTile("canyonlands/cageBackbar-22x16x1");
                animTile.position = new Vector2(680f, 1184f);
                Game1.CurrentLevel.Animations.Add(animTile);
                CollisionRect collisionRect = new CollisionRect(new Vector3(672f, 0f, 1216f));
                collisionRect.Size = new Vector3(26f, 0f, 18f);
                Game1.CurrentLevel.LevelObjects.Add(collisionRect);
            }

            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is RaisingWall)
                {
                    levelObject.Size.Y = 0f;
                }
            }
        }

        public void talkBard()
        {
            //Skip dialogs
            raiseWalls();
        }

        public void talkMayor()
        {
            //Skip dialogs
            startFight();
        }

        public void bardTalk1()
        {
            bard.play("idle");
            //Skip dialog
            Mod_GiveItem();
        }

        public void lessonPre()
        {
            //Skip dialog
            startTheSong();
        }

        public void startTheSong()
        {
            Mod_GiveSong();
            showSheet = false;
            Game1.player.StopUpdating = false;
            Game1.player.RemovePlayerControls = true;
            Mod_SkipPerformance();
        }

        public void focusMusicDoor2()
        {
            const float Mod_GetItemAnimationDuration = 2f;
            Action Mod_SkipOpeningDoor = bardTalkAgain;

            tweener.Timer(Mod_GetItemAnimationDuration).OnComplete(turnPlayer);
            tweener.Timer(1.5f).OnComplete(Mod_SkipOpeningDoor);
        }

        public void bardTalkAgain()
        {
            //Skip dialogs
            goPlayer();
        }

        public extern void orig_goPlayer();
        public void goPlayer()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_goPlayer();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.canyons_headToBard);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        public extern void orig_Update(GameTime gameTime);
        public override void Update(GameTime gameTime)
        {
            if(Mod_HasNotSavedBard())
                orig_Update(gameTime);
        }

        private bool Mod_HasNotSavedBard()
        {
            if (RandomizerSettings.GamePlay.OpenWorldState)
                return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.canyons_headToBard);
            else
                return Game1.Globals.MainQuestObjective <= Globaler.MainGameObjective.canyons_headToBard;
        }

        private void Mod_GiveItem()
        {
            tweener.Timer(2f).OnComplete(lessonPre);
            RandomizerSingleton.Instance.GiveItemAtLocation(bard.name, bard.getPosition());
        }

        private void Mod_GiveSong()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation(bard.name + "_song", bard.getPosition());
        }

        private void Mod_SkipPerformance()
        {
            focusMusicDoor2();
        }
    }
}
