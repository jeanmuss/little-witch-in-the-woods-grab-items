using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using SunnySideUp;
using Opsive.UltimateInventorySystem.Core.DataStructures;
namespace WitchGrab {
public static class RiskNames {
 static readonly HashSet<string> Story=new HashSet<string>();
 public static void Refresh(){var flag=typeof(DropItem).GetField("_checkIsStoryItem",BindingFlags.NonPublic|BindingFlags.Instance);if(flag==null)return;
 foreach(var drop in Resources.FindObjectsOfTypeAll<DropItem>()){if(!(bool)flag.GetValue(drop))continue;FieldInfo info=null;for(Type t=drop.GetType();t!=null&&info==null;t=t.BaseType)info=t.GetField("m_ItemInfo",BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance|BindingFlags.DeclaredOnly);if(info==null)continue;var item=(ItemInfo)info.GetValue(drop);if(item.Item!=null&&item.Item.ItemDefinition!=null)Story.Add(item.Item.ItemDefinition.name);}
 Debug.Log("[WitchGrab] Confirmed story item definitions="+Story.Count);}
 public static bool IsStory(string id) => Story.Contains(id);
 public static string Apply(string id,string name){if(Story.Contains(id))return "! "+name.TrimStart('!',' ');return name.StartsWith("!")?"! "+name.Substring(1).TrimStart():name;}
}}
