using System;
using BlossomTales2.Extensions;
using BlossomTales2.Randomizer.mm;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_GUI : GUI
    {
        public extern void orig_AddGuiTicker(EquipableItem.IngredientList thingg, int amountt);

        [MonoModIgnore]
        [PatchGuiDraw]
        public extern void Draw(SpriteBatch spriteBatch);

        public void AddGuiTicker(EquipableItem.IngredientList thingg, int amountt)
        {
            if (thingg == EquipableItem.IngredientList.MapUpdated)
                return;

            orig_AddGuiTicker(thingg, amountt);
        }
    }

    public class Mod_GUI
    {
        public static bool Mod_HasNotOpenedMorkla()
        {
            if (RandomizerSettings.GamePlay.OpenWorldState)
                return !Game1Extensions.IsObjectiveCompleted(Globaler.MainGameObjective.jungles_crabsCaughtMorkla);
            else
                return Game1.Globals.MainQuestObjective < Globaler.MainGameObjective.jungles_morklaEnter;
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchGuiDraw))]
    class PatchGuiDrawAttribute : Attribute
    {
    }

    static partial class MonoModRules
    {
        public static void PatchGuiDraw(ILContext context, CustomAttribute attrib)
        {
            ILCursor cursor = new ILCursor(context);
            PatchMorklaCrabs(cursor);
            PatchSwordButtonIcon(cursor);
        }

        private static void PatchMorklaCrabs(ILCursor cursor)
        {
            TypeDefinition modGUI = MonoModRule.Modder.FindType("BlossomTales2.Mod_GUI").Resolve();
            MethodDefinition mod_HasNotOpenedMorklaMethod = modGUI.FindMethod("Mod_HasNotOpenedMorkla");

            //Find L.447
            //Go to the second part of the if, after &&.
            //else if (guiTicker.thing == EquipableItem.IngredientList.Crab && Game1.Globals.MainQuestObjective < Globaler.MainGameObjective.jungles_morklaEnter)
            ILLabel returnLabel = null;
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "Globals"),
                instr => instr.MatchLdfld("BlossomTales2.Globaler", "MainQuestObjective"),
                instr => instr.MatchLdcI4(16),
                instr => instr.MatchBge(out returnLabel));

            //Replace with
            //else if (guiTicker.thing == EquipableItem.IngredientList.Crab && Mod_HasNotOpenedMorkla())
            cursor.RemoveRange(4);
            cursor.Emit(OpCodes.Call, mod_HasNotOpenedMorklaMethod);
            cursor.Emit(OpCodes.Brfalse, returnLabel);
        }

        private static void PatchSwordButtonIcon(ILCursor cursor)
        {
            //Find L.521
            // else
            // {
            //    int num19 = 46;
            //    if (Game1.player.SwordLevel == 2)
            ILLabel elseBranchLabel = null;
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchBr(out elseBranchLabel),
                instr => instr.MatchLdcI4(46),
                instr => instr.MatchStloc(36),
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "player"),
                instr => instr.MatchLdfld("BlossomTales2.Player", "SwordLevel"),
                instr => instr.MatchLdcI4(2),
                instr => instr.MatchBneUn(out _)
            );

            //Skip the br instruction
            cursor.Index++;

            // Add
            // else if(Game1.player.SwordLevel > 0)
            // instead of
            // else
            ILLabel elseIfLabel = cursor.MarkLabel();
            TypeDefinition game1Type = MonoModRule.Modder.FindType("BlossomTales2.Game1").Resolve();
            FieldDefinition playerField = game1Type.FindField("player");
            cursor.Emit(OpCodes.Ldsfld, playerField);
            TypeDefinition playerType = MonoModRule.Modder.FindType("BlossomTales2.Player").Resolve();
            FieldDefinition swordLevelField = playerType.FindField("SwordLevel");
            cursor.Emit(OpCodes.Ldfld, swordLevelField);
            cursor.Emit(OpCodes.Ldc_I4, 0);
            cursor.Emit(OpCodes.Ble, elseBranchLabel);

            //Find the previous branch
            // if (num24 != -1)
            ILLabel ifBranchLabel = null;
            cursor.GotoPrev(MoveType.Before,
                instr => instr.MatchLdloc(15),
                instr => instr.MatchLdcI4(-1),
                instr => instr.MatchBeq(out ifBranchLabel)
            );

            //Replace branch target.
            ifBranchLabel.Target = elseIfLabel.Target;
        }
    }
}
