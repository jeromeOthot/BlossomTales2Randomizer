using System;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_CS_Owl : CS_Owl
    {
        //Private fields to make the code compile.
        private Puppet owlHead;
        private Puppet z1;
        private Puppet z2;

        [MonoModIgnore]
        [PatchCSOwlInit]
        public extern override void Init();

        public void wakeOwl()
        {
            if (ModCSOwl.Mod_IsTalkToOwlObjectiveNotCompleted())
            {
                owlHead.play("awake", "blink");
                owlHead.bounce();
                Game1.Camera.Shake(12f, 0.95f);
                Game1.Gui.HideHud = true;
                z1.play("hide");
                z2.play("hide");
                Game1.playSoundCue("blank124");
                Game1.Gui.HideHud = true;
                Game1.player.RemovePlayerControls = true;
                Game1.player.Direction = 1;
                tweener.Timer(1f).OnComplete(delegate
                {
                    Game1.player.Direction = 1;
                    Mod_SkipDialog();
                });
            }
        }

        public void giveBoomerang()
        {
            Mod_GiveItem();
            const float mod_duration = 2f;

            tweener.Timer(mod_duration).OnComplete(talkMore);
        }

        public void talkMore()
        {
            Mod_SkipPostItemDialog();
        }

        public extern void orig_endScene();
        public void endScene()
        {
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            orig_endScene();
            Game1.Globals.MainQuestObjective = mainGameObjective;
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.dark_talkToOwl);
        }

        private void Mod_GiveItem()
        {
            RandomizerSingleton.Instance.GiveItemAtLocation("owl", Vector3.Zero);
        }

        private void Mod_SkipDialog()
        {
            giveBoomerang();
        }

        private void Mod_SkipPostItemDialog()
        {
            endScene();
        }
    }

    public class ModCSOwl
    {
        public static bool Mod_IsTalkToOwlObjectiveNotCompleted()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.dark_talkToOwl);
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCSOwlInit))]
    class PatchCSOwlInitAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchCSOwlInit(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modCsOwlType = MonoModRule.Modder.FindType("BlossomTales2.ModCSOwl").Resolve();
            MethodDefinition mod_IsTalkToOwlObjectiveNotCompleted = modCsOwlType.FindMethod("Mod_IsTalkToOwlObjectiveNotCompleted");

            ILCursor cursor = new ILCursor(context);
            //Find L.127
            //if (Game1.Globals.MainQuestObjective < Globaler.MainGameObjective.dark_enterDungeon)
            ILLabel returnLabel = null;
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Globals"),
                instr => instr.MatchLdfld("BlossomTales2.Globaler", "MainQuestObjective"),
                instr => instr.MatchLdcI4(39),
                instr => instr.MatchBlt(out returnLabel)
            );
            //Replace with
            //if (ModCSOwl.Mod_IsTalkToOwlObjectiveNotComplete())
            cursor.RemoveRange(4);
            cursor.Emit(OpCodes.Call, mod_IsTalkToOwlObjectiveNotCompleted);
            cursor.Emit(OpCodes.Brtrue, returnLabel);
        }
    }
}
