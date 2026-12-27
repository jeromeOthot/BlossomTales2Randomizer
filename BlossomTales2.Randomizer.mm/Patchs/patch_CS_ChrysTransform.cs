using System;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_CS_ChrysTransform : CS_ChrysTransform
    {
        private Puppet chrysm;
        private Puppet goblinKing;

        public void lilyTalk1()
        {
            Game1.player.bounce(4.5f, 0.25f, 1);
            Mod_SkipPreDialog();
        }

        [MonoModIgnore]
        [PatchCsChrysTransformGoKing]
        public extern void goKing();


        [MonoModPatch("<transform>b__18_4")]
        private void TransformLambda()
        {
            Game1.playSoundCue("blank198");
            goblinKing.play("laugh", "laugh", "idleDown");
            Mod_SkipTransformDialog();
        }

        [MonoModPatch("<jumpChrys>b__19_0")]
        private void JumpChrysLambda()
        {
            chrysm.play("idle");
            Game1.Camera.Shake(8f, 0.95f);
            Mod_SkipJumpChrysDialog();
        }

        private void Mod_SkipPreDialog()
        {
            goKing();
        }

        private void Mod_SkipKingDialog()
        {
            transform();
        }

        private void Mod_SkipTransformDialog()
        {
            jumpChrys();
        }

        private void Mod_SkipJumpChrysDialog()
        {
            runAway();
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCsChrysTransformGoKing))]
    class PatchCsChrysTransformGoKingAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchCsChrysTransformGoKing(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modCsChrysTransformType = MonoModRule.Modder.FindType("BlossomTales2.CS_ChrysTransform").Resolve();
            MethodDefinition mod_SkipKingDialogMethod = modCsChrysTransformType.FindMethod("Mod_SkipKingDialog");

            ILCursor cursor = new ILCursor(context);
            //Find L.58
            //Game1.Dialoger.AddLine("Minotaur King: I hereby dub thee... <R>The <R>Minotaur <R>Prince!", new Action(this.transform));
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Dialoger"),
                instr => instr.MatchLdstr("Minotaur King: I hereby dub thee... <R>The <R>Minotaur <R>Prince!")
            );
            //Replace with
            //Mod_SkipKingDialog();
            cursor.RemoveRange(6);
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.Emit(OpCodes.Callvirt, mod_SkipKingDialogMethod);
        }
    }
}
