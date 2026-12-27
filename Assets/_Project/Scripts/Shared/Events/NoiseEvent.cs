using UnityEngine;

namespace FridgeRaider.Shared
{
    /// <summary>Something made a noise. An owner hears it within Radius times its hearing factor.</summary>
    public readonly struct NoiseEvent
    {
        public NoiseEvent(Vector2 position, float radius)
        {
            Position = position;
            Radius = radius;
        }

        public Vector2 Position { get; }
        public float Radius { get; }
    }
}
