using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;
namespace WitchGrab {
// Masks preserve the game's enabled/disabled state. Release only masks still owned by this panel.
public sealed class InputIsolation {
 sealed class Lease {public InputBinding? Before;public InputBinding Applied;}
 readonly Dictionary<InputAction,Lease> leases=new Dictionary<InputAction,Lease>();
 public void Apply(PlayerInput player,bool inside){
 if(player==null||player.actions==null)return;
 foreach(var a in player.actions){
 bool keyboard=false,mouse=false;foreach(var b in a.bindings){var p=b.effectivePath??"";keyboard|=p.IndexOf("<Keyboard>",StringComparison.OrdinalIgnoreCase)>=0;mouse|=p.IndexOf("<Mouse>",StringComparison.OrdinalIgnoreCase)>=0;}
 if(!keyboard&&!mouse)continue;
 Lease l;if(!leases.TryGetValue(a,out l)){l=new Lease{Before=a.bindingMask};leases.Add(a,l);}else if(!a.bindingMask.HasValue||!a.bindingMask.Value.Equals(l.Applied)){continue;}
 // Existing masks are retained by refusing to widen them; mixed controls may be suppressed conservatively.
 var mask=new InputBinding{path=(!inside&&mouse&&!l.Before.HasValue)?"<Mouse>/*":"<WitchGrabBlocked>/*"};
 a.bindingMask=mask;l.Applied=a.bindingMask.Value;
 }
 }
 public void Release(){foreach(var pair in leases){var a=pair.Key;var l=pair.Value;if(a.bindingMask.HasValue&&a.bindingMask.Value.Equals(l.Applied))a.bindingMask=l.Before;}leases.Clear();}
}
}

