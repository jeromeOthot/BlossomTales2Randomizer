using Microsoft.Xna.Framework;
using MonoMod;

namespace BlossomTales2
{
    public class patch_CS_SleepyMermaid : CS_SleepyMermaid
    {
        //Private fields to make the code compile.
        private Puppet mermaid;
        private Puppet Z;
        private Puppet Zz;
        private Puppet Zzz;

        public void wakeUp()
        {
            Game1.Globals.sleepyMermaidState = 1;
            tweener.CancelAndComplete();
            Z.Alive = false;
            Zz.Alive = false;
            Zzz.Alive = false;
            mermaid.play("awake");
            mermaid.jump();
            mermaid.bounce();
            tweener.Timer(1f).OnComplete(Mod_SkipWakeUpDialog);
        }

        [MonoModPatch("<jumpOut>b__7_0")]
        public void jumpOutLambda()
        {
            mermaid.play("water");
            for (int i = 0; i < 50; i++)
            {
                int num = Game1.RandomNumber.Next(1, 3);
                Game1.Particles.Add(new P_WaterSquare(mermaid.getPosition(), Game1.GetRandomVelocity(5f, 10f, 5f, 10f), new Vector3(num, 0f, num), Color.LightBlue));
            }
            Game1.playSoundCue("blank057");
            Mod_SkipJumpOutDialog();
        }

        private void Mod_SkipWakeUpDialog()
        {
            jumpOut();
        }

        private void Mod_SkipJumpOutDialog()
        {
            vanish();
        }
    }
}
