using System;
using System.Collections.Generic;
using FridgeRaider.Campaign;
using FridgeRaider.Data;
using UnityEngine;

namespace FridgeRaider.Night
{
    /// <summary>
    /// Runs the night. It is on the root of everything NightBuilder creates, so destroying its
    /// GameObject destroys the whole night. The first ending counts and the others are ignored.
    /// </summary>
    public sealed class NightController : MonoBehaviour
    {
        /// <summary>Null until the night ends.</summary>
        public NightResult Result => throw new NotImplementedException();

        /// <summary>Leaves food at the entry. It only counts if the raccoon escapes.</summary>
        public void Deposit(IReadOnlyList<FoodDefinition> foods)
        {
            throw new NotImplementedException();
        }

        public void OnPlayerExited()
        {
            throw new NotImplementedException();
        }
    }
}
