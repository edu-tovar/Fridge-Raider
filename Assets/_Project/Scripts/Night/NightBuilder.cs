using System;
using System.Collections.Generic;
using FridgeRaider.Campaign;
using FridgeRaider.Data;
using FridgeRaider.Shared;

namespace FridgeRaider.Night
{
    /// <summary>
    /// Sets up a night step by step. Everything is created under an inactive root that is activated at
    /// the end, so each object has its dependencies before its Awake and OnEnable.
    /// </summary>
    public sealed class NightBuilder
    {
        public NightBuilder(GameConfig config, EventBus events)
        {
            throw new NotImplementedException();
        }

        public NightBuilder WithHouse(HouseRecord house)
        {
            throw new NotImplementedException();
        }

        /// <param name="entry">Index of the entry in HouseRecord.UsedEntries.</param>
        public NightBuilder WithEntry(int entry)
        {
            throw new NotImplementedException();
        }

        /// <param name="levels">Levels bought of each upgrade.</param>
        public NightBuilder WithUpgrades(IReadOnlyDictionary<UpgradeDefinition, int> levels)
        {
            throw new NotImplementedException();
        }

        public NightController Build()
        {
            throw new NotImplementedException();
        }
    }
}
