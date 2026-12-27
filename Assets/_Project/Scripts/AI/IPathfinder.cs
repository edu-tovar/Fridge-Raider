using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.AI
{
    public interface IPathfinder
    {
        /// <summary>Returns the points to walk through from a to b, or an empty list if there is no way.</summary>
        List<Vector2> FindPath(Vector2 a, Vector2 b);
    }
}
