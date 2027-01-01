namespace FridgeRaider.Shared
{
    /// <summary>The time left until dawn has changed.</summary>
    public readonly struct NightTimeChanged
    {
        public NightTimeChanged(float secondsLeft)
        {
            SecondsLeft = secondsLeft;
        }

        public float SecondsLeft { get; }
    }
}
