// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_PuzzleChoice: CS_PuzzleChoice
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
                        Game1.player.completion = SetRandomPuzzle;
                        toggleBlockPuzzle(5000, showPuffs: false);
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

        private void SetRandomPuzzle()
        {
            bool randomPuzzle = (new Random().Next(2)) == 0;

            GameLogger.LogInfo("SetRandomPuzzle: " + randomPuzzle);

            if (randomPuzzle)
            {
                toggleSingingStones();
                toggleBlockPuzzle(-5000);
                showSingingStones();
            }
            else
            {
                toggleSingingStones(-5000);
                toggleBlockPuzzle();
                showPushBlocks();
            }

        }
    }
}
