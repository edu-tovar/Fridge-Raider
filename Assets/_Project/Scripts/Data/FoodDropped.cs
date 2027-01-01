using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.Data
{
    /// <summary>The raccoon has lost all the food it was carrying.</summary>
    public readonly struct FoodDropped
    {
        public FoodDropped(IReadOnlyList<FoodDefinition> foods, Vector2 position)
        {
            Foods = foods;
            Position = position;
        }

        public IReadOnlyList<FoodDefinition> Foods { get; }
        public Vector2 Position { get; }
    }
}
