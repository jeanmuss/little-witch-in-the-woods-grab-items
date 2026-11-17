using System;
using System.Collections.Generic;
using System.Reflection;
using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using SunnySideUp;
namespace WitchGrab {
public static class Transaction {
 public static void Add(ItemDefinition definition,List<CapacityPlanner.Allocation> plan){
 var col=InventoryUtility.PlayerInventory.MainItemCollection;
 if(col.GetType()!=typeof(FixedSizeItemCollection))throw new InvalidOperationException("Unsupported inventory implementation");
 var add=typeof(FixedSizeItemCollection).GetMethod("AddInternal",BindingFlags.Instance|BindingFlags.NonPublic);
 var notify=typeof(ItemCollection).GetMethod("NotifyAdd",BindingFlags.Instance|BindingFlags.NonPublic);
 if(add==null||notify==null)throw new InvalidOperationException("Inventory API changed");
 // Preflight all slots again before the first write. Defer notifications until the entire batch exists.
 foreach(var p in plan){if(p.Stack.Item!=null&&!Object.ReferenceEquals(p.Stack.Item,definition.DefaultItem))throw new InvalidOperationException("Item identity changed");var check=col.CanAddItem(new ItemInfo(new ItemAmount(definition.DefaultItem,p.Amount),col,p.Stack));if(!check.HasValue||check.Value.Amount!=p.Amount)throw new InvalidOperationException("Capacity changed");}
 foreach(var p in plan)add.Invoke(col,new object[]{new ItemInfo(new ItemAmount(definition.DefaultItem,p.Amount),col,p.Stack),p.Stack,false});
 foreach(var p in plan)notify.Invoke(col,new object[]{new ItemInfo(new ItemAmount(definition.DefaultItem,p.Amount),col,p.Stack),p.Stack});
 }
}}
