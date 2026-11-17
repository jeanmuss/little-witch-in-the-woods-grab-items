using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using SunnySideUp;
using SunnySideUp.Core.Delivery.Potion;
using SunnySideUp.UI.NewDelivery.Shared.Models;
using PixelCrushers;
using PixelCrushers.QuestMachine;
using PixelCrushers.QuestMachine.UISSupport;
namespace WitchGrab {
public sealed class CurrentTasks {
 public readonly Dictionary<string,List<string>> Requirements=new Dictionary<string,List<string>>();
 public int Active,Unsupported,MissingOffers;public bool Valid;public string Error="";
 public void Refresh(){Requirements.Clear();Active=Unsupported=MissingOffers=0;Valid=false;Error="";try{
 var journals=UnityEngine.Object.FindObjectsOfType<QuestJournal>();if(journals.Length==0){Error="Task journal unavailable";return;}
 var seen=new HashSet<string>();foreach(var journal in journals)foreach(var q in journal.questList){if(q==null||q.GetState()!=QuestState.Active||!seen.Add(StringField.GetStringValue(q.id)))continue;Active++;
 var actions=q.GetStateInfo(QuestState.WaitingToStart)?.actionList;
 if(actions!=null){
  var generated=actions.OfType<PotionDeliveryQuestDataContainer>().FirstOrDefault();
  if(generated!=null && ReadOffer(q,generated.OfferingList)==0)MissingOffers++;
 }
 foreach(var node in q.nodeList){if(node.GetState()!=QuestNodeState.Active)continue;
 var seenContent=new HashSet<DeliveryDataTextQuestContent>();
 foreach(QuestContentCategory section in Enum.GetValues(typeof(QuestContentCategory))){
  var contents=node.GetContentList(section);if(contents==null)continue;
  foreach(var delivery in contents.OfType<DeliveryDataTextQuestContent>()){
   if(!seenContent.Add(delivery))continue;
   var field=typeof(DeliveryDataTextQuestContent).GetField("_deliveryData",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
   var data=(DeliveryData)field?.GetValue(delivery);if(data==null||data.OfferingList==null){MissingOffers++;continue;}
   if(ReadOffer(q,data.OfferingList)==0)MissingOffers++;
  }
 }
 if(node.conditionSet==null||node.conditionSet.conditionList==null)continue;
 foreach(var condition in node.conditionSet.conditionList){var item=condition as UISItemAmountQuestCondition;if(item==null){Unsupported++;continue;}
 if(!StringField.IsNullOrEmpty(item.inventoryName)||item.comparisonMode!=CounterValueConditionMode.AtLeast){Unsupported++;continue;}
 string id=StringField.GetStringValue(item.itemName);int n=item.amount.GetValue(q);if(String.IsNullOrEmpty(id)||n<=0){Unsupported++;continue;}
 List<string> list;if(!Requirements.TryGetValue(id,out list)){list=new List<string>();Requirements[id]=list;}
 var line=StringField.GetStringValue(q.title)+" × "+n;if(!list.Contains(line))list.Add(line);
 }}}
 Valid=true;Debug.Log("[WitchGrab] Current tasks="+Active+" items="+Requirements.Count+" unsupported conditions="+Unsupported);
 }catch(Exception ex){Requirements.Clear();Error=ex.Message;Debug.LogException(ex);}}
 private int ReadOffer(Quest q, IEnumerable<ISlotItem> slots){
 if(slots==null)return 0;
 var count=0;
 foreach(var slot in slots.OfType<SlotItemAmount>()){
  if(slot.ItemDefinition==null||slot.Amount<=0)continue;
  var id=slot.ItemDefinition.name;
  if(!Requirements.TryGetValue(id,out var details))Requirements[id]=details=new List<string>();
  var line=StringField.GetStringValue(q.title)+" × "+slot.Amount;
  if(!details.Contains(line))details.Add(line);
  count++;
 }
 return count;
 }
 public string Detail(string id){List<string> list;return Valid&&Requirements.TryGetValue(id,out list)?String.Join("\n",list):"";}
}
}



