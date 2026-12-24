using System.Collections.Generic;
using UnityEngine;

// Resolve against the named ceiling fixtures, before the local light
// controller records its baseline. Never edit the camera or ambient path.
internal static class Cellar124 {
 internal static string Install(GameObject root){
  int cones=0,returns=0,soil=0;
  var materials=new HashSet<Material>();
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
   var m=r.sharedMaterial;
   if(!m||m.name!="soil"||!m.HasProperty("_Soil124"))continue;
   if(materials.Add(m))m.SetFloat("_Soil124",1);
   soil++;
  }
  foreach(var lamp in root.GetComponentsInChildren<Light>(true)){
   if(lamp.type!=LightType.Spot)continue;
   string child;
   float cone,gi;
   switch(lamp.name){
    // The bright floor overlay is corrected separately. These four
    // locations need only a small reduction in light on the actual props.
    case "Passage120 b:02 MainSpot":child="Fill120 b:02 GI";cone=.94f;gi=.81f;break;
    // Keep contrast on the motor and its moving shadow when the floor
    // no longer has a bright foreground layer. Preserve the full LTC panel.
    case "Passage119 b:03 MainSpot":child="Fill119 b:03 GI";cone=1.22f;gi=.72f;break;
    case "Passage120 b:04 MainSpot":child="Fill120 b:04 GI";cone=.93f;gi=.87f;break;
    case "Passage120 b:17 MainSpot":child="Fill120 b:17 GI";cone=.89f;gi=.78f;break;
    // The other two peaks follow the actual beam and its rectangular panel.
    case "Passage120 b:35 MainSpot":child="Fill120 b:35 GI";cone=.79f;gi=.88f;break;
    case "b:11-05":child="Fill120 b:11-05 GI";cone=.78f;gi=.82f;break;
    default:continue;
   }
   // The original 119 fixture groups the spot and both returns as siblings.
   var link=lamp.transform.Find(child);
   if(!link&&lamp.transform.parent)link=lamp.transform.parent.Find(child);
   if(!link||!link.TryGetComponent<Light>(out var bounce)||bounce.type!=LightType.Point)continue;
   lamp.intensity*=cone;cones++;
   bounce.intensity*=gi;returns++;
  }
  return $"Cellar124 cones={cones}/6 returns={returns}/6 soil={soil} materials={materials.Count}";
 }
}
