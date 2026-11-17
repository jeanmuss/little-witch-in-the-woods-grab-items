using System;
using System.Collections.Generic;
using System.Linq;
using SunnySideUp.Core.ContentDatabase;
using SunnySideUp.Core.ContentDatabase.Localization;
using UnityEngine.Localization;

namespace WitchGrab
{
    public sealed class Gifts
    {
        public readonly Dictionary<string, List<string>> Recipients = new Dictionary<string, List<string>>();
        public readonly Dictionary<string, List<string>> CatFish = new Dictionary<string, List<string>>();
        public string Error;

        public void Read(List<CatalogEntry> catalog, Locale locale)
        {
            Recipients.Clear();
            CatFish.Clear();
            var errors = new List<string>();
            try
            {
                var table = ContentDatabaseHandler.GetTable<NPCPresentTableAsset>();
                AddRecipients(catalog, table, table.GetCharacterIDs(),
                    id => LocalizedName(StringTableResources.GetActorName(id, locale), id, "People_"), Recipients);
            }
            catch (Exception ex)
            {
                errors.Add("NPC: " + ex.Message);
                UnityEngine.Debug.LogException(ex);
            }

            try
            {
                var table = ContentDatabaseHandler.GetTable<CatPresentTableAsset>();
                var cats = ContentDatabaseHandler.GetTable<CatDataTable>();
                var ids = table.GetCharacterIDs().Concat(cats.CatDataList.Select(cat => cat.Name)).Distinct();
                AddRecipients(catalog, table, ids,
                    id => LocalizedName(StringTableResources.GetCatName(id, locale), id, id + "_Name"), CatFish, true);
            }
            catch (Exception ex)
            {
                errors.Add("Cat: " + ex.Message);
                UnityEngine.Debug.LogException(ex);
            }
            Error = errors.Count == 0 ? null : String.Join(" | ", errors);
        }

        private void AddRecipients(List<CatalogEntry> catalog, PresentTableAssetBase table,
            IEnumerable<string> ids, Func<string, string> resolveName, Dictionary<string, List<string>> destination, bool fishOnly = false)
        {
            foreach (var id in ids)
            {
                if (String.IsNullOrWhiteSpace(id)) continue;
                var data = table.GetPresentData(id);
                var name = resolveName(id);
                foreach (var entry in catalog)
                {
                    if (fishOnly && entry.Category != "Fish") continue;
                    var item = entry.Definition.DefaultItem;
                    if (item == null || data.ItemFilter.IsMatch(item)) continue;
                    if (!data.TryGetItemPresentRank(entry.Definition, out var rank) || rank != PresentRank.Love) continue;
                    if (!destination.TryGetValue(entry.Id, out var people))
                        destination[entry.Id] = people = new List<string>();
                    if (!people.Contains(name)) people.Add(name);
                }
            }
        }

        private static string LocalizedName(string name, string id, string missingKey)
        {
            return String.IsNullOrWhiteSpace(name) || name.Contains("No translation") || name.Contains(missingKey)
                ? id : ItemCatalog.Clean(name);
        }
    }
}

