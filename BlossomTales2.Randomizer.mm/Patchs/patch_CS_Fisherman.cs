using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    internal class patch_CS_Fisherman : CS_Fisherman
    {
        public override void Init()
        {
            if (Mod_ShouldDisplayFisherman())
            {
                putFishermanOnBridge();
                SpawnDialogRect spawnDialogRect = new SpawnDialogRect(new Vector3(484f, 0f, 1016f));
                spawnDialogRect.Size = new Vector3(44f, 0f, 24f);
                Game1.CurrentLevel.LevelObjects.Add(spawnDialogRect);
                return;
            }

            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is SpawnDialogRect)
                {
                    levelObject.Alive = false;
                }
            }
        }

        public void callForHelp()
        {
            //Skip dialog and do nothing.
        }

        public void pulledBack()
        {
            Mod_SkipPullBackDialog();
        }

        public void iGotEr()
        {
            tweener.Timer(2f).OnBegin(delegate
            {
                fisherman.jump();
            }).Repeat(3);
            Game1.Camera.Shake(16f, 0.96f);
            Mod_SkipGotFishDialog();
        }

        public void calmDown()
        {
            tweener.CancelAndComplete();
            fisherman.play("idle");
            Mod_SkipPreItemDialog();
        }

        public void getFishingRod()
        {
            Mod_GetFishermanItem();
            tweener.Timer(3f).OnComplete(calmDown2);
        }

        public void calmDown2()
        {
            Mod_SkipPostItemDialog();
        }

        private bool Mod_ShouldDisplayFisherman()
        {
            return !Game1Extensions.HasLevelPermaObject("fisherman");
        }

        private void Mod_GetFishermanItem()
        {
            //Fisherman can move, so don't register its position.
            RandomizerSingleton.Instance.GiveItemAtLocation(fisherman.name, Vector3.Zero);
            Game1Extensions.AddLevelPermaObject(fisherman.name, Vector3.Zero);
        }

        private void Mod_SkipPullBackDialog()
        {
            PulledOut();
        }

        private void Mod_SkipGotFishDialog()
        {
            calmDown();
        }

        private void Mod_SkipPreItemDialog()
        {
            getFishingRod();
        }

        private void Mod_SkipPostItemDialog()
        {
            returnToLily();
        }
    }
}
