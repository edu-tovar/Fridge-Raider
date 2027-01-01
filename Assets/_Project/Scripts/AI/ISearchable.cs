using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>A hiding spot the owner can search when next to it.</summary>
    public interface ISearchable
    {
        /// <summary>
        /// Centre of the hiding spot. Its cell touches a free one, so the owner can stand next to it.
        /// </summary>
        Vector2 Position { get; }

        /// <summary>
        /// Returns whether the raccoon was inside. It only answers: OwnerAgent publishes PlayerCaught.
        /// </summary>
        bool Search();
    }
}
