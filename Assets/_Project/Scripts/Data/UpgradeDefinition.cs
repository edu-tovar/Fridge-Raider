using FridgeRaider.Shared;
using UnityEngine;

namespace FridgeRaider.Data
{
    /// <summary>An upgrade sold in the den. Each subclass creates the decorator that applies it.</summary>
    public abstract class UpgradeDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int cost;
        [SerializeField, Min(1)] private int maxLevel = 1;

        public string DisplayName => displayName;
        public int Cost => cost;
        public int MaxLevel => maxLevel;

        /// <summary>Wraps the stats with one level of this upgrade. It is called once per level bought.</summary>
        public abstract StatDecorator Wrap(IStatProvider inner, int level);
    }
}
