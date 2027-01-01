using System.Collections.Generic;
using UnityEngine;

namespace FridgeRaider.Data
{
    /// <summary>Starting values of a campaign and base stats of the raccoon.</summary>
    [CreateAssetMenu(menuName = "Fridge Raider/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Campaign")]
        [SerializeField] private HouseDefinition[] houses = { };
        [SerializeField, Min(1)] private int entriesPerHouse = 1;
        [SerializeField, Min(0)] private int quotaPoints;
        [SerializeField] private UpgradeDefinition[] upgrades = { };

        [Header("Night")]
        [SerializeField, Min(0f), Tooltip("Seconds until dawn.")]
        private float nightDuration;

        [Header("Raccoon")]
        [SerializeField, Tooltip("Prefab with the RaccoonController, its dynamic Rigidbody2D and its solid Collider2D on its root.")]
        private GameObject raccoonPrefab;
        [SerializeField, Min(0f)] private float baseSpeed;
        [SerializeField, Min(0), Tooltip("Pieces of food, not points.")]
        private int baseCapacity;
        [SerializeField, Min(0f), Tooltip("Seconds between two sniffs.")]
        private float baseSniffCooldown;
        [SerializeField, Min(0f)] private float baseSniffRadius;

        public IReadOnlyList<HouseDefinition> Houses => houses;
        public int EntriesPerHouse => entriesPerHouse;
        public int QuotaPoints => quotaPoints;
        public IReadOnlyList<UpgradeDefinition> Upgrades => upgrades;
        public float NightDuration => nightDuration;
        public GameObject RaccoonPrefab => raccoonPrefab;
        public float BaseSpeed => baseSpeed;
        public int BaseCapacity => baseCapacity;
        public float BaseSniffCooldown => baseSniffCooldown;
        public float BaseSniffRadius => baseSniffRadius;
    }
}
