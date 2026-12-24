using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Keep all material changes local to renderers in this scene. The materials
// in the common library are also used by the inventory and other locations.
internal sealed class Ground126 : MonoBehaviour {
 readonly Dictionary<(Material,int),Material> variants=new Dictionary<(Material,int),Material>();
 void OnDestroy(){
  foreach(var m in variants.Values)if(m)Destroy(m);
  variants.Clear();
 }
 Material GetVariant(Material source,int kind){
  if(variants.TryGetValue((source,kind),out var found))return found;
  var m=new Material(source){name=source.name};
  if(kind==3){
   m.SetFloat("_Shards126",1f);
   if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.16f);
  }else m.SetFloat("_Slab126",kind);
  variants.Add((source,kind),m);
  return m;
 }
 public static string Install(GameObject root){
  var owner=root.AddComponent<Ground126>();
  int pavement=0,garage=0,dry=0,shards=0,missing=0,upper=0;
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
   if(!r.enabled||r.forceRenderingOff||!r.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh||!r.sharedMaterial)continue;
   string key=f.sharedMesh.name;
   bool street=key.Contains("|s:");
   bool upperDeck=key.Contains("|2:")||key.Contains("|r:");
   if((upperDeck&&(key.EndsWith("|flood")||key.EndsWith("|stain")))||
      (street&&key.EndsWith("|flood"))||key=="37|1:29|flood"||key=="trim|1:29|flood"||key=="1:29|1:29|stain"){
    r.enabled=false;dry++;continue;
   }
   int kind=upperDeck&&key.EndsWith("|floor")?4:key=="1:29|1:29|floor"?2:
    (street&&key.EndsWith("|floor"))||key.EndsWith("|back08Road")?1:
    key.StartsWith("84|Салон")&&key.EndsWith("|glass")?3:0;
   if(kind==0)continue;
   if(!r.sharedMaterial.HasProperty(kind==3?"_Shards126":"_Slab126")){missing++;continue;}
   r.sharedMaterial=owner.GetVariant(r.sharedMaterial,kind);
   r.reflectionProbeUsage=ReflectionProbeUsage.Off;
   if(kind==3)shards++;else if(kind==1)pavement++;else if(kind==4)upper++;else garage++;
  }
  return $"Ground126 pavement={pavement} garage={garage} dry={dry} shards={shards} upper={upper} missing={missing}";
 }
}
