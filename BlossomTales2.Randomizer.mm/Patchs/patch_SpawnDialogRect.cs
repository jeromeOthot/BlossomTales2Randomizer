using System;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;

namespace BlossomTales2
{
    public class patch_SpawnDialogRect : SpawnDialogRect
    {
        //Constructor to make the code compile
        public patch_SpawnDialogRect(Vector3 position) : base(position)
        {
        }

        [MonoModIgnore]
        [PatchSpawnDialogRectUpdate]
        public extern override void Update(GameTime gameTime);
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchSpawnDialogRectUpdate))]
    class PatchSpawnDialogRectUpdateAttribute : Attribute
    {
    }

    static partial class MonoModRules
    {
        public static void PatchSpawnDialogRectUpdate(ILContext context, CustomAttribute attrib)
        {
            ILCursor cursor = new ILCursor(context);
            //Find L.102
            //Game1.Dialoger.AddLine("Ghost: A living soul to hear our song!");
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdstr("Ghost: A living soul to hear our song!")
            );
            //move to the first instruction of the section
            cursor.Index -= 1;
            //Remove both
            //Game1.Dialoger.AddLine("Ghost: A living soul to hear our song!");
            //Game1.Dialoger.AddLine("Ghost: Sing along with us, Miss Knight!");
            cursor.RemoveRange(12);
        }
    }
}
