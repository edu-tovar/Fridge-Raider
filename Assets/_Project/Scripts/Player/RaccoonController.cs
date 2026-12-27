using System;
using FridgeRaider.Shared;
using UnityEngine;

namespace FridgeRaider.Player
{
    /// <summary>
    /// The raccoon. Traps and objects of the house act on it through these methods. It is on the root of
    /// its prefab, next to its Rigidbody2D, which is dynamic, and its Collider2D, which is not a trigger:
    /// Unity does not report contacts between two solid kinematic bodies, and the owner would never
    /// catch it. Any other collider goes on a child, so that nobody takes it for the body.
    /// </summary>
    public sealed class RaccoonController : MonoBehaviour, IPerceivable
    {
        public Inventory Inventory => throw new NotImplementedException();
        public Vector2 Position => throw new NotImplementedException();
        public bool IsHidden => throw new NotImplementedException();

        /// <summary>
        /// NightBuilder calls it while the raccoon is inactive, before Awake: it only keeps references.
        /// </summary>
        public void Configure(IStatProvider stats, EventBus events)
        {
            throw new NotImplementedException();
        }

        public void Move(Vector2 dir, bool running)
        {
            throw new NotImplementedException();
        }

        /// <summary>Receives whether the interact button is held.</summary>
        public void Interact(bool pressed)
        {
            throw new NotImplementedException();
        }

        public void Sniff()
        {
            throw new NotImplementedException();
        }

        public void SetHidden(bool hidden)
        {
            throw new NotImplementedException();
        }

        public void SetImmobilized(bool immobilized)
        {
            throw new NotImplementedException();
        }

        /// <summary>Loses all the food it carries: it falls and cannot be picked up again.</summary>
        public void DropFood()
        {
            throw new NotImplementedException();
        }

        /// <summary>Adds a decorator to the stats for the rest of the night.</summary>
        public void WrapStats(Func<IStatProvider, StatDecorator> wrap)
        {
            throw new NotImplementedException();
        }
    }
}
