using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The room shader applies the building's sky visibility to the ambient
// term. The stock clothing/weapon shaders have no knowledge of the roof.
// Work on local renderer slots only. Never write into a shared material.
internal sealed class Actor127 {
 const int Solid=(1<<11)|(1<<18)|(1<<9);
 readonly List<Renderer> gear=new List<Renderer>();
 readonly List<Material> mats=new List<Material>();
 readonly List<Renderer> weapon=new List<Renderer>();
 readonly HashSet<Renderer> activeRenderers=new HashSet<Renderer>();
 Transform held;
 readonly Dictionary<(Renderer,int),Slot> slots=new Dictionary<(Renderer,int),Slot>();
 readonly List<(Renderer,int)> expired=new List<(Renderer,int)>();
 readonly Dictionary<Renderer,(LightProbeUsage,ReflectionProbeUsage)> probes=new Dictionary<Renderer,(LightProbeUsage,ReflectionProbeUsage)>();
 readonly List<Renderer> stale=new List<Renderer>();
 Light[] lamps;
 float nextScan,nextSample,current=-1,target=1;
 int stamp;
 static readonly string[] colors={"_Color","_BaseColor","_SpecColor","_ReflectColor"};
 static readonly string[] strengths={"_Specularness","_Glossness"};
 sealed class Slot {
  internal Material mat;
  internal int generation;
  internal float applied=-1;
  internal MaterialPropertyBlock before=new MaterialPropertyBlock(), active=new MaterialPropertyBlock();
  internal readonly List<(string,Color)> tints=new List<(string,Color)>();
  internal readonly List<(string,float)> levels=new List<(string,float)>();
  internal Slot(Renderer r,int index,Material m){
   mat=m;
   r.GetPropertyBlock(before,index);
   if(before.isEmpty)r.GetPropertyBlock(active);else r.GetPropertyBlock(active,index);
   foreach(string id in colors)if(m.HasProperty(id)&&m.shader.GetPropertyType(m.shader.FindPropertyIndex(id))==ShaderPropertyType.Color)
    tints.Add((id,active.HasColor(id)?active.GetColor(id):m.GetColor(id)));
   foreach(string id in strengths)if(m.HasProperty(id)){
    var type=m.shader.GetPropertyType(m.shader.FindPropertyIndex(id));
    if(type==ShaderPropertyType.Float||type==ShaderPropertyType.Range)
     levels.Add((id,active.HasFloat(id)?active.GetFloat(id):m.GetFloat(id)));
   }
  }
  internal void Apply(Renderer r,int index,float scale){
   if(Mathf.Abs(applied-scale)<.002f)return;
   applied=scale;
   foreach(var (id,c) in tints)active.SetColor(id,new Color(c.r*scale,c.g*scale,c.b*scale,c.a));
   foreach(var (id,f) in levels)active.SetFloat(id,f*scale);
   r.SetPropertyBlock(active,index);
  }
  internal void Restore(Renderer r,int index){
   if(!r||applied<0||index>=r.sharedMaterials.Length)return;
   r.SetPropertyBlock(before.isEmpty?null:before,index);
  }
 }
 internal void Setup(GameObject root){lamps=root.GetComponentsInChildren<Light>(true);}
 internal void Restore(){
  foreach(var pair in probes)RestoreProbes(pair.Key,pair.Value);
  probes.Clear();
  foreach(var pair in slots)pair.Value.Restore(pair.Key.Item1,pair.Key.Item2);
  slots.Clear();held=null;current=-1;nextScan=nextSample=0;
 }
 static void RestoreProbes(Renderer r,(LightProbeUsage,ReflectionProbeUsage) saved){
  if(!r)return;
  r.lightProbeUsage=saved.Item1;r.reflectionProbeUsage=saved.Item2;
 }
 void Scan(Transform root,Transform item){
  stamp++;
  root.GetComponentsInChildren<Renderer>(false,gear);
  held=item;
  if(item&&!item.IsChildOf(root)){
   item.GetComponentsInChildren<Renderer>(false,weapon);
   gear.AddRange(weapon);
  }
  foreach(var r in gear){
   if((!(r is SkinnedMeshRenderer)&&!(r is MeshRenderer))||r.gameObject.layer==19||!r.enabled)continue;
   r.GetSharedMaterials(mats);
   for(int i=0;i<mats.Count;i++){
    var m=mats[i];
    if(!m||!m.shader||m.renderQueue>2500)continue;
    var name=m.shader.name;
    if(!name.StartsWith("p0/Reflective/",System.StringComparison.OrdinalIgnoreCase)
      &&name!="Diffuse"&&name!="Standard")continue;
    if(!slots.TryGetValue((r,i),out var slot)||slot.mat!=m){
     slot?.Restore(r,i);
     slot=new Slot(r,i,m);
     if(slot.tints.Count==0&&slot.levels.Count==0)continue;
     slots[(r,i)]=slot;
    }
    slot.generation=stamp;
    activeRenderers.Add(r);
    if(!probes.ContainsKey(r))probes.Add(r,(r.lightProbeUsage,r.reflectionProbeUsage));
    r.lightProbeUsage=LightProbeUsage.Off;
    r.reflectionProbeUsage=ReflectionProbeUsage.Off;
   }
  }
  if(stamp==9&&System.IO.Directory.Exists(LocalLibrary.auditDir)){
   int armed=0;
   foreach(var r in weapon)if(activeRenderers.Contains(r))armed++;
   PassageClimate.Log.LogInfo($"P127 lighting body={activeRenderers.Count-armed} held={armed} slots={slots.Count}");
  }
  foreach(var pair in probes)if(!activeRenderers.Contains(pair.Key)){
   RestoreProbes(pair.Key,pair.Value);stale.Add(pair.Key);
  }
  foreach(var r in stale)probes.Remove(r);
  stale.Clear();gear.Clear();weapon.Clear();mats.Clear();activeRenderers.Clear();
  foreach(var pair in slots)if(pair.Value.generation!=stamp){
   pair.Value.Restore(pair.Key.Item1,pair.Key.Item2);expired.Add(pair.Key);
  }
  foreach(var k in expired)slots.Remove(k);
  expired.Clear();
 }
 static bool Open(Vector3 p,Vector3 d,float distance)=>!Physics.Raycast(p,d,distance,Solid,QueryTriggerInteraction.Ignore);
 float Exposure(Vector3 p){
  // Sample a body-width patch. A seam between two slabs must not expose
  // both hands to full sunlight, nor should a thin railing black them out.
  float Visibility(Vector3 direction,float range){
   float v=Open(p,direction,range)?.36f:0;
   foreach(var delta in Footprint128)if(Open(p+delta,direction,range))v+=.16f;
   return Mathf.Clamp01(v);
  }
  float sky=Visibility(Vector3.up,24f),sun=Visibility(FixedSky100.Direction,68f);
  if(sky>.99f)return .34f+.17f*sun;
  float light=0;
  if(lamps!=null)foreach(var l in lamps){
   if(!l||!l.isActiveAndEnabled||(l.type!=LightType.Spot&&l.type!=LightType.Point)||l.intensity<=0)continue;
   Vector3 d=l.transform.position-p;
   if(d.sqrMagnitude>l.range*l.range)continue;
   float len=d.magnitude;
   if(len<.02f)continue;
   d/=len;
   float f=l.intensity*Mathf.Clamp01(1-len/l.range)/(1+len*len*.38f);
   if(l.type==LightType.Spot)f*=Mathf.InverseLerp(Mathf.Cos(l.spotAngle*Mathf.Deg2Rad*.5f),1f,-Vector3.Dot(l.transform.forward,d));
   if(f>.015f&&Open(p,d,len-.02f))light+=f;
   if(light>=1.2f)break;
  }
  float upper=Mathf.InverseLerp(-1.6f,.22f,p.y);
  float inside=Mathf.Lerp(.054f,.084f,upper)+Mathf.Lerp(.108f,.18f,upper)*Mathf.Clamp01(light/1.2f);
  return Mathf.Lerp(inside,.34f,sky)+sun*Mathf.Lerp(.23f,.17f,sky);
 }
 static readonly Vector3[] Footprint128={Vector3.right*.19f,Vector3.left*.19f,Vector3.forward*.14f,Vector3.back*.14f};
 internal void Update(Transform root,Transform item,Camera cam){
  if(!root){if(slots.Count!=0||probes.Count!=0)Restore();return;}
  float now=Time.unscaledTime;
  if(now>=nextScan||item!=held){Scan(root,item);nextScan=now+.25f;}
  if(now>=nextSample){
   target=Exposure(cam.transform.position-Vector3.up*.21f);
   nextSample=now+.055f;
  }
  current=current<0?target:Mathf.Lerp(current,target,1f-Mathf.Exp(-Time.unscaledDeltaTime*8));
  foreach(var entry in slots){
   var (r,i)=entry.Key;
   if(r&&r.enabled&&r.gameObject.activeInHierarchy)entry.Value.Apply(r,i,current);
  }
 }
}
