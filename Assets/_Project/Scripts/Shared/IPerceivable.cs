using UnityEngine;

namespace FridgeRaider.Shared
{
    /// <summary>What an owner can perceive. It lets AI see the raccoon without depending on Player.</summary>
    public interface IPerceivable
    {
        Vector2 Position { get; }

        /// <summary>True while inside a hiding spot: vision ignores it.</summary>
        bool IsHidden { get; }
    }
}
