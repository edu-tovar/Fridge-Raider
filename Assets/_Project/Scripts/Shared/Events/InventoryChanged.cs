namespace FridgeRaider.Shared
{
    /// <summary>The raccoon carries a different number of pieces of food.</summary>
    public readonly struct InventoryChanged
    {
        public InventoryChanged(int count, int capacity)
        {
            Count = count;
            Capacity = capacity;
        }

        public int Count { get; }
        public int Capacity { get; }
    }
}
