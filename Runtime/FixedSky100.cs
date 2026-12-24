using UnityEngine;
using UnityEngine.Rendering;
using HarmonyLib;

// Align both the sky shader's celestial direction and the shadow caster.
// The stock provider recomputes its directions before updating shader globals.
[HarmonyPatch(typeof(TOD_Sky),nameof(TOD_Sky.UpdateCelestials))]
internal static class FixedSky100 {
 internal static readonly Quaternion Rotation=Quaternion.Euler(27.19f,147.85f,27.84f);
 internal static readonly Vector3 Direction=-(Rotation*Vector3.forward);
 static void Postfix(TOD_Sky __instance){
  if(PassageClimate.Ready93)Align(__instance);
 }
 internal static void Align(TOD_Sky sky){
  if(!sky || !sky.gameObject.scene.name.Equals("passazh",System.StringComparison.OrdinalIgnoreCase))return;
  var c=sky.Components;
  if(!c||!c.DomeTransform||!c.LightTransform||!c.SunTransform)return;
  var local=c.DomeTransform.InverseTransformDirection(Direction);
  sky.SunZenith=62.81f;
  sky.SunDirection=sky.LightDirection=Direction;
  sky.LocalSunDirection=sky.LocalLightDirection=local;
  if((c.SunTransform.localPosition-local).sqrMagnitude>1e-8f){
   c.SunTransform.localPosition=local;
   c.SunTransform.rotation=Rotation;
  }
  c.LightTransform.rotation=Rotation;
  var ids=sky.Resources;
  if(!ids)return;
  Shader.SetGlobalVector(ids.ID_SunDirection,Direction);
  Shader.SetGlobalVector(ids.ID_LightDirection,Direction);
  Shader.SetGlobalVector(ids.ID_LocalSunDirection,local);
  Shader.SetGlobalVector(ids.ID_LocalLightDirection,local);
 }
}

// Rebalance the existing indirect bake in the SDK scene. Do not edit the
// asset or a shared additive probe set. All renderers use the same field.
internal sealed class SkyBounce100 {
 LightProbes live;
 SphericalHarmonicsL2[] original;
 bool done;
 public void Start(){
  if(done)return;
  var probes=LightmapSettings.lightProbes;
  if(!probes || probes.count!=2273 || LightmapSettings.lightmaps.Length!=23)return;
  var points=probes.positions;
  original=probes.bakedProbes;
  if(points.Length!=original.Length)return;
  live=probes;done=true;
  var data=(SphericalHarmonicsL2[])original.Clone();
  int exposed=0, dim=0;
  for(int j=0;j<data.Length;j++){
   var pos=points[j];
   bool outside=!Roof92.Dry(pos);
   if(outside)exposed++;
   var sh=data[j];
   // Keep the soft base in dark rooms, attenuate directional spill most
   // strongly on unroofed objects where the realtime sun already contributes.
   float peak=Mathf.Max(sh[0,0],Mathf.Max(sh[1,0],sh[2,0]));
   float high=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.15f,.85f,peak));
   float broad=outside?Mathf.Lerp(.54f,.29f,high):Mathf.Lerp(.98f,.6f,high);
   // Reduce contrast in the weakest indoor probes. Directional terms
   // can cancel the diffuse base on faces turned away from a window.
   // Keep the correction off the basement and the sky-facing probes.
   float low=!outside && pos.y>.05f ? 1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.025f,.14f,peak)) : 0f;
   float lobes=outside?.36f:Mathf.Lerp(.78f,.51f,low);
   for(int c=0;c<3;c++)for(int k=0;k<9;k++)sh[c,k]*=broad*(k==0?1:lobes);
   if(low>0f){
    sh.AddAmbientLight(new Color(.008f,.008f,.008f)*low);
    dim++;
   }
   data[j]=sh;
  }
  probes.bakedProbes=data;
  Debug.Log("Passage100 indirect probes "+points.Length+" open="+exposed+" dim="+dim);
 }
 public void Release(){
  if(live && live==LightmapSettings.lightProbes && original!=null && live.count==original.Length)live.bakedProbes=original;
  done=false;original=null;live=null;
 }
}
