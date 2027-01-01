using System;
using System.Collections.Generic;
using FridgeRaider.Data;

namespace FridgeRaider.Player
{
    /// <summary>The food the raccoon carries. It publishes InventoryChanged.</summary>
    public sealed class Inventory
    {
        public bool IsEmpty => throw new NotImplementedException();

        /// <summary>Returns false, and leaves the food where it was, if there is no room for it.</summary>
        public bool TryAdd(FoodDefinition food)
        {
            throw new NotImplementedException();
        }

        /// <summary>Empties the inventory and returns what was in it.</summary>
        public List<FoodDefinition> TakeAll()
        {
            throw new NotImplementedException();
        }
    }
}
