using System;
using System.Collections.Generic;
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
                if (definition == null || !seen.Add(definition.name)) continue;
                string name = Clean(rule.GetItemName(definition));
                bool fallback = String.IsNullOrWhiteSpace(name);
                if (fallback) { name = definition.name; fallbacks++; }
                result.Add(new CatalogEntry {
                    Definition = definition, Id = definition.name, Name = name,
                    Description = Clean(rule.GetItemDescription(definition)),
                    Category = IsRecipe(definition) ? "__recipes" : IsFurniture(definition) ? "__furniture" : definition.Category == null ? "" : definition.Category.name,
                    Icon = rule.GetItemIcon(definition), NameFallback = fallback
                });
            }
                        foreach (var group in System.Linq.Enumerable.GroupBy(result, entry => entry.Category))
                Debug.Log("[WitchGrab] Category examples: " + group.Key + " => " + String.Join(" | ", System.Linq.Enumerable.Take(System.Linq.Enumerable.Select(group, entry => entry.Name + " (" + entry.Id + ")"), 12)));
Debug.Log("[WitchGrab] Configured catalog=" + result.Count + "; name fallbacks=" + fallbacks);
            return result;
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




