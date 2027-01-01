using System;
using System.Collections.Generic;
using FridgeRaider.Data;
using FridgeRaider.Shared;
using UnityEngine;

namespace FridgeRaider.AI
{
    /// <summary>
    /// The owner of the house: it perceives, remembers, lets its brain decide, and moves. It is on the
    /// root of its prefab. It publishes PlayerCaught when it touches the raccoon, unless it is hidden,
    /// or finds it in a hiding spot. A raccoon that stops hiding while they touch is also caught.
    /// </summary>
    public sealed class OwnerAgent : MonoBehaviour
    {
        /// <summary>
        /// NightBuilder calls it while the owner is inactive, before Awake: it only keeps references.
        /// </summary>
        /// <param name="target">Only for the vision sensor: the brain never receives it.</param>
        /// <param name="route">At least one point. NightBuilder places the owner on the first one.</param>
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
