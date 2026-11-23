using Opsive.UltimateInventorySystem.Exchange;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SunnySideUp;
using SunnySideUp.Cat;
using Opsive.UltimateInventorySystem.Core;
using SunnySideUp.Friendship;
using SunnySideUp.Core.ContentDatabase;

namespace WitchGrab
{
    internal static class SaveProgress
    {
        private static readonly string[] Categories = {
            "", "__current_tasks", "__gifts", "Bait", "Fish", "__terrain", "Candy", "Potion",
            "Raw", "RawSellable", "Ingredient", "IngredientSellable",
            "Constellation", "ConstellationCore", "Quest"
        };

        public static int Order(string id)
        {
            int index = Array.IndexOf(Categories, id);
            if (index >= 0) return index;
            if (id == "__furniture") return Categories.Length + 2;
            if (id == "Book") return Categories.Length + 3;
            if (id == "RandomItemBox") return Categories.Length + 4;
            if (id == "__recipes") return Categories.Length + 5;
            return Categories.Length;
        }

        public static string SortName(string id) => id == "__repair" ? "UseItemImportant~" : id;

        public static string Merge(string id)
        {
            if (id == "DrinkPotion" || id == "SpecialPotion" || id == "ThrowPotion") return "Potion";
            if (id == "Branch" || id == "Mud" || id == "Rock") return "__terrain";
            if (id == "Books") return "Book";
            if (id == "BalancedBroomstick" || id == "DurableBroomstick" || id == "SpeedyBroomstick" || id == "UniqueBroomstick") return "__brooms";
            if (id == "QuestItem" || id == "Puzzle") return "Quest";
            if (id == "EffectFood") return "Food";
            if (id == "ReformItem" || id == "UseRepairItem") return "__repair";
            return id;
        }

        public static List<string> Read(bool english)
        {
            string T(string zh, string en) => english ? en : zh;
            var rows = new List<string>();
            var friendships = FriendshipHandler.GetAllCharacterData().ToArray();
            foreach (var kind in new[] { "NPC", "Cat" })
            {
                int maxMilestone = kind == "NPC" ? 3 : 4;
                for (int milestone = 1; milestone <= maxMilestone; milestone++)
                {
                    float best = 0;
                    foreach (var pair in friendships.Where(p => p.data.Type.ToString() == kind))
                    {
                        int level = pair.data.Level;
                        if (kind == "Cat")
                        {
                            var cat = CatDataManager.GetCatData(pair.characterID);
                            if (cat == null || !cat.IsUnlocked) continue;
                            if (cat.IsMaxLevel && level >= 2)
                            {
                                best = Mathf.Max(best, Mathf.Clamp01((float)(level + 1) / milestone));
                                continue;
                            }
                        }
                        float fraction = 0;
                        if (level < milestone && FriendshipHandler.TryGetFriendshipTable(pair.characterID, out var table)
                            && level < table.MaxLevel)
                        {
                            int goal = table.GetPointsToNextLevel(pair.characterID, level);
                            if (goal > 0) fraction = Mathf.Clamp01((float)pair.data.Point / goal);
                            if (level + 1 == milestone && fraction >= 1) fraction = 0.99f;
                        }
                        best = Mathf.Max(best, Mathf.Clamp01((level + fraction) / milestone));
                    }
                    rows.Add($"{(kind == "NPC" ? T("村民好感", "Villager friendship") : T("猫咪好感", "Cat friendship"))} {milestone} · {Math.Floor(best * 100)}%");
                }
            }

            var entries = Encyclopedia.GetEnumerable().Select(e => (e.data.Type, page: (IEncyclopediaContentModelSchema)e.data))
                .Where(e => e.Type == Encyclopedia.DataType.Creature || e.Type == Encyclopedia.DataType.Candy || e.Type == Encyclopedia.DataType.Potion);
            foreach (var group in entries.GroupBy(e => e.page.ThemeType))
            {
                string region = group.Key.ToString() == "GreenForest" ? T("绿森", "Green Forest")
                    : group.Key.ToString() == "RainbowForest" ? T("云谷", "Cloud Valley")
                    : group.Key.ToString() == "StarSeaCave" ? T("群星洞窟", "Starlit Cave") : null;
                if (region == null) continue;
                rows.Add($"{region} · {T("图鉴解锁", "Encyclopedia pages")} {group.Count(e => e.page.IsUnlocked)} / {group.Count()}");
                foreach (var type in group.GroupBy(e => e.Type))
                {
                    string name = type.Key == Encyclopedia.DataType.Creature ? T("生物", "Creatures")
                        : type.Key == Encyclopedia.DataType.Potion ? T("魔药", "Potions") : T("糖果", "Candy");
                    rows.Add($"{region} · {name} S  {type.Count(e => e.page.IsUnlocked && e.page.TotalRank > 0 && e.page.CurrentRank >= e.page.TotalRank)} / {type.Count()}");
                }
            }
            var maps = ContentDatabaseHandler.GetTable<MiniMapDataTableAsset>();
            foreach (var region in new[] { "GreenForest", "RainbowForest", "StarSeaCave" })
            {
                var keys = maps.Keys.Where(k => k.StartsWith(region + "_", StringComparison.Ordinal)).ToArray();
                var title = region == "GreenForest" ? T("绿森", "Green Forest")
                    : region == "RainbowForest" ? T("云谷", "Cloud Valley") : T("群星洞窟", "Starlit Cave");
                rows.Add($"{title} · {T("地图", "Maps")} {keys.Count(SunnySideUp.Core.MiniMap.MiniMapDataHandler.IsUnlocked)} / {keys.Length}");
            }
            var wallet = InventoryUtility.PlayerCurrencyOwner;
            if (wallet != null)
            {
                foreach (var currency in new[] { "Money", "WitchMoney" })
                {
                    var asset = InventorySystemManager.GetCurrency(currency);
                    if (asset == null) continue;
                    int amount = wallet.CurrencyAmount.GetAmountOf(asset);
                    string title = currency == "Money" ? T("金币", "Gold") : T("月亮币", "Luna coins");
                    foreach (int goal in new[] { 5000, 10000 }) rows.Add($"{title} · {amount} / {goal}");
                }
            }
            ReadSteam(rows, english);
            return rows;
        }

