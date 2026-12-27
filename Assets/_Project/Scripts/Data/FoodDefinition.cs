using UnityEngine;

namespace FridgeRaider.Data
{
    [CreateAssetMenu(menuName = "Fridge Raider/Food", fileName = "Food")]
    public sealed class FoodDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite sprite;
        [SerializeField, Min(0)] private int points;
        [SerializeField] private FoodRarity rarity;

        public string DisplayName => displayName;
        public Sprite Sprite => sprite;
        public int Points => points;
        public FoodRarity Rarity => rarity;
    }
}
