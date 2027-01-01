using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>What a brain wants the owner to do. With every field empty, the owner stands still.</summary>
    public readonly struct OwnerCommand
    {
        public OwnerCommand(Vector2? moveTo = null, Vector2? steer = null, ISearchable search = null)
        {
            MoveTo = moveTo;
            Steer = steer;
            Search = search;
        }

        /// <summary>Destination to reach with the pathfinder.</summary>
        public Vector2? MoveTo { get; }

        /// <summary>Direction to walk in, without the pathfinder.</summary>
        public Vector2? Steer { get; }

        /// <summary>Hiding spot to search, or null. It only works if the owner is next to it.</summary>
        public ISearchable Search { get; }
    }
}