        private static void ReadSteam(List<string> rows, bool english)
        {
            string T(string zh, string en) => english ? en : zh;
            rows.Add(T("Steam 账户累计 · 跨存档", "Steam account totals · Across saves"));
            var counters = new[] {
                (T("稀有生物", "Rare creatures"), "STAT_UNIQUE_CREATURE_COLLECT_COUNT", "ACH_COLLECT_UNIQUE_CREATURE_"),
                (T("女巫车站", "Witch stations"), "STAT_WITCHSTATION_USAGE_COUNT", "ACH_USE_WITCHSTATION_"),
                (T("糖果交付", "Candy deliveries"), "STAT_CANDY_DELIVERY_COUNT", "ACH_COMPLETE_CANDY_DELIVERY_"),
                (T("利托", "Ritorings"), "STAT_RITORING_COLLECT_COUNT", "ACH_COLLECT_RITORING_")
            };
            try
            {
                foreach (var (title, stat, achievement) in counters)
                {
                    if (!Steamworks.SteamUserStats.GetStat(stat, out int count))
                    {
                        rows.Add(title + " · " + T("Steam 数据暂不可读", "Steam data unavailable"));
                        continue;
                    }
                    foreach (int goal in new[] { 1, 10, 50, 100 })
                    {
                        bool known = Steamworks.SteamUserStats.GetAchievement(achievement + goal, out bool unlocked);
                        string state = !known ? "" : unlocked ? T(" · 已解锁", " · Unlocked") : T(" · 未解锁", " · Locked");
                        rows.Add($"{title} · {count} / {goal}{state}");
                    }
                }
            }
            catch (Exception ex)
            {
                rows.Add(T("Steam 数据暂不可读，可稍后刷新。", "Steam data unavailable. Refresh once connected."));
                Debug.LogWarning("[WitchGrab] Steam stats: " + ex.Message);
            }
        }
    }
}
