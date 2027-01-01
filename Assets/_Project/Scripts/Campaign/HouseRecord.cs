using System.Linq;
using FridgeRaider.Data;

namespace FridgeRaider.Campaign
{
    /// <summary>What has happened to a house during the campaign.</summary>
    public sealed class HouseRecord
    {
        public HouseRecord(HouseDefinition def, int entryCount)
        {
            Def = def;
            UsedEntries = new bool[entryCount];
        }

        public HouseDefinition Def { get; }
        public bool[] UsedEntries { get; }

        /// <summary>Derived from the used entries, so that the two can never disagree.</summary>
        public int Visits => UsedEntries.Count(used => used);

        /// <summary>True once the raccoon has been caught, or surprised by dawn, in this house.</summary>
        public bool IsClosed { get; private set; }

        /// <summary>Whether the house is open and has an entry left.</summary>
        public bool CanEnter()
        {
            return !IsClosed && Visits < UsedEntries.Length;
        }

        /// <summary>
        /// Uses up the entry and, if the raccoon did not escape, closes the house. CampaignState calls it
        /// when it applies the result of the night; NightController does not.
        /// </summary>
        public void EndVisit(int entry, bool escaped)
        {
            UsedEntries[entry] = true;

            if (!escaped)
            {
                IsClosed = true;
            }
        }
    }
}
