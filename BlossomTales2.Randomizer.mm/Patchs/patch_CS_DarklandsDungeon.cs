using BlossomTales2.Extensions;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    public class patch_CS_DarklandsDungeon : CS_DarklandsDungeon
    {
        //Private fields to make the code compile.
        private Puppet door;
        private bool inited;

        public override void Init()
        {
            if (Mod_IsEnterDungeonObjectiveCompleted())
            {
                foreach (LevelObject levelObject in Game1.CurrentLevel.LevelObjects)
                {
                    if (levelObject is Sign)
                    {
                        levelObject.Alive = false;
                    }
                }
                inited = true;
            }
            else
            {
                door = new Puppet("dlandsDoor", new Vector3(1216f, 0f, 784f));
                door.collide = true;
                puppets.Add(door);
            }
            if (Game1.Globals.MainQuestObjective == Globaler.MainGameObjective.lab_talkToBlacksmith && Game1.Globals.mansionShowUpdate)
            {
                Game1.Globals.mansionShowUpdate = false;
                Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.MapUpdated, 1);
            }
        }

        private void talk()
        {
            Mod_SkipTalkDialog();
        }

        public void moveForward()
        {
            Game1.player.MoveToPosition(new Vector3(1216f, 0f, 896f), 1);
            tweener.Timer(0.5f).OnComplete(delegate
            {
                tweener.Timer(1.2f).Repeat(2).OnBegin(delegate
                {
                    Game1.playSoundCue("blank152");
                    Game1.Camera.Shake(8f, 0.95f);
                    door.bounce();
                });
                Mod_SkipMoveForwardDialog();
            });
        }

        public extern void orig_goPlayer();
        public void goPlayer()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_goPlayer();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.dark_enterDungeon);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        private bool Mod_IsEnterDungeonObjectiveCompleted()
        {
            return Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_enterDungeon);
        }

        private void Mod_SkipTalkDialog()
        {
            moveForward();
        }

        private void Mod_SkipMoveForwardDialog()
        {
            openDoor();
        }
    }
}
