using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.AI
{
    public interface IPathfinder
    {
        /// <summary>
        /// Returns the points to walk through from a to b. If b is inside an obstacle, such as a
        /// wardrobe, it leads to the nearest free cell that can be reached. The list is empty if there
        /// is nowhere to go.
        /// </summary>
        List<Vector2> FindPath(Vector2 a, Vector2 b);
    }
}
