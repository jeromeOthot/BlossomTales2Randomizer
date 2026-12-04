using System;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using MonoMod;
using MonoMod.Cil;

namespace BlossomTales2
{
    public class patch_GameState_Playing
    {
        [MonoModIgnore]
        [PatchGameStatePlayingDraw]
        public extern void Draw(SpriteBatch spriteBatch);
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchGameStatePlayingDraw))]
    class PatchGameStatePlayingDrawAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchGameStatePlayingDraw(ILContext context, CustomAttribute attrib)
        {
            //Remove L.678
            //if (game.IsActive)
            ILCursor cursor = new ILCursor(context);
            cursor.RemoveRange(4);
        }
    }
}
