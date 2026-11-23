using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Opsive.UltimateInventorySystem.Core;
using SunnySideUp.Core.ContentDatabase;
using UnityEngine;

namespace WitchGrab
{
    public sealed class CatalogEntry
    {
        public ItemDefinition Definition;
        public string Id, Name, Description, Category;
        public Sprite Icon;
        public bool NameFallback;
    }

    public static class ItemCatalog
    {
        // Reads the complete configured database; never uses inventory or unlock state as a catalog.
        // DLC entitlement and explicit-language projection must be applied before exposing entries.
        public static List<CatalogEntry> ReadConfiguredItems()
        {
            var result = new List<CatalogEntry>();
            if (InventorySystemManager.IsNull) return result;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            int fallbacks = 0;
            var rule = InventoryPredefinedRule.Default;
            foreach (var definition in InventorySystemManager.Instance.Database.ItemDefinitions)
            {
                if (definition == null || Excluded(definition) || !seen.Add(definition.name)) continue;
                string name = Clean(rule.GetItemName(definition));
                bool fallback = String.IsNullOrWhiteSpace(name);
                if (fallback) { name = definition.name; fallbacks++; }
                result.Add(new CatalogEntry {
                    Definition = definition, Id = definition.name, Name = name,
                    Description = Clean(rule.GetItemDescription(definition)),
                    Category = GetCategory(definition),
                    Icon = rule.GetItemIcon(definition), NameFallback = fallback
                });
            }
                        foreach (var group in System.Linq.Enumerable.GroupBy(result, entry => entry.Category))
                Debug.Log("[WitchGrab] Category examples: " + group.Key + " => " + String.Join(" | ", System.Linq.Enumerable.Take(System.Linq.Enumerable.Select(group, entry => entry.Name + " (" + entry.Id + ")"), 12)));
Debug.Log("[WitchGrab] Configured catalog=" + result.Count + "; name fallbacks=" + fallbacks);
            return result;
        }

        private static readonly HashSet<string> WheelTools = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "WitchNet", "WitchPickaxe", "WitchTrowel", "WitchFishingrod", "CatToy"
        };

        private static bool Excluded(ItemDefinition item)
        {
            string baseId = item.name.Split('#')[0];
            string category = item.Category?.name;
            if (String.IsNullOrEmpty(category) || category == "Uncategorized" || category == "UseItemImportant"
                || SaveProgress.Merge(category) == "Quest") return true;
            if (category == "UseItem" && (item.IsUnique || RiskNames.IsStory(item.name)
                || StoryProps.Contains(baseId))) return true;
            if (category == "MoneyPouch")
                return baseId != "MoneyPouch_Random" && baseId != "WitchMoneyPouch_Random";
            return WheelTools.Contains(baseId)
                || baseId.Equals("RewardUseItem_Fatigue", StringComparison.OrdinalIgnoreCase)
                || baseId.Equals("RewardUseItem_Fatigue_New", StringComparison.OrdinalIgnoreCase)
                || baseId.Equals("RewardUseItem_Stamina", StringComparison.OrdinalIgnoreCase)
                || baseId.Equals("RewardUseItem_Stamina_New", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetCategory(ItemDefinition item)
        {
            if (IsRecipe(item)) return "__recipes";
            string category = SaveProgress.Merge(item.Category == null ? "" : item.Category.name);
            if (category == "__brooms" || item.name.StartsWith("Broomstick_", StringComparison.OrdinalIgnoreCase)
                || item.name.Equals("BasicWitchBroomStick", StringComparison.OrdinalIgnoreCase)) return "__brooms";
            if (category == "RandomItemBox") return category;
            return IsFurniture(item) ? "__furniture" : category;
        }

        public static int TerrainOrder(CatalogEntry entry)
        {
            string id = entry.Id;
            int chapter = id.StartsWith("StarSeaCave", StringComparison.Ordinal) ? 2
                : id.StartsWith("Rainbow", StringComparison.Ordinal) ? 1 : 0;
            string category = entry.Definition.Category.name;
            int material = category == "Branch" ? 0 : category == "Mud" ? 1 : 2;
            return chapter * 6 + material * 2 + (id.EndsWith("_Special", StringComparison.Ordinal) ? 1 : 0);
        }

        // These story props are filed under other categories in the game database.
        private static readonly HashSet<string> StoryProps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "TearOfDragon", "DiaryOfBrave", "UnreadableMemo", "InvestigateNotebook_Ghost",
            "Rubrums'sMap", "USE_GreenForestCoreZoneMap", "TanisStatueMap",
            "BradsLetter_Red", "BradsLetter_Blue", "BradsLetter_Yellow",
            "BartenderLetter", "ArinLetter_WeightOfTruth", "KentLetter_WeightOfTruth",
            "VinchRequestLetter", "VinchRequestLetter2"
        };

        private static readonly HashSet<string> ManualBrewing = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "FirecrackerPotion", "FirecrackerPotion_2", "SpotlightPotion",
            "WishPotion", "PolarisPotion", "PolarisPotionUnknown", "ColourfulPotion",
            "NewPrologueSunlightPotion", "RainbowSunlightPotion", "StarSeaCaveSunlightPotion"
        };

