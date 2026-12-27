using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod;
using MonoMod.Cil;
using MonoMod.InlineRT;
using MonoMod.Utils;

namespace BlossomTales2
{
    public class patch_CS_Credits : CS_Credits
    {
        //Private fields for code to compile.
        private int yOffset;

        [MonoModIgnore]
        [PatchCsCreditsUpdate]
        public extern override void Update(GameTime gameTime);

        [MonoModIgnore]
        [PatchCsCreditsDraw]
        public extern override void Draw(SpriteBatch spriteBatch);

        private int Mod_Credits(SpriteBatch spriteBatch, int yPos)
        {
            yPos += (int)(Game1.ScreenHeight * 0.4f);
            string text = "RANDOMIZER MOD DEVELOPMENT";
            spriteBatch.DrawString(Game1.fontPS12, text, Game1.Camera.Center + new Vector2(0f, yPos + yOffset), Color.White, 0f, Game1.fontPS12.MeasureString(text) / 2f, 2f, SpriteEffects.None, 10f);
            yPos += (int)(Game1.ScreenHeight * 0.25f);
            text = "BigJer555";
            spriteBatch.DrawString(Game1.fontPS12, text, Game1.Camera.Center + new Vector2(0f, yPos + yOffset), Color.White, 0f, Game1.fontPS12.MeasureString(text) / 2f, 2f, SpriteEffects.None, 10f);
            yPos += 60;
            text = "boumarca";
            spriteBatch.DrawString(Game1.fontPS12, text, Game1.Camera.Center + new Vector2(0f, yPos + yOffset), Color.White, 0f, Game1.fontPS12.MeasureString(text) / 2f, 2f, SpriteEffects.None, 10f);
            return yPos;
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCsCreditsDraw))]
    class PatchCsCreditsDrawAttribute : Attribute { }

    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchCsCreditsUpdate))]
    class PatchCsCreditsUpdateAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchCsCreditsDraw(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modCsCreditsType = MonoModRule.Modder.FindType("BlossomTales2.CS_Credits").Resolve();
            MethodDefinition mod_CreditsMethod = modCsCreditsType.FindMethod("Mod_Credits");

            ILCursor cursor = new ILCursor(context);
            //Find L.465
            //string str2 = "Thanks for Playing!";
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdstr("Thanks for Playing!")
            );
            cursor.Index -= 8;
            //Add
            //Mod_Credits();
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.Emit(OpCodes.Ldarg_1);
            cursor.Emit(OpCodes.Ldloc_1);
            cursor.Emit(OpCodes.Callvirt, mod_CreditsMethod);
            cursor.Emit(OpCodes.Stloc_1);
        }

        public static void PatchCsCreditsUpdate(ILContext context, CustomAttribute attrib)
        {
            ILCursor cursor = new ILCursor(context);
            //Find L.188
            //if (yOffset < -9000)
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdcI4(-9000)
            );

            //Replace -9000 with -9500
            cursor.Remove();
            cursor.Emit(OpCodes.Ldc_I4, -9500);
        }
    }
}

