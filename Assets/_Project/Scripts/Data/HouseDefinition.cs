using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.Data
{
    [CreateAssetMenu(menuName = "Fridge Raider/House", fileName = "House")]
    public sealed class HouseDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, Tooltip("Entries, hiding spots, food spots, trap spots, the owner's route and the obstacles Tilemap. Walls and furniture have their colliders on different objects: only the walls are in the Walls layer.")]
        private GameObject layoutPrefab;
        [SerializeField, Tooltip("Image of the layout for the house map, with the entries numbered from 1 in the same order as in the prefab.")]
        private Sprite mapSprite;
        [SerializeField] private OwnerProfile owner;
        [SerializeField, Tooltip("Prefabs with a Trap component.")]
        private GameObject[] trapTypes = { };
        [SerializeField] private FoodDefinition[] foodTable = { };
        [SerializeField, Min(0), Tooltip("Pieces of food before applying the difficulty.")]
        private int baseFood;
        [SerializeField] private DifficultyCurve difficulty;

        public string DisplayName => displayName;
        public GameObject LayoutPrefab => layoutPrefab;
        public Sprite MapSprite => mapSprite;
        public OwnerProfile Owner => owner;
        public IReadOnlyList<GameObject> TrapTypes => trapTypes;
        public IReadOnlyList<FoodDefinition> FoodTable => foodTable;
        public int BaseFood => baseFood;
        public DifficultyCurve Difficulty => difficulty;
    }
}
