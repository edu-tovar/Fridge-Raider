using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.AI
{
    public interface IPathfinder
    {
        /// <summary>
        /// Returns the points to walk through from a to b, or an empty list if there is no way. If b is
        /// inside an obstacle, such as a wardrobe, it leads to the nearest free cell.
        /// </summary>
        List<Vector2> FindPath(Vector2 a, Vector2 b);
    }
}