        public static bool RequiresManualBrewing(CatalogEntry entry) =>
            ManualBrewing.Contains(entry.Id.Split('#')[0]);

        public static List<CatalogEntry> DistinctBrews(IEnumerable<CatalogEntry> entries)
        {
            // Keep one displayed name in each brew tab, favoring the standard
            // definition over quest or regional variants of the same product.
            return entries.GroupBy(e => e.Name.TrimStart('!', ' '), StringComparer.OrdinalIgnoreCase)
                .Select(group => group.OrderBy(e => e.Id.Contains("#"))
                    .ThenBy(DisplayOnly).ThenBy(e => e.Id, StringComparer.OrdinalIgnoreCase).First())
                .ToList();
        }
        public static bool DisplayOnly(CatalogEntry entry)
        {
            string originalCategory = entry.Definition.Category?.name;
            string baseId = entry.Id.Split('#')[0];
            return RequiresManualBrewing(entry) || RiskNames.IsStory(entry.Id) || StoryProps.Contains(baseId)
                || originalCategory == "Quest" || originalCategory == "QuestItem" || originalCategory == "Puzzle"
                || entry.Id.EndsWith("#Important", StringComparison.OrdinalIgnoreCase);
        }
        private static readonly HashSet<string> FurnitureCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Furniture", "Decoration", "Decorations", "Prop", "PropGift", "DisplayTable",
            "Storage", "StorageL", "StorageM", "StorageS", "StorageXS"
        };

        private static bool IsFurniture(ItemDefinition item)
        {
            string propId;
            return (item.TryGetAttributeValue<string>("PropID", out propId) && !String.IsNullOrWhiteSpace(propId))
                || (item.Category != null && FurnitureCategories.Contains(item.Category.name));
        }

        private static readonly HashSet<string> RecipeCategories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Recipe", "Recipes", "CollectiblesCraftingRecipe"
        };

        private static bool IsRecipe(ItemDefinition item)
        {
            // Brewing formula items are in UseItemImportant and use the Recipe ID suffix.
            string baseId = item.name.Split('#')[0];
            return (item.Category != null && RecipeCategories.Contains(item.Category.name))
                || baseId.EndsWith("Recipe", StringComparison.OrdinalIgnoreCase);
        }

        private static readonly Regex MissingText = new Regex(
            @"\b(?:not found|no translation|missing translation)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex LatinLetter = new Regex("[A-Za-z]");

        public static bool IsMissingLocalization(string text) =>
            !String.IsNullOrWhiteSpace(text) && MissingText.IsMatch(text);

        public static bool HideBrokenLocalization(CatalogEntry entry, string nameKey)
        {
            if (!IsMissingLocalization(entry.Description)) return false;
            return LatinLetter.IsMatch(entry.Name) || entry.NameFallback
                || IsMissingLocalization(entry.Name)
                || String.Equals(entry.Name, nameKey, StringComparison.OrdinalIgnoreCase);
        }
        public static string Clean(string value)
        {
            if (String.IsNullOrEmpty(value)) return "";
            value = Regex.Replace(value, "<[^>]*>", "");
            return Regex.Replace(value.Replace("\r", " ").Replace("\n", " "), @"\s+", " ").Trim();
        }

        public static bool Matches(CatalogEntry entry, string query)
        {
            return String.IsNullOrWhiteSpace(query)
                || entry.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.Id.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
