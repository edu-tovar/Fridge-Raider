using System.Linq;
using FridgeRaider.Campaign;
using FridgeRaider.Data;
using UnityEditor;
using UnityEngine;

namespace FridgeRaider.Sandbox.LineB
{
    /// <summary>
    /// Checks the rules of the campaign and writes the result to the console. It runs from the menu,
    /// without a scene or Play mode, and creates its own data.
    /// </summary>
    public static class CampaignRulesCheck
    {
        private const int HouseCount = 2;
        private const int EntriesPerHouse = 2;
        private const int Quota = 10;
        private const int UpgradeCost = 3;
        private const int UpgradeMaxLevel = 2;

        private static int failures;

        [MenuItem("Fridge Raider/Check Campaign Rules")]
        public static void Run()
        {
            failures = 0;
            HouseDefinition[] houses = Enumerable.Range(0, HouseCount)
                .Select(_ => ScriptableObject.CreateInstance<HouseDefinition>())
                .ToArray();
            GameConfig config = CreateConfig(houses);
            TestUpgradeDefinition upgrade = CreateUpgrade();

            try
            {
                CheckNewCampaign(config);
                CheckApply(config);
                CheckQuota(config);
                CheckEntriesLeft(config);
                CheckTryBuy(config, upgrade);
            }
            finally
            {
                Object.DestroyImmediate(upgrade);
                Object.DestroyImmediate(config);
                foreach (HouseDefinition house in houses)
                {
                    Object.DestroyImmediate(house);
                }
            }

            if (failures == 0)
            {
                Debug.Log("Campaign rules: all checks passed.");
            }
            else
            {
                Debug.LogError($"Campaign rules: {failures} checks failed.");
            }
        }

        private static void CheckNewCampaign(GameConfig config)
        {
            var played = new CampaignState(config);
            EndNight(played, house: 0, entry: 0, points: 5, escaped: true);
            EndNight(played, house: 1, entry: 0, points: 0, escaped: false);

            var campaign = new CampaignState(config);
            Check("A new campaign has one record per house, in order",
                campaign.Houses.Select(house => house.Def).SequenceEqual(config.Houses));
            Check("A new campaign keeps nothing from the previous one",
                campaign.StashedPoints == 0
                && campaign.UpgradeLevels.Count == 0
                && campaign.Houses.All(house => house.Visits == 0 && !house.IsClosed));
        }

        private static void CheckApply(GameConfig config)
        {
            var campaign = new CampaignState(config);
            HouseRecord house = campaign.Houses[0];

            EndNight(campaign, house: 0, entry: 1, points: 4, escaped: true);
            Check("Apply() adds the points", campaign.StashedPoints == 4);
            Check("Apply() uses up only the entry of that night",
                house.UsedEntries[1] && !house.UsedEntries[0] && campaign.Houses[1].Visits == 0);
            Check("Apply() leaves the house open if the raccoon escaped", !house.IsClosed);

            EndNight(campaign, house: 0, entry: 0, points: 0, escaped: false);
            Check("Apply() closes the house if the raccoon did not escape", house.IsClosed);
            Check("Losing a night does not take away the points of the previous ones", campaign.StashedPoints == 4);
        }

        private static void CheckQuota(GameConfig config)
        {
            var campaign = new CampaignState(config);

            EndNight(campaign, house: 0, entry: 0, points: Quota - 1, escaped: true);
            Check("The quota is not met one point below it", !campaign.IsQuotaMet());

            EndNight(campaign, house: 0, entry: 1, points: 1, escaped: true);
            Check("The quota is met when it is reached exactly", campaign.IsQuotaMet());
        }

        private static void CheckEntriesLeft(GameConfig config)
        {
            var campaign = new CampaignState(config);
            Check("A new campaign has entries left", campaign.HasAnyEntryLeft());

            EndNight(campaign, house: 0, entry: 0, points: 0, escaped: false);
            Check("There are entries left while another house is open", campaign.HasAnyEntryLeft());

            EndNight(campaign, house: 1, entry: 0, points: 0, escaped: true);
            Check("An open house with one entry left still counts", campaign.HasAnyEntryLeft());

            EndNight(campaign, house: 1, entry: 1, points: 0, escaped: true);
            Check("The unused entry of a closed house does not count",
                !campaign.Houses[0].UsedEntries[1] && !campaign.HasAnyEntryLeft());
        }

        private static void CheckTryBuy(GameConfig config, UpgradeDefinition upgrade)
        {
            var campaign = new CampaignState(config);

            EndNight(campaign, house: 0, entry: 0, points: UpgradeCost - 1, escaped: true);
            Check("TryBuy() refuses without enough points and changes nothing",
                !campaign.TryBuy(upgrade)
                && campaign.StashedPoints == UpgradeCost - 1
                && !campaign.UpgradeLevels.ContainsKey(upgrade));

            EndNight(campaign, house: 0, entry: 1, points: 1, escaped: true);
            Check("TryBuy() accepts the exact cost and takes the points",
                campaign.TryBuy(upgrade)
                && campaign.StashedPoints == 0
                && campaign.UpgradeLevels[upgrade] == 1);

            EndNight(campaign, house: 1, entry: 0, points: Quota, escaped: true);
            Check("The quota is met before buying", campaign.IsQuotaMet());
            Check("TryBuy() sells one level at a time up to the maximum",
                campaign.TryBuy(upgrade) && campaign.UpgradeLevels[upgrade] == UpgradeMaxLevel);
            Check("Buying takes points away from the quota", !campaign.IsQuotaMet());
            Check("TryBuy() refuses above the maximum level, even with enough points",
                campaign.StashedPoints >= UpgradeCost
                && !campaign.TryBuy(upgrade)
                && campaign.StashedPoints == Quota - UpgradeCost
                && campaign.UpgradeLevels[upgrade] == UpgradeMaxLevel);
        }

        private static void EndNight(CampaignState campaign, int house, int entry, int points, bool escaped)
        {
            campaign.Apply(new NightResult(campaign.Houses[house], entry, points, escaped));
        }

        private static void Check(string rule, bool isMet)
        {
            if (isMet)
            {
                Debug.Log($"OK: {rule}");
            }
            else
            {
                failures++;
                Debug.LogError($"FAILED: {rule}");
            }
        }

        private static GameConfig CreateConfig(HouseDefinition[] houses)
        {
            GameConfig config = ScriptableObject.CreateInstance<GameConfig>();
            var fields = new SerializedObject(config);
            fields.FindProperty("entriesPerHouse").intValue = EntriesPerHouse;
            fields.FindProperty("quotaPoints").intValue = Quota;

            SerializedProperty list = fields.FindProperty("houses");
            list.arraySize = houses.Length;
            for (int i = 0; i < houses.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = houses[i];
            }

            fields.ApplyModifiedPropertiesWithoutUndo();
            return config;
        }

        private static TestUpgradeDefinition CreateUpgrade()
        {
            TestUpgradeDefinition upgrade = ScriptableObject.CreateInstance<TestUpgradeDefinition>();
            var fields = new SerializedObject(upgrade);
            fields.FindProperty("cost").intValue = UpgradeCost;
            fields.FindProperty("maxLevel").intValue = UpgradeMaxLevel;
            fields.ApplyModifiedPropertiesWithoutUndo();
            return upgrade;
        }
    }
}
