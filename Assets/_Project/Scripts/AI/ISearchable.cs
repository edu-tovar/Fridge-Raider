using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>A hiding spot the owner can search when next to it.</summary>
    public interface ISearchable
    {
        Vector2 Position { get; }

        /// <summary>
        /// Returns whether the raccoon was inside. It only answers: OwnerAgent publishes PlayerCaught.
        /// </summary>
        bool Search();
    }
}
