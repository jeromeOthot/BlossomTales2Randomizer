using BlossomTales2.Extensions;

namespace BlossomTales2
{
    public class patch_CS_CanyonBossDoor : CS_CanyonBossDoor
    {

        public override void Init()
        {
            if (Mod_HasNotDefeatedGolemBoss())
                placeDoorDown();
        }

        public extern void orig_openDoor();
        public void openDoor()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_openDoor();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.canyons_headToGolem);
            Game1.Globals.MainQuestObjective = mainGameObjective;
        }

        private bool Mod_HasNotDefeatedGolemBoss()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.canyons_headToGolem);
        }
    }
}
