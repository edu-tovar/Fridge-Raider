using System;
using System.Collections.Generic;
using FridgeRaider.Data;
using FridgeRaider.Shared;
using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>The owner of the house: it perceives, remembers, lets its brain decide, and moves.</summary>
    public sealed class OwnerAgent : MonoBehaviour
    {
        /// <summary>
        /// NightBuilder calls it while the owner is inactive, before Awake: it only keeps references.
        /// </summary>
        /// <param name="target">Only for the vision sensor: the brain never receives it.</param>
        public void Configure(
            IOwnerBrain brain,
            OwnerProfile profile,
            DifficultyProfile difficulty,
            EventBus events,
            IPerceivable target,
            IReadOnlyList<Vector2> route,
            IReadOnlyList<ISearchable> searchables,
            IPathfinder pathfinder)
        {
            throw new NotImplementedException();
        }
    }
}
