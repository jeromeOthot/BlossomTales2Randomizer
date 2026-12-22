using System;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_CS_MinotaurThroneOutside : CS_MinotaurThroneOutside
    {
        private Puppet lily;
        private Puppet goblinKing;
        private Puppet chrys;

        [MonoModPatch("<getUpLily>b__27_0")]
        private void GetUpLilyLambda()
        {
            Game1.playSoundCue("blank198");
            goblinKing.play("laugh2", "laugh2", "idleDown");
            Mod_SkipGetUpLilyDialog();
        }

        public void cryOut()
        {
            Game1.playSoundCue("blank008");
            tweener.Timer(0.22f).OnComplete(delegate
            {
                Game1.playSoundCue("blank008");
            });
            tweener.Timer(0.44f).OnComplete(delegate
            {
                Game1.playSoundCue("blank008");
            });
            Mod_SkipCryOutDialog();
        }

        public void zapNTalk1()
        {
            shockLily(1, 2);
            Game1.playSoundCue("blank198");
            goblinKing.play("point");
            Mod_SkipToChrysGetUp();
        }

        [MonoModPatch("<chrysGetUp>b__33_1")]
        public void chrysGetUpLambda()
        {
            Mod_SkipGrandpaTalk();
        }

        [MonoModIgnore]
        [PatchCsMinotaurThroneOutsideWalkOverChrys]
        public extern void walkOverChrys();

        [MonoModPatch("<pickUpKing>b__35_1")]
        public void pickUpKingLambda()
        {
            Mod_SkipPickUpKingDialog();
        }

        [MonoModPatch("<moveToEdge>b__36_0")]
        public void moveToEdgeLambda()
        {
            Mod_SkipMoveToEdgeDialog();
        }

        public void checkLily()
        {
            chrys.play("kneel");
            Game1.playSoundCue("blank008");
            tweener.Timer(0.2f).OnComplete(delegate
            {
                Game1.playSoundCue("blank008");
            });
            Mod_SkipCheckLilyDialog();
        }

        [MonoModPatch("<lilyPopUp>b__39_1")]
        public void lilyPopUpLambda()
        {
            Mod_SkipLilyPopUpDialog();
        }

        [MonoModPatch("<mk2Talk>b__41_0")]
        public void mk2TalkLambda()
        {
            lily.play("idleUp");
            chrys.play("idleUp");
            Mod_SkipMk2Dialog();
        }

        public void lilyKneel()
        {
            lily = new Puppet("lily", Game1.player.Position);
            Game1.player.StopDrawing = true;
            Game1.player.StopUpdating = true;
            puppetList.Add(lily);
            puppets.Add(lily);
            lily.play("kneel");
            Mod_SkipToChrysLookUp();
        }

        public void chrysLookUp()
        {
            puppetList.Add(lily);
            puppets.Add(lily);
            chrys.play("lookUpDead");
            Mod_SkipToOwl();
        }

        private void Mod_SkipGetUpLilyDialog()
        {
            moveOrbToPosition();
        }

        private void Mod_SkipCryOutDialog()
        {
            zapNTalk1();
        }

        private void Mod_SkipToChrysGetUp()
        {
            chrysGetUp();
        }

        private void Mod_SkipGrandpaTalk()
        {
            walkOverChrys();
        }

        private void Mod_SkipPickUpKingDialog()
        {
            moveToEdge();
        }

        private void Mod_SkipMoveToEdgeDialog()
        {
            tossEm();
        }

        private void Mod_SkipCheckLilyDialog()
        {
            lilyPopUp();
        }

        private void Mod_SkipLilyPopUpDialog()
        {
            hugItOut();
        }

        private void Mod_SkipMk2Dialog()
        {
            shootChrys();
        }

        private void Mod_SkipWalkOverChrys()
        {
            tweener.Timer(5f).OnComplete(pickUpKing);
        }

        private void Mod_SkipToChrysLookUp()
        {
            chrysLookUp();
        }

        private void Mod_SkipToOwl()
        {
            goOwl();
        }

        [MonoModPatch("<>c")]
        private class patch_CS_MinotaurThroneOutsideLambdas
        {
            [MonoModPatch("<chrysHit>b__43_1")]
            public void chrysHitLambda()
            {
                Mod_SkipToFight();
            }

            private void Mod_SkipToFight()
            {
                DialogLibrary.LineTrigger("mto_startFight", 0);
            }
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCsMinotaurThroneOutsideWalkOverChrys))]
    class PatchCsMinotaurThroneOutsideWalkOverChrysAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchCsMinotaurThroneOutsideWalkOverChrys(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modCsMinotaurThroneOutsideType = MonoModRule.Modder.FindType("BlossomTales2.CS_MinotaurThroneOutside").Resolve();
            MethodDefinition mod_SkipWalkOverChrysMethod = modCsMinotaurThroneOutsideType.FindMethod("Mod_SkipWalkOverChrys");

            ILCursor cursor = new ILCursor(context);
            //Find L.257
            //Game1.Narrator.AddLine("Grandpa: <D>Chrys couldn't bear to watch the evil king hurt his sister...", 12);
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Narrator"),
                instr => instr.MatchLdstr("Grandpa: <D>Chrys couldn't bear to watch the evil king hurt his sister...")
            );
            //Remove dialogs
            //Game1.Narrator.AddLine("Grandpa: <D>Chrys couldn't bear to watch the evil king hurt his sister...", 12);
            //Game1.Dialoger.AddLine("Minotaur King: Do not interfere, prince. This must be done.");
            //Game1.Dialoger.AddLine("Minotaur King: Now, young <B>Lily... you will die.", pickUpKing);
            cursor.RemoveRange(19);
            //Replace with
            //Mod_SkipKingDialog();
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.Emit(OpCodes.Callvirt, mod_SkipWalkOverChrysMethod);
        }
    }
}
