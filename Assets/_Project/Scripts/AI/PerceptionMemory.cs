using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>
    /// Everything the owner knows about the raccoon. Only the sensors write in it. The times are
    /// negative infinity until something is seen or heard for the first time.
    /// </summary>
    public sealed class PerceptionMemory
    {
        public Vector2 LastSeenPos { get; internal set; }
        public float LastSeenTime { get; internal set; } = float.NegativeInfinity;
        public Vector2 LastNoisePos { get; internal set; }
        public float LastNoiseTime { get; internal set; } = float.NegativeInfinity;
        public bool TargetVisible { get; internal set; }
    }
}
