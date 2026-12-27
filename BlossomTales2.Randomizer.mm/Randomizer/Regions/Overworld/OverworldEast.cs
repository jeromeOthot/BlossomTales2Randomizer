using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace BlossomTales2.Randomizer.mm
{
    public class OverworldEast : Region
    {
        public override bool CanAccess(Inventory inventory) =>
            inventory.CanCutPegs || inventory.HasBoomerang || inventory.HasFlipper
            || inventory.HasBombs && inventory.HasGrappleHook;

        public OverworldEast(World world) : base("Eastern Overworld", world)
        {
            Locations = new List<Location>
            {
                //Caves
                new Location(new LocationId("overworld-20x21-cave.tmx", "Chest_Small", new Vector3(296f, 0f, 224f)),
                    "Bomb Cave Top Left Chest",
                    inventory => inventory.HasBombs,
                    ItemType.GoldCoin),
                new Location(new LocationId("overworld-20x21-cave.tmx", "Chest_Small", new Vector3(424f, 0f, 224f)),
                    "Bomb Cave Top Right Chest",
                    inventory => inventory.HasBombs,
                    ItemType.GoldCoin),
                new Location(new LocationId("overworld-20x21-cave.tmx", "Chest_Small", new Vector3(424f, 0f, 320f)),
                    "Bomb Cave Bottom Left Chest",
                    inventory => inventory.HasBombs,
                    ItemType.GoldCoin),
                new Location(new LocationId("overworld-20x21-cave.tmx", "Chest_Small", new Vector3(296f, 0f, 320f)),
                    "Bomb Cave Bottom Right Chest",
                    inventory => inventory.HasBombs,
                    ItemType.GoldCoin),
                //Note Caves
                new Location(new LocationId("overworld-22x19-cave.tmx", "Chest_Small", new Vector3(992f, 0f, 1648f)),
                    "Note Cave Chest",
                    inventory => inventory.CanOpenNoteDoor,
                    ItemType.HeartQ_1),
                //Long sidequests
                new Location(new LocationId("chipmunkKing.tmx", "chipmunk", Vector3.Zero),
                    "Chipmunk King Reward",
                    inventory => inventory.CanCollectIngredient(EquipableItem.IngredientList.Apple) && (inventory.HasFlipper || inventory.HasBombs || inventory.HasBoomerang) ,
                    ItemType.HeartQ_1,
                    LocationPool.LongFetchQuests),
                //Minigames
                new Location(new LocationId("overworld-21x20-gabby.tmx", "Chest_prize_1", Vector3.Zero),
                    "Treasure Mini-game Prize 1",
                    _ => true,
                    ItemType.HeartQ_1),
                new Location(new LocationId("overworld-21x20-gabby.tmx", "Chest_prize_2", Vector3.Zero),
                    "Treasure Mini-game Prize 2",
                    _ => true,
                    ItemType.Crystal),
                new Location(new LocationId("overworld-21x20-gabby.tmx", "Chest_prize_3", Vector3.Zero),
                    "Treasure Mini-game Prize 3",
                    _ => true,
                    ItemType.Five_Gems),
                //Chests
                new Location(new LocationId("blossom-house5.tmx", "Chest_Small", new Vector3(480f, 0f, 172f)),
                    "Abandoned House Block Chest",
                    inventory => inventory.HasTorch,
                    ItemType.GoldCoin),
                new Location(new LocationId("blossom-house5.tmx", "Chest_Small", new Vector3(660f, 0f, 348f)),
                    "Abandoned House Table Chest",
                    inventory => inventory.HasTorch,
                    ItemType.GoldCoin),
                new Location(new LocationId("overworld-22x20.tmx", "Chest_Small", new Vector3(264f, 0f, 472f)),
                    "Ledge Chest",
                    _ => true,
                    ItemType.GoldCoin),
                //Witches recipes
                new Location(new LocationId("witchHut.tmx", "recipe_1", Vector3.Zero),
                    "Recipe 01",
                    inventory => true,
                    ItemType.RecipeHealth,
                    LocationPool.Witches),
                new Location(new LocationId("witchHut.tmx", "recipe_2", Vector3.Zero),
                    "Recipe 02",
                    inventory => true,
                    ItemType.RecipeHealth,
                    LocationPool.Witches),
                new Location(new LocationId("witchHut.tmx", "recipe_3", Vector3.Zero),
                    "Recipe 03",
                    inventory => true,
                    ItemType.RecipeHealth,
                    LocationPool.Witches),
            };
        }
    }
}
