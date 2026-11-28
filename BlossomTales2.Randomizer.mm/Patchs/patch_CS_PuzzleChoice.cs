using System;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_PuzzleChoice : CS_PuzzleChoice
    {
        public override void Init()
        {
            foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
            {
                if (levelObject is RaisingWall)
                {
                    if (levelObject.Frame == 6)
                    {
                        Game1.player.EnteringDoor = false;
                        Game1.player.RemovePlayerControls = true;
                        Game1.player.MoveToPosition(new Vector3(545f, 0f, 1043f), 1);
                        Mod_InitRandomPuzzle();
                    }
                    else
                    {
                        toggleBlockPuzzle(5000, showPuffs: false);
                        toggleSingingStones(5000, showPuffs: false);
                    }
                    break;
                }
            }
        }

        private void Mod_InitRandomPuzzle()
        {
            toggleBlockPuzzle(5000, showPuffs: false);
            toggleSingingStones(5000, showPuffs: false);
            Game1.player.completion = SetRandomPuzzle;
        }

        private void SetRandomPuzzle()
        {
            Random random = new Random();
            if (random.Next(2) == 0)
                showSingingStones();
            else
                showPushBlocks();
        }
    }
}
