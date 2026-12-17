using System;
using BlossomTales2.Extensions;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_CS_BridgeTroll : CS_BridgeTroll
    {
        //Private field to make the code compile.
        private Puppet bridgeTroll;

        [MonoModIgnore]
        [PatchCSBridgeTrollInit]
        public extern void Init();

        public extern void orig_armPump();
        public void armPump()
        {
            orig_armPump();
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_talkToGruff);
        }

        public void giveGruffJuice()
        {
            Game1.player.RemovePlayerControls = true;
            Game1.Gui.HideHud = true;
            bridgeTroll.jump();
            bridgeTroll.play("armPump");
            Mod_SkipGiveDialog();
        }

        public void gruffLuv()
        {
            Game1.playSoundCue("hop_2");
            if (Game1.player.Ability[0] is E_Jar_Health)
            {
                Game1.player.Ability[0] = new E_Jar_Empty();
                Game1.player.Inventory[Game1.player.AbilityIndex[0]] = EquipableItem.ItemList.Jar_Empty;
            }
            else if (Game1.player.Ability[1] is E_Jar_Health)
            {
                Game1.player.Ability[1] = new E_Jar_Empty();
                Game1.player.Inventory[Game1.player.AbilityIndex[1]] = EquipableItem.ItemList.Jar_Empty;
            }
            else if (Game1.player.Inventory.Contains(EquipableItem.ItemList.Jar_Health))
            {
                int index = Game1.player.Inventory.IndexOf(EquipableItem.ItemList.Jar_Health);
                Game1.player.Inventory[index] = EquipableItem.ItemList.Jar_Empty;
            }
            Game1.Particles.Add(new P_GiveNPCItem(Game1.player.Position, 12, bridgeTroll.getPosition() + new Vector3(0f, 32f, 0f)));
            tweener.Timer(1.5f).OnComplete(delegate
            {
                Game1.playSoundCue("ding_2");
                tweener.Timer(0.4f).OnBegin(delegate
                {
                    Game1.playSoundCue("blank142");
                }).Repeat(2);
                bridgeTroll.play("drink");
            });
            tweener.Timer(2.5f).OnComplete(delegate
            {
                Game1.playSoundCue("ding_2");
                bridgeTroll.play("armPump");
                bridgeTroll.jump();
                Mod_SkipHappyDialog();
            });
        }

        public void emptyBottle()
        {
            Game1.Particles.Add(new P_GetItem(Game1.player.Position + new Vector3(0f, 100f, 0f), 11));
            tweener.Timer(1.5f).OnComplete(Mod_SkipPassDialog);
        }

        public extern void orig_goPlayer();
        public void goPlayer()
        {
            orig_goPlayer();
            //The "bye" function is too long to mod the objective value.
            //Modding it here instead.
            Game1Extensions.MarkObjectiveComplete(Globaler.MainGameObjective.jungles_giveGruffJuice);
            Globaler.MainGameObjective mainGameObjective = Game1.Globals.MainQuestObjective;
            tweener.Timer(0.1f).OnComplete(delegate
            {
                Game1.Globals.MainQuestObjective = mainGameObjective;
            });
        }

        private void Mod_SkipGiveDialog()
        {
            gruffLuv();
        }

        private void Mod_SkipHappyDialog()
        {
            emptyBottle();
        }

        private void Mod_SkipPassDialog()
        {
            bye();
        }
    }

    public class ModCSBridgeTroll
    {
        public static bool Mod_ShouldDisplayTroll()
        {
            return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_giveGruffJuice);
        }

        public static bool Mod_ShouldTriggerTrollCutscene()
        {
            return false;
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCSBridgeTrollInit))]
    class PatchCSBridgeTrollInitAttribute : Attribute
    {
    }

    static partial class MonoModRules
    {
        public static void PatchCSBridgeTrollInit(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modCSBridgeTroll = MonoModRule.Modder.FindType("BlossomTales2.ModCSBridgeTroll").Resolve();
            MethodDefinition mod_ShouldDisplayTrollMethod = modCSBridgeTroll.FindMethod("Mod_ShouldDisplayTroll");
            MethodDefinition mod_ShouldTriggerTrollCutscene = modCSBridgeTroll.FindMethod("Mod_ShouldTriggerTrollCutscene");

            ILCursor cursor = new ILCursor(context);
            //Find L.30
            //if (Game1.Globals.MainQuestObjective < Globaler.MainGameObjective.jungles_headToTown)
            ILLabel returnLabel = null;
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Globals"),
                instr => instr.MatchLdfld("BlossomTales2.Globaler", "MainQuestObjective"),
                instr => instr.MatchLdcI4(11),
                instr => instr.MatchBlt(out returnLabel)
            );
            //Replace with
            //if(ModCSBridgeTroll.Mod_ShouldTriggerTrollCutscene())
            cursor.RemoveRange(4);
            ILLabel branchFalseLabel = cursor.MarkLabel();
            cursor.Emit(OpCodes.Call, mod_ShouldTriggerTrollCutscene);
            cursor.Emit(OpCodes.Brtrue, returnLabel);
            //Find
            //if (Game1.Globals.MainQuestObjective == Globaler.MainGameObjective.jungles_talkToWitch || Game1.Globals.MainQuestObjective == Globaler.MainGameObjective.jungles_giveGruffJuice)
            cursor.GotoPrev(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Globals"),
                instr => instr.MatchLdfld("BlossomTales2.Globaler", "MainQuestObjective"),
                instr => instr.MatchLdcI4(9),
                instr => instr.MatchBeq(out ILLabel label),
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Globals"),
                instr => instr.MatchLdfld("BlossomTales2.Globaler", "MainQuestObjective"),
                instr => instr.MatchLdcI4(10),
                instr => instr.MatchBneUn(out ILLabel label)
            );
            //Replace with
            //if(ModCSBridgeTroll.Mod_ShouldDisplayTroll())
            cursor.RemoveRange(8);
            cursor.Emit(OpCodes.Call, mod_ShouldDisplayTrollMethod);
            cursor.Emit(OpCodes.Brfalse, branchFalseLabel);
        }
    }
}
