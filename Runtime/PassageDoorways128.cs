using System;
using System.Collections.Generic;
using UnityEngine;
using EFT.Interactive;

// Open leaves stand beside the frame. The generated pair of hypothetical
// swing positions must not cut two permanent holes in the baked aisle.
// Dynamic avoidance and player/ballistic colliders remain enabled. The
// closed-state obstacle belongs to the door controller and is never edited.
internal sealed class PassageDoorways128 : MonoBehaviour {
 readonly List<NavMeshDoorLink> links=new List<NavMeshDoorLink>();
 float next,scan;
 int seen;
 void LateUpdate(){
  float now=Time.unscaledTime;
  if(now<next)return;
  next=now+.2f;
  if(now>=scan){
   links.Clear();
   foreach(var link in FindObjectsOfType<NavMeshDoorLink>(true)){
    var door=link.Door;
    if(!door||door.gameObject.scene!=gameObject.scene||door.Id==null||
       !door.Id.StartsWith("passazh_",StringComparison.Ordinal))continue;
    links.Add(link);
   }
   scan=now+(links.Count==0?2:30);
   if(seen!=links.Count){
    seen=links.Count;
    PassageClimate.Log.LogInfo("P128 Passage door links="+seen);
   }
  }
  foreach(var l in links){
   if(!l||!l.Door||l.Door.DoorState!=EDoorState.Open)continue;
   if(l.Carver_Opened&&l.Carver_Opened.carving)l.Carver_Opened.carving=false;
   if(l.Carver_Breached&&l.Carver_Breached.carving)l.Carver_Breached.carving=false;
  }
 }
}
