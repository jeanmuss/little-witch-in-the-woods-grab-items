using System;
using System.Collections.Generic;
namespace WitchGrab {
public static class CategoryText {
 static readonly Dictionary<string,string> Names=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
  {"Bait","鱼饵"},{"BalancedBroomstick","均衡型扫帚"},{"Branch","树枝"},{"BrewingPot","酿制锅"},{"Candy","糖果"},{"CollectiblesCraftingRecipe","收藏品制作配方"},{"Constellation","星座"},{"ConstellationCore","星座核心"},{"DisplayTable","展示台"},{"DrinkPotion","饮用魔药"},{"DurableBroomstick","耐久型扫帚"},{"EffectFood","增益食物"},{"Fruit","水果"},{"IngredientSellable","可出售原料"},{"MoneyPouch","钱袋"},{"Mud","泥土"},{"Prop","摆设"},{"PropGift","礼品摆设"},{"Puzzle","谜题物品"},{"RandomItemBox","随机物品箱"},{"Raw","原材料"},{"RawSellable","可出售原材料"},{"ReformItem","改造物品"},{"Rock","石料"},{"SpecialPotion","特殊魔药"},{"SpeedyBroomstick","速度型扫帚"},{"Storage","储物容器"},{"StorageL","大型储物容器"},{"StorageM","中型储物容器"},{"StorageS","小型储物容器"},{"StorageXS","迷你储物容器"},{"ThrowPotion","投掷魔药"},{"Uncategorized","未分类"},{"UniqueBroomstick","特殊扫帚"},{"UseItem","可使用物品"},{"UseItemImportant","重要可使用物品"},{"UseRepairItem","修理用品"},{"Vehicle","载具"},{"WitchCraftingTool","魔女制作工具"},{"Item","物品"},{"Items","物品"},{"Material","材料"},{"Materials","材料"},{"Ingredient","原料"},{"Ingredients","原料"},{"Potion","魔药"},{"Potions","魔药"},{"Tool","工具"},{"Tools","工具"},{"Quest","任务"},{"QuestItem","任务物品"},{"Furniture","家具"},{"Decoration","装饰"},{"Decorations","装饰"},{"Fish","鱼类"},{"Food","食物"},{"Plant","植物"},{"Flower","花卉"},{"Recipe","配方"},{"Recipes","配方"},{"Book","书籍"},{"Books","书籍"},{"Consumable","消耗品"},{"Consumables","消耗品"},{"Equipment","装备"},{"Currency","货币"},{"Collectible","收藏品"},{"Misc","杂项"},{"Others","其他"},{"Default","默认分类"}};
 static readonly List<string> Missing=new List<string>();
 public static string Label(string id,bool english){if(english)return id;string result;if(Names.TryGetValue(id,out result))return result;if(!Missing.Contains(id)){Missing.Add(id);UnityEngine.Debug.LogWarning("[WitchGrab] Category translation pending: "+id);}return "待翻译分类 "+(1+Missing.IndexOf(id));}
 static string[] Sorted(){var a=new string[Missing.Count];Missing.CopyTo(a);Array.Sort(a,StringComparer.Ordinal);return a;}
}
}


