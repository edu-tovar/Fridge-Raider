namespace FridgeRaider.Campaign
{
    /// <summary>The night is over. NightController publishes it once per night.</summary>
    public readonly struct NightEnded
    {
        public NightEnded(NightResult result)
        {
            Result = result;
        }

        public NightResult Result { get; }
    }
}
