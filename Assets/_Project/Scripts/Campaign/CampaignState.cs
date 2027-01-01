using System.Collections.Generic;
using System.Linq;
using FridgeRaider.Data;

namespace FridgeRaider.Campaign
{
    /// <summary>
    /// A campaign in progress. Each one starts as a new object created from the GameConfig, so nothing
    /// is left over from the previous one.
    /// </summary>
    public sealed class CampaignState
    {
        private readonly List<HouseRecord> houses;
        private readonly Dictionary<UpgradeDefinition, int> upgradeLevels = new Dictionary<UpgradeDefinition, int>();

        public CampaignState(GameConfig config)
        {
            QuotaPoints = config.QuotaPoints;
            houses = config.Houses
                .Select(house => new HouseRecord(house, config.EntriesPerHouse))
                .ToList();
        }

        /// <summary>Points in the den. They count towards the quota and also pay for the upgrades.</summary>
        public int StashedPoints { get; private set; }

        public int QuotaPoints { get; }
        public IReadOnlyList<HouseRecord> Houses => houses;

        /// <summary>Levels bought of each upgrade. Those never bought are not in it.</summary>
        public IReadOnlyDictionary<UpgradeDefinition, int> UpgradeLevels => upgradeLevels;

        public bool IsQuotaMet()
        {
            return StashedPoints >= QuotaPoints;
        }

        /// <summary>Whether there is a house left to go to. Entries of closed houses do not count.</summary>
        public bool HasAnyEntryLeft()
        {
            return houses.Any(house => house.CanEnter());
        }

        /// <summary>Adds up the result of a night. It is called once per night.</summary>
        public void Apply(NightResult result)
        {
            StashedPoints += result.Points;
            result.House.EndVisit(result.Entry, result.Escaped);
        }

        /// <summary>Buys one level of the upgrade, if it is not at its maximum and there are enough points.</summary>
        public bool TryBuy(UpgradeDefinition upgrade)
        {
            upgradeLevels.TryGetValue(upgrade, out int level);
            if (level >= upgrade.MaxLevel || StashedPoints < upgrade.Cost)
            {
                return false;
            }

            StashedPoints -= upgrade.Cost;
            upgradeLevels[upgrade] = level + 1;
            return true;
        }
    }
}
