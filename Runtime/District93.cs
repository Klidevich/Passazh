using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

// Only owns objects below this map's root. Leave the client sun, UI cameras and unrelated scenes alone.
internal sealed class District93 {
 Props122 bootDetails;
 readonly List<Lamp119> controlled119=new List<Lamp119>();
 sealed class Lamp119 {
  const float ShadowStart=8f,ShadowEnd=14f;
  const float LightStart=30f,LightEnd=35f,BaseStart=10f,BaseEnd=20f;
  readonly Light light;
  readonly Vector3 position;
  readonly float intensity,strength,start,end;
  readonly LightShadows shadows;
  readonly float clippedRadius,nearRadius;
  float prior=-1f,priorShadow=-1f;
  public Lamp119(Light source){
   // Fixed fixtures created under this map's root. Player lights and
   // moving equipment are never registered with this controller.
   position=source.transform.position;
   light=source;intensity=light.intensity;strength=light.shadowStrength;shadows=light.shadows;
   bool small=source.name.EndsWith(" Base",StringComparison.Ordinal);
   // A sphere strictly inside free space cannot illuminate the walls. Extend
   // the reflected lobe only near the player and mask it with room geometry.
   // Collapse to the tested free radius BEFORE masking shadows fade out.
   if(source.type==LightType.Point&&(small||source.name.EndsWith(" GI",StringComparison.Ordinal))){
    clippedRadius=source.range;
    nearRadius=small?2.75f:source.transform.position.y<0f?5f:5.35f;
    if(small){
     // Broad uplight reaches the ceiling and housing, one shadow frustum
     // instead of six. Keep downward light on the main cone only.
     source.type=LightType.Spot;
     source.transform.rotation=Quaternion.LookRotation(Vector3.up,Vector3.forward);
     source.spotAngle=159f;source.innerSpotAngle=99f;
    }
    light.shadows=shadows=LightShadows.Soft;
    light.shadowStrength=strength=1f;
    light.shadowNearPlane=.06f;light.shadowBias=.012f;light.shadowNormalBias=.21f;
    intensity*=small?2.25f:1.55f;
   }
   start=small?BaseStart:LightStart;end=small?BaseEnd:LightEnd;
  }
  static float Fade(float distance2,float a,float b){
   float t=Mathf.Clamp01((distance2-a*a)/(b*b-a*a));
   return 1f-t*t*(3f-2f*t);
  }
  public void Tick(Vector3 eye){
   float distance=(eye-position).sqrMagnitude;
   if(distance>=end*end&&prior==0f)return;
   if(!light)return;
   if(nearRadius>0){
    float reach=Mathf.Lerp(clippedRadius,nearRadius,Fade(distance,8f,12f));
    if(light.range!=reach)light.range=reach;
   }
   float value=Fade(distance,start,end);
   if(value!=prior){
    light.enabled=value>0;light.intensity=intensity*value;prior=value;
   }
   if(shadows==LightShadows.None)return;
   float shade=nearRadius>0?Fade(distance,12f,14f):Fade(distance,ShadowStart,ShadowEnd);
   if(shade!=priorShadow){
    light.shadows=shade>0?shadows:LightShadows.None;
    light.shadowStrength=strength*shade;priorShadow=shade;
   }
  }
 }
 public District93(GameObject root){
  // A small box around a few cars produced a bright edge halfway across
  // a continuous surface. Feather across the perimeter of the actual lot.
  foreach(var probe in root.GetComponentsInChildren<ReflectionProbe>(true)){
   if(probe.name=="46 · s:13"){
    probe.center=probe.transform.InverseTransformPoint(new Vector3(-13f,2f,-52f));
    probe.size=new Vector3(80f,7f,21f);probe.blendDistance=3.25f;probe.intensity=.29f;
   }else if(probe.name=="46 · r:07"||probe.name=="46 · s:18"){
    probe.blendDistance=2.3f;probe.intensity=.46f;
   }
  }
  var lights=root.GetComponentsInChildren<Light>(true);
  for(int j=0;j<lights.Length;j++){
   var l=lights[j];
   // Only lamps with a real lens, their followers, and window portals.
   // Legacy spill spheres remain off even when the camera enters the room.
   if(l.name.StartsWith("Fill119 ",StringComparison.Ordinal)||l.name.StartsWith("Fill120 ",StringComparison.Ordinal)||
      l.name=="Подсветка номера"||l.name=="Теплообменники • боковой отражатель"||
      l.name.StartsWith("Window120 ",StringComparison.Ordinal)||
      l.name.StartsWith("Passage120 ",StringComparison.Ordinal)||
      l.name.StartsWith("Passage119 ",StringComparison.Ordinal)||
      (l.enabled&&l.type==LightType.Spot&&l.shadows==LightShadows.Soft&&l.transform.Find("Светильник"))){
    controlled119.Add(new Lamp119(l));
   }
   if(l.type!=LightType.Directional)l.enabled=false;
  }
  var ground=0;
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
   if(!r.enabled || r.forceRenderingOff || !r.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh)continue;
   var k=f.sharedMesh.name;
   if((k.Contains("|r:07|")||k.Contains("|terrace|")||k.Contains("|Терраса|"))&&r.sharedMaterial&&
      (k.EndsWith("|flood",StringComparison.Ordinal)||
       (r.name=="stain"&&r.sharedMaterial.name=="wet"))){
    r.enabled=false;continue;
   }
   if(r.name=="stain" && k.StartsWith("s:") && r.sharedMaterial && r.sharedMaterial.name=="wet" && r.sharedMaterial.shader.name=="Standard" && Mathf.Abs(r.bounds.center.y)<.1f){
    r.enabled=false; continue;
   }
   if(k.Contains("|s:") && (r.name=="floor" || r.name=="cap"||r.name=="asphalt"||r.name=="road")){
    r.lightmapIndex=-1;
    r.lightProbeUsage=LightProbeUsage.Off;ground++;
   }
   // Geometry is culled against solids by Visibility97. A screw, a door
   // and the wall belong to the same view regardless of their bounds.
   if(!r.GetComponentInParent<Animator>() && !r.GetComponentInParent<EFT.Interactive.Door>())
    r.motionVectorGenerationMode=MotionVectorGenerationMode.Camera;
  }
  bootDetails=root.GetComponent<Props122>();
  Debug.Log("P93_LOCAL lights="+lights.Length+" props=full ground="+ground);
 }
 public int FadedCount=>controlled119.Count;
 public void Tick(Camera eye){
  if(!eye||!PassageClimate.Ready93)return;
  if(bootDetails){
   bootDetails.Check("ready",true);
   bootDetails=null;
  }
  var position=eye.transform.position;
  foreach(var controlled in controlled119)controlled.Tick(position);
 }
}
