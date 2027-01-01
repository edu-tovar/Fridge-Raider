namespace FridgeRaider.Core
{
    /// <summary>The game has moved to another screen. Each view shows its panel only in its own state.</summary>
    public readonly struct StateChanged
    {
        public StateChanged(IGameState current)
        {
            Current = current;
        }

        public IGameState Current { get; }
    }
}
