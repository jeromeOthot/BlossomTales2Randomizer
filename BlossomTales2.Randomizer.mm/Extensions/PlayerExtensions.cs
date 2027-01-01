using System.Reflection;
using Microsoft.Xna.Framework;

namespace BlossomTales2.Randomizer.mm
{
    internal static class PlayerExtensions
    {
        public static bool GotItemWitchCanyon { get; set; }
        public static bool GotItemWitchDarkwood { get; set; }
        public static bool GotItemWitchJungle { get; set; }
        public static bool GotItemWitchLabyrinth { get; set; }

        public static void GiveItemReflection(this Player player, EquipableItem.ItemList item, bool playAnimation = true)
        {
            MethodInfo info = player.GetType().GetMethod("GiveItem", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(player, new object[] { item, playAnimation });
        }

        public static void GiveIngredientReflection(this Player player, EquipableItem.IngredientList ingred, int amount = 1, bool playAnimation = false)
        {
            MethodInfo info = player.GetType().GetMethod("GiveIngredient", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(player, new object[] { ingred, amount, playAnimation });
        }

        public static void RemoveIngredientReflection(this Player player, EquipableItem.IngredientList item, int amount = 1)
        {
            MethodInfo info = player.GetType().GetMethod("RemoveIngredient", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(player, new object[] { item, amount });
        }

        public static void RemoveItem_NEReflection(this Player player, EquipableItem.ItemList item, bool playAnimation = false, int amount = 1)
        {
            MethodInfo info = player.GetType().GetMethod("RemoveItem_NE", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(player, new object[] { item, playAnimation, amount });
        }

        public static void ChangeGoldAmountReflection(this Player player, int amount)
        {
            MethodInfo info = player.GetType().GetMethod("ChangeGoldAmount", BindingFlags.NonPublic | BindingFlags.Instance);
            info.Invoke(player, new object[] { amount });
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

        public static void LearnRecipe(this Player player, ItemData itemData)
        {
            GameLogger.LogInfo("LearnRecipe: " + itemData.ToString() );
            const int startIndexSkills = 60;
            int skillIconIndex = 0;

            player.CurrentAnimation = Player.Animations.GetItem;
            switch (itemData.ToString())
            {
                case "RecipeHealth":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Health))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_Health);
                    }
                    break;
                case "RecipeRejuvenation":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Resurrection))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_Resurrection);
                    }
                    break;
                case "RecipeMushroomSoup":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_ReduceCost))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_ReduceCost);
                    }
                    break;
                case "RecipeDragonheart":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Fire))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_Fire);
                    }
                    break;
                case "RecipeSpeedster":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Speedster))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_Speedster);
                    }
                    break;
                case "RecipeSlowTime":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_SlowTime))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_SlowTime);
                    }
                    break;
                case "RecipeDoubleDamage":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_DoubleDamage))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_DoubleDamage);
                    }
                    break;
                case "RecipeBubbleShield":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_BubbleShield))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_BubbleShield);
                    }
                    break;
                case "RecipeGhoulIxir":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_Ghost))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_Ghost);
                    }
                    break;
                case "RecipeArmorOrbs":
                    if (!Game1.Globals.Learned_Potions.Contains(EquipableItem.ItemList.Jar_ArmorOrbs))
                    {
                        Game1.Globals.Learned_Potions.Add(EquipableItem.ItemList.Jar_ArmorOrbs);
                    }
                    break;

            }

            const int startIndex = -3;
            int itemIndex = itemData.SpriteIndex;

            Game1.playSoundCue("blank098");
            Game1.Particles.Add(new P_GetItem(Game1.player.Position + new Vector3(0.0f, 100f, 0.0f), itemIndex + startIndex, 2));
            Game1.Particles.Add(new GetItemLight(Game1.player.Position));

        }
    }
}
