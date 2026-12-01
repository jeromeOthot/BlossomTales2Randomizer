using System;
using System.Collections.Generic;
using System.Text;

namespace BlossomTales2.Randomizer.mm
{
    public abstract class Region
    {
        public string Name { get; private set; }
        public List<Location> Locations { get; set; } = new List<Location>();
        public abstract bool CanAccess(Inventory inventory);
        public virtual int Locks => 0;

        protected World World { get ; private set; }

        public Region(string name, World world)
        {
            Name = name;
            World = world;
        }


        public List<ItemType> CollectItems(Inventory inventory, Spoiler spoilerLog)
        {
            List<ItemType> newItems = new List<ItemType>();

            if (!CanAccess(inventory))
                return newItems;

            foreach (Location location in Locations)
            {
                if (!location.CanAccess(inventory) || location.HasCollectedItem)
                    continue;

                newItems.Add(location.Item);
                spoilerLog.AddLocationToPlaythrough(this, location);
                location.HasCollectedItem = true;
            }

            return newItems;
        }

        public void CollectLocations(List<Location> locations)
        {
            locations.AddRange(Locations);
        }

        public void CollectReachableLocations(List<Location> locations, Inventory inventory, LocationPool locationPoolMask)
        {
            foreach (Location location in Locations)
            {
                if(locationPoolMask.HasFlag(location.LocationPool) && location.CanAccess(inventory))
                    locations.Add(location);
            }
        }
    }
}
