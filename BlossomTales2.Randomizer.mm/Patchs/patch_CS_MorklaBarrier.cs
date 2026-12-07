using BlossomTales2.Extensions;
using Microsoft.Xna.Framework;

namespace BlossomTales2
{
    internal class patch_CS_MorklaBarrier : CS_MorklaBarrier
    {
        public override void Init()
        {
            //Do nothing
        }

        public void goPirates()
        {
            //Skip dialog
            if (Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_headToTown))
                return;

            SpawnPirates();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_headToTown);
        }

        //Copied from goPlayer.
        private void SpawnPirates()
        {
            PirateSlash pirateSlash = new PirateSlash(new Vector3(1232f, 0f, 628f));
            PirateRapier pirateRapier = new PirateRapier(new Vector3(1404f, 0f, 628f));
            pirateSlash.AttackRadius = new Point(1000, 500);
            pirateRapier.AttackRadius = new Point(1000, 500);
            Game1.CurrentLevel.Enemies.Add(pirateSlash);
            Game1.CurrentLevel.Enemies.Add(pirateRapier);
        }
    }
}
