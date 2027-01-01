using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>
    /// All a brain can use to decide. It never includes the raccoon's real position or the time left
    /// until dawn.
    /// </summary>
    public readonly struct OwnerContext
    {
        public OwnerContext(
            PerceptionMemory memory,
            Vector2 position,
            IReadOnlyList<Vector2> route,
            IReadOnlyList<ISearchable> searchables)
        {
            Memory = memory;
            Position = position;
            Route = route;
            Searchables = searchables;
        }

        public PerceptionMemory Memory { get; }

        /// <summary>Where the owner is.</summary>
        public Vector2 Position { get; }

        public IReadOnlyList<Vector2> Route { get; }
        public IReadOnlyList<ISearchable> Searchables { get; }
    }
}
