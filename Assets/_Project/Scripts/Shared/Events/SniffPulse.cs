using UnityEngine;

namespace FridgeRaider.Shared
{
    /// <summary>The raccoon has sniffed: food within Radius shows its scent trail.</summary>
    public readonly struct SniffPulse
    {
        public SniffPulse(Vector2 position, float radius, bool showsCategory)
        {
            Position = position;
            Radius = radius;
            ShowsCategory = showsCategory;
        }

        public Vector2 Position { get; }
        public float Radius { get; }
        public bool ShowsCategory { get; }
    }
}
