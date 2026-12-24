using UnityEngine;

internal static class Sauna121 {
 // The moulded rear wall of shower_cabin_LOD0 faces local +Y. In b:35
 // the stall was facing the wall (11 cm clear), so its back lined up with
 // the open passage door handle in view 06. Keep the anchor and box intact.
 internal static string Install(GameObject root){
  var cabin=root.transform.Find("Локальная библиотека EFT/V19_b:35_0657 · Shower_Cabin_update");
  if(!cabin)return "P121 shower b:35 missing";
  var pose=cabin.Find("pose");
  if(!pose||pose.GetComponentInChildren<Collider>()||
     (cabin.position-new Vector3(-18.6769f,-2.597f,-23.20575f)).sqrMagnitude>.0004f)
   return "P121 shower b:35 placement changed";
  foreach(var f in pose.GetComponentsInChildren<MeshFilter>()){
   var src=f.sharedMesh;
   if(!src||src.name!="shower_cabin_LOD0"||src.vertexCount!=4736)continue;
   var wall=new Vector3(.9945f,0f,-.1046f);
   float side=Vector3.Dot(f.transform.up,wall);
   if(side>.98f)return "P121 shower b:35 facing room";
   if(side>-.98f)return "P121 shower b:35 unexpected axis";
   pose.RotateAround(cabin.position,Vector3.up,180f);
   return $"P121 shower b:35 turned rear={side:F3}->{Vector3.Dot(f.transform.up,wall):F3}";
  }
  return "P121 shower b:35 unexpected mesh";
 }
}
