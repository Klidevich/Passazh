using System;
using UnityEngine;
using UnityEngine.Rendering;

// Only map-owned, non-interactive geometry. All changes live with the loaded scene.
internal static class Interior121 {
 internal static string Install(GameObject root){
  int glass=0,cast=0,marks=0,box=0,pools=0;
  Transform donor=null;
  var filters=root.GetComponentsInChildren<MeshFilter>(true);
  foreach(var tr in root.GetComponentsInChildren<Transform>(true))
   if(tr.name.StartsWith("V19_r:13_1701 · ",StringComparison.Ordinal)){donor=tr;break;}
  if(donor){
   var node=UnityEngine.Object.Instantiate(donor,donor.parent,false);
   node.name="P121 b:03 fused disconnect";
   // Donor dimensions .83 x .27 x .36, width along local X. Back on plaster,
   // terminals above the two conduits. Reuse the local model and materials.
   node.localScale=Vector3.Scale(donor.localScale,new Vector3(.595f,.56f,.83f));
   node.localRotation=Quaternion.Euler(0,90,0);
   node.localPosition=new Vector3(-22.819f,-1.398f,15.4f);
   box++;
  }
  foreach(var f in filters){
   var m=f.sharedMesh;
   if(!m||!f.TryGetComponent<MeshRenderer>(out var r))continue;
   var k=m.name;
   // The dry pump room has two overlapping reflective water stamps at
   // the foot of the motor. The soil, chips, concrete and drain stay.
   if((k=="27|b:07|flood"||k=="28|b:07|flood")&&!f.GetComponent<Collider>()){
    r.enabled=false;pools++;continue;
   }
   if(k.StartsWith("ОК",StringComparison.Ordinal)&&k.EndsWith("|glass",StringComparison.Ordinal)){
    if(r.shadowCastingMode!=ShadowCastingMode.Off)cast++;
    r.shadowCastingMode=ShadowCastingMode.Off;
    r.receiveShadows=false;glass++;
    continue;
   }
   if(box>0 && (k=="27|b:03|iron"||k=="27|b:03|paper")){
    r.enabled=false;continue;
   }
   // Independent patch meshes in the three galleries. The old tread and
   // dirt stamps draw repeated rings on the floor, frames and cross beams.
   if(k.Contains("|2:Г")&&(k.EndsWith("|soil",StringComparison.Ordinal)
       ||k.EndsWith("|tarnish",StringComparison.Ordinal)||k.EndsWith("|flood",StringComparison.Ordinal))
       &&!f.GetComponent<Collider>()){
    r.enabled=false;marks++;
   }
  }
  return $"P121 gallery decals={marks} glass={glass} previous casters={cast} cabinet={box} pumpPools={pools}";
 }
}
