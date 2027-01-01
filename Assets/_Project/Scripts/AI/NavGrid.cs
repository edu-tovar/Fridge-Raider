using System;
using UnityEngine.Tilemaps;

namespace FridgeRaider.AI
{
    /// <summary>
    /// Grid of walkable cells of a house. NightBuilder creates it while the night is inactive, when a
    /// Tilemap cannot convert between cells and positions, so the constructor only keeps the reference:
    /// the grid is read the first time it is used.
    /// </summary>
    public sealed class NavGrid
    {
        /// <param name="obstacles">Tilemap whose tiles, walls and furniture, cannot be walked through.</param>
        public NavGrid(Tilemap obstacles)
        {
            throw new NotImplementedException();
        }
    }
}
