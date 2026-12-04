using System;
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
    class patch_Chest_Small : Chest_Small
    {
        //Empty constructor for compilation
        public patch_Chest_Small(Vector3 position) : base(position)
        {
        }

        [MonoModIgnore]
        [PatchChestSmallUpdate]
        public extern void Update(GameTime gameTime);

        public extern void orig_OpenDoorGates();

        private void OpenDoorGates()
        {
            bool flag = false;
            for (int i = 0; i < Game1.CurrentLevel.LevelObjects.Count; i++)
            {
                if (Game1.CurrentLevel.LevelObjects[i] is CameraOverrideObject && Game1.CurrentLevel.LevelObjects[i].IDNumber == IDNumber)
                {
                    Game1.CamController.focusCameraOnTarget(new Vector2(Game1.CurrentLevel.LevelObjects[i].Position.X, Game1.CurrentLevel.LevelObjects[i].Position.Z), Game1.CurrentLevel.LevelObjects[i].Velocity.X, Game1.CurrentLevel.LevelObjects[i].Velocity.Y);
                    Game1.CamController.IDNumber = IDNumber;
                    Game1.CamController.OpenBoth = true;
                    flag = true;
                    break;
                }
            }

            //Hack to open locked door in Green Gem chest in Morkla.
            if (flag && IDNumber != 11)
            {
                return;
            }

            bool flag2 = false;
            for (int j = 0; j < Game1.CurrentLevel.LevelObjects.Count; j++)
            {
                if (Game1.CurrentLevel.LevelObjects[j] is DoorGate)
                {
                    Game1.CurrentLevel.LevelObjects[j].Velocity.Y = 0f;
                    flag2 = true;
                }
            }

            if (flag2)
            {
                Game1.Camera.Shake(8f, 0.96f);
            }
        }
    }

    public class ModChestSmall
    {
        public static  void Mod_GiveItem(Chest_Small chest)
        {
            string mapName = Game1.CurrentLevel.Name;
            //For some reason, this map name get mixed up.
            if(mapName == "jungles-22x20.tmx")
                mapName = "overworld-22x20.tmx";

            ItemData item = RandomizerSingleton.Instance.GetItemAtLocation(mapName, chest.Name, chest.Position);
            if (item != null)
            {
                RandomizerSingleton.Instance.GiveItem(item);
                HandleSpecialChests(chest);
            }
            else //Conserver le comportement de base si le chest n'est pas dans la liste.
            {
                GameLogger.LogInfo("Localisation NOT FOUND: " + new LocationId(Game1.CurrentLevel.Name, chest.Name, chest.Position).ToString());
                RandomizerSingleton.Instance.GiveItem(new ItemData(ItemType.Tomahawk));
            }
        }

        private static void HandleSpecialChests(Chest_Small chest)
        {
            //Logic adapted from Chest_Small.Update()
            if (chest.IDNumber == 0)
            {
                if (Game1.LevelName == "blossom-house4.tmx" && chest.Position == new Vector3(408f, 0f, 340f))
                    Game1.Globals.BlossomHouse4Chest = 2;
            }
            else if (chest.IDNumber == 1)
            {
                if (Game1.LevelName == "mansion-4.tmx")
                {
                    Game1.Globals.Mansion4Chest = 2;
                }
                else if (Game1.LevelName == "mansion-16.tmx")
                {
                    Game1.Globals.Mansion16Chest = 2;
                }
                else if (Game1.LevelName == "mansion-20.tmx")
                {
                    Game1.Globals.Mansion20Chest = 2;
                }
                else if (Game1.LevelName == "castle-7.tmx")
                {
                    Game1.Globals.Castle7Chest = 2;
                    chest.opendoors = true;
                    chest.IDNumber = 4;
                }
                else if (Game1.LevelName == "morkla-8.tmx")
                {
                    Game1.Globals.Morkla8Chest = 2;
                }
            }
            else if (chest.IDNumber == 2)
            {
                chest.opendoors = true;
            }
            else if (chest.IDNumber == 3)
            {
                if (Game1.LevelName == "overworld-23x18.tmx")
                    Game1.Globals.Ow23x18Chest = 2;
            }
            else if (chest.IDNumber == 11)
            {
                chest.opendoors = true;
            }
            else if (chest.IDNumber == 20)
            {
                Game1.Globals.sleepyManState = 3;
            }
            else if (chest.IDNumber == 21)
            {
                Game1.Globals.Lighthouse_State = 5;
            }
            else if (chest.IDNumber == 22)
            {
                Game1.Globals.darklandsGhostTreasureState = 3;
            }
        }
    }
}

namespace MonoMod
{
    [MonoModCustomMethodAttribute(nameof(MonoModRules.PatchChestSmallUpdate))]
    class PatchChestSmallUpdateAttribute : Attribute { }

    static partial class MonoModRules
    {
        public static void PatchChestSmallUpdate(ILContext context, CustomAttribute attrib)
        {
            TypeDefinition modChestSmallType = MonoModRule.Modder.FindType("BlossomTales2.ModChestSmall").Resolve();
            MethodDefinition modGiveItemMethod = modChestSmallType.FindMethod("Mod_GiveItem");

            ILCursor cursor = new ILCursor(context);
            //Find L.211
            //if (this.Frame > 2 && this.opendoors)
            cursor.GotoNext(MoveType.Before,
                instr => instr.MatchLdarg(0),
                instr => instr.MatchLdfld("BlossomTales2.LevelObject", "Frame"),
                instr => instr.MatchLdcI4(2),
                instr => instr.MatchBle(out ILLabel label)
            );
            int endIndex = cursor.Index;
            //Find L.119
            //if (this.IDNumber == 0)
            cursor.GotoPrev(MoveType.Before,
                instr => instr.MatchLdarg(0),
                instr => instr.MatchLdfld("BlossomTales2.LevelObject", "IDNumber"),
                instr => instr.MatchBrtrue(out ILLabel label)
            );
            int startIndex = cursor.Index;
            //Remove all from L.119 to L.210
            //and replace with
            //ModChestSmall.Mod_GiveItem(this)
            cursor.RemoveRange(endIndex - startIndex);
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.Emit(OpCodes.Call, modGiveItemMethod);
        }
    }
}
