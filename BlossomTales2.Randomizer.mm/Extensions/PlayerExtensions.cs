using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Reflection;
using Microsoft.Xna.Framework;

namespace BlossomTales2.Randomizer.mm
{
    internal static class PlayerExtensions
    {
        public static void GiveItemReflection(this Player player, EquipableItem.ItemList item, bool playAnimation = true)
        {
            MethodInfo info = Game1.player.GetType().GetMethod("GiveItem", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(Game1.player, new object[] { item, playAnimation });
        }

        public static void GiveIngredientReflection(this Player player, EquipableItem.IngredientList ingred, int amount = 1, bool playAnimation = false)
        {
            MethodInfo info = Game1.player.GetType().GetMethod("GiveIngredient", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(Game1.player, new object[] { ingred, amount, playAnimation });
        }

        public static void RemoveIngredientReflection(this Player player, EquipableItem.IngredientList item, int amount = 1)
        {
            MethodInfo info = Game1.player.GetType().GetMethod("RemoveIngredient", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(Game1.player, new object[] { item, amount });
        }

        public static void RemoveItem_NEReflection(this Player player, EquipableItem.ItemList item, bool playAnimation = false, int amount = 1)
        {
            MethodInfo info = Game1.player.GetType().GetMethod("RemoveItem_NE", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(Game1.player, new object[] { item, playAnimation, amount });
        }

        public static void ChangeGoldAmountReflection(this Player player, int amount)
        {
            MethodInfo info = Game1.player.GetType().GetMethod("ChangeGoldAmount", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(Game1.player, new object[] { amount });
        }

        public static void LearnSong(this Player player, Globaler.Songs newSong)
        {
            if (Game1.Globals.Learned_Songs.Contains(newSong))
                return;

            Game1.Gui.AddGuiTicker(EquipableItem.IngredientList.NewSong, 1);
            Game1.Globals.Learned_Songs.Add(newSong);

            if (player.ghostTimer < 1)
            {
                player.ClearPlayer();
                player.CurrentAnimation = Player.Animations.GetItem;
            }
            else
            {
                Game1.playSoundCue("newWeapon");
            }

            const int startIndexSong = 56;
            int itemIndex = (int)newSong;
            Game1.playSoundCue("blank098");
            Game1.Particles.Add(new P_GetItem(Game1.player.Position + new Vector3(0.0f, 100f, 0.0f), itemIndex + startIndexSong));
            Game1.Particles.Add(new GetItemLight(Game1.player.Position));
        }

        public static void LearnCombatSwordSkill(this Player player, ItemData itemData)
        {
            const int startIndexSkills = 60;
            int skillIconIndex = 0;

            player.CurrentAnimation = Player.Animations.GetItem;
            switch (itemData.ToString())
            {
                case "WhirldWind":
                    Game1.player.Inventory_NE.Add((EquipableItem.ItemList)patch_EquipableItem.ItemList.WhirldWind);
                    Game1.player.CombatMove_Spin = true;
                    skillIconIndex = 1;
                    break;
                case "JumpSlash":
                    Game1.player.Inventory_NE.Add((EquipableItem.ItemList)patch_EquipableItem.ItemList.JumpSlash);
                    Game1.player.CombatMove_Pound = true;
                    skillIconIndex = 2;
                    break;
                case "SwordDash":
                    Game1.player.Inventory_NE.Add((EquipableItem.ItemList)patch_EquipableItem.ItemList.SwordDash);
                    Game1.player.CombatMove_Roll = true;
                    skillIconIndex = 3;
                    break;
                case "OrbBlast":
                    Game1.player.Inventory_NE.Add((EquipableItem.ItemList)patch_EquipableItem.ItemList.OrbBlast);
                    Game1.player.CombatMove_Blast = true;
                    skillIconIndex = 4;
                    break;
            }

            Game1.playSoundCue("blank098");
            Game1.Particles.Add(new P_GetItem(Game1.player.Position + new Vector3(0.0f, 100f, 0.0f), startIndexSkills + skillIconIndex));
            Game1.Particles.Add(new GetItemLight(Game1.player.Position));

        }
    }
}
