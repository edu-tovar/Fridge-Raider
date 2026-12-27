namespace FridgeRaider.Campaign
{
    /// <summary>How a night ended.</summary>
    public sealed class NightResult
    {
        public NightResult(HouseRecord house, int entry, int points, bool escaped)
        {
            House = house;
            Entry = entry;
            Points = points;
            Escaped = escaped;
        }

        public HouseRecord House { get; }
        public int Entry { get; }

        /// <summary>Points taken to the den: zero if the raccoon did not escape.</summary>
        public int Points { get; }

        /// <summary>Whether the raccoon left before dawn without being caught.</summary>
        public bool Escaped { get; }
    }
}
