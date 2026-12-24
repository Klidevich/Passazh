using UnityEngine;

internal static partial class LocalLibrary {
 // Selected unsupported props from the in-game contact survey. Work in
 // model bounds before the per-instance rotation and scale are applied.
 static void Contact104(Transform host,string id,Vector3 size){
  float x=.83f,y=.83f,z=.79f;
  switch(id){
   case "Env47_1110":case "V37_s:32_0#19":break;
   case "V37_1:33_furn3102":case "V28_2:38_0027":
   case "V28_2:Г2_0018":case "Env47_1106":x=.65f;y=.58f;z=.62f;break;
   case "V37_b:21_1#28":case "V37_1:Л1_0#16":case "V28_b:21_0174":
   case "V28_s:11_0047":case "V37_b:22_1#42":case "V37_2:34_1#2":break;
   case "Env46_779":case "Env46_778":case "Env46_777":case "Env46_770":
    x=.68f;y=.64f;z=.61f;break;
   case "Env47_1095":case "Env47_1089":case "Env47_1077":case "Env47_1071":
   case "Env47_1065":case "Env47_1059":case "Env46_783":case "Env46_780":case "Env46_765":
    // Keep scattered chips walkable. Only the raised spine takes weight.
    x=.58f;y=.46f;z=.44f;break;
   default:return;
  }
  var child=new GameObject("Support104 "+id);
  child.transform.SetParent(host,false);
  child.layer=LayerMask.NameToLayer("Terrain");
  var box=child.AddComponent<BoxCollider>();
  box.size=Vector3.Scale(size,new Vector3(x,y,z));
  box.center=Vector3.up*(box.size.y*.5f);
 }
}
