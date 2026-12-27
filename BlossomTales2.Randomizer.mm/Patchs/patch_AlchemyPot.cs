using System;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;

namespace BlossomTales2
{
    public class patch_AlchemyPot : AlchemyPot
    {
        //Empty constructor to make the code compile.
        public patch_AlchemyPot(Vector3 position) : base(position)
        {
        }

        [MonoModIgnore]
        [PatchAlchemyPotUpdate]
        public extern override void Update(GameTime gameTime);
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchAlchemyPotUpdate))]
    class PatchAlchemyPotUpdate : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchAlchemyPotUpdate(ILContext context, CustomAttribute attrib)
        {
            ILCursor cursor = new ILCursor(context);
            //Find L.118
            //Game1.player.giveNewItemDescription = (int)item;
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdsfld("BlossomTales2.Game1", "player"),
                instr => instr.MatchLdarg(0),
                instr => instr.MatchLdfld("BlossomTales2.AlchemyPot", "item"),
                instr => instr.MatchStfld("BlossomTales2.Player", "giveNewItemDescription")
            );
            //Remove line
            cursor.RemoveRange(4);
        }
    }
}
