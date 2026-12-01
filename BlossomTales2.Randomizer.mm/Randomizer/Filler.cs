using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;

namespace BlossomTales2.Randomizer.mm
{
    public class Filler
    {
        private Random _random;

        public Filler(Random random)
        {
            _random = random;
        }

        public bool TryFillWorld(out World world)
        {
            world = new World();
            Inventory assumedInventory = new Inventory(world);
            List<ItemType> progressionPool = new List<ItemType>(ItemPools.CreateProgressionItemsPool());
            List<ItemType> usefulItemsPool = new List<ItemType>(ItemPools.CreateUsefulItemsPool());
            assumedInventory.AddItem(progressionPool);
            assumedInventory.AddItem(usefulItemsPool);

            PlaceKeyPieces(world, assumedInventory);

            if (!AssumedFill(progressionPool, assumedInventory, world, RandomizerSettings.GamePlay.LocationPools))
                return false;

            if (!ForwardFill(usefulItemsPool, world))
                return false;

            FillRemainingLocationsWithCoins(world);
            return true;
        }

        private bool AssumedFill(List<ItemType> itemPool, Inventory assumedInventory, World world, LocationPool locationPoolToFill)
        {
            ShuffleList(itemPool);
            foreach (ItemType itemToPlace in itemPool)
            {
                assumedInventory.RemoveItem(itemToPlace, 1);
                List<Location> locations = world.CollectReachableLocations(assumedInventory, locationPoolToFill);
                ShuffleList(locations);

                Location assignableLocation = locations.Find(loc => loc.Item == ItemType.None);
                if (assignableLocation == null)
                {
                    //Pas trouvé location
                    GameLogger.LogInfo($"Cannot place {itemToPlace}, seed not valid");
                    return false;
                }

                ItemType item = itemToPlace;
                if (itemToPlace == ItemType.Jar_Empty)
                    item = RandomizeBottle();

                assignableLocation.Item = item;
            }

            return true;
        }

        private bool ForwardFill(List<ItemType> itemPool, World world)
        {
            List<Location> locations = world.CollectLocations();
            locations.RemoveAll(l => l.Item != ItemType.None);

            ShuffleList(locations);
            ShuffleList(itemPool);
            foreach (ItemType itemToPlace in itemPool)
            {
                if (locations.Count == 0)
                {
                    //Pas trouvé location
                    GameLogger.LogInfo($"Cannot place {itemToPlace}, seed not valid");
                    return false;
                }
                Location assignableLocation = locations[0];
                ItemType item = itemToPlace;
                if (itemToPlace == ItemType.Jar_Empty)
                    item = RandomizeBottle();

                assignableLocation.Item = item;
                locations.Remove(assignableLocation);
            }

            return true;
        }

        private void FillRemainingLocationsWithCoins(World world)
        {
            List<Location> locations = world.CollectLocations();
            foreach (Location remainingLocation in locations)
            {
                if(remainingLocation.Item == ItemType.None)
                    remainingLocation.Item = ItemType.GoldCoin;
            }
        }

        private void PlaceKeyPieces(World world, Inventory inventory)
        {
            List<Location> locations = world.CollectReachableLocations(inventory, LocationPool.KeyPieces);
            ShuffleList(locations);

            //TODO: Handle key pieces correctly
            LocationId key1Location = new LocationId("morkla-octopus.tmx", "Chest", new Vector3(896f, 0f, 624f));
            LocationId key2Location = new LocationId("temple-genieBoss.tmx", "Chest", new Vector3(832f, 0f, 640f));
            LocationId key3Location = new LocationId("mansion-bossScientist.tmx", "Chest", new Vector3(704f, 0f, 448f));

            List<ItemType> keyPool = new List<ItemType>(ItemPools.CreateKeyRewardsPool());
            ShuffleList(keyPool);

            for (int i = locations.Count - 1; i >= 0; i--)
            {
                if (keyPool.Count == 0)
                    break;

                Location location = locations[i];
                if (location.Item != ItemType.None)
                    continue;

                if (location.Id.Equals(key1Location)
                    || location.Id.Equals(key2Location)
                    || location.Id.Equals(key3Location))
                {
                    location.Item = keyPool[0];
                    keyPool.RemoveAt(0);
                    locations.RemoveAt(i);
                }
            }
        }

        private ItemType RandomizeBottle()
        {
            return (ItemType)_random.Next((int)EquipableItem.ItemList.Jar_Empty, (int)EquipableItem.ItemList.Jar_Sludge + 1);
        }

        public bool ValidateWorld(World world, Spoiler spoilerLog)
        {
            Inventory inventory = new Inventory(world);

            //Validate seed
            int sphere = 0;

            bool hasCollectedItem;
            do
            {
                sphere++;
                spoilerLog.SetSphere(sphere);
                List<ItemType> newItems = world.CollectItems(inventory, spoilerLog);
                hasCollectedItem = newItems.Count > 0;

                foreach (ItemType newItem in newItems)
                    inventory.AddItem(newItem, 1);

                if (world.MinotaurCastle.CanAccessMinotaurBoss(inventory))
                    return true;

            } while (hasCollectedItem);

            return false;
        }

        private void ShuffleList<T>(List<T> list)
        {
            //Fisher-yates shuffle
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _random.Next(0, i+1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
    }
}
