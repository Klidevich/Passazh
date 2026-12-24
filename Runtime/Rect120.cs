using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Small area emitters near the diffuser. Only the main cone casts shadows.
// The EFT component provides LTC shading in the game camera.
internal static class Rect120 {
 sealed class Entry {
  public AreaLight area;
  public Light main;
  public Vector3 position;
  public bool asleep;
  public float power;
 }
 static readonly List<Entry> all=new List<Entry>();
 static GameObject owner;
 static int on;
 static bool tried;
 static string state="pending";
 internal static bool Bypass {get;set;}
 internal static string Status=>$"Rect120 {state} initialized={all.Count} active={on} bypass={Bypass}";
 internal static void Install(GameObject root){
  Clear();owner=root;
  Fixtures119.BalanceBasement(root);
 }
 static Mesh Primitive(PrimitiveType kind){
  var temp=GameObject.CreatePrimitive(kind);
  temp.SetActive(false);
  var mesh=temp.GetComponent<MeshFilter>().sharedMesh;
  UnityEngine.Object.Destroy(temp);
  return mesh;
 }
 static void Create(){
  var shader=Shader.Find("Hidden/AreaLight");
  if(!shader)foreach(var s in Resources.FindObjectsOfTypeAll<Shader>())
   if(s && s.name=="Hidden/AreaLight" && s.isSupported){shader=s;break;}
  if(!shader||!shader.isSupported){state="shader-unavailable";return;}
  var quad=Primitive(PrimitiveType.Quad);var cube=Primitive(PrimitiveType.Cube);
  foreach(var l in owner.GetComponentsInChildren<Light>(true)){
   if(l.type!=LightType.Spot||!l.name.EndsWith(" MainSpot",StringComparison.Ordinal))continue;
   var pos=l.transform.position;
   var go=new GameObject("Panel120 "+l.name);
   go.SetActive(false);
   go.transform.SetParent(owner.transform,false);
   go.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(Vector3.down,Vector3.forward));
   go.AddComponent<MeshFilter>();
   var mesh=go.AddComponent<MeshRenderer>();
   mesh.shadowCastingMode=ShadowCastingMode.Off;mesh.receiveShadows=false;
   mesh.lightProbeUsage=LightProbeUsage.Off;mesh.reflectionProbeUsage=ReflectionProbeUsage.Off;
   var area=go.AddComponent<AreaLight>();
   area.m_Quad=quad;area.m_Cube=cube;area.m_ProxyShader=shader;
   area.m_Shadows=false;area.m_RenderSource=false;area.m_Specular=false;
   // Diffuse panel footprint around the physical lens. The visible lamp
   // geometry stays unchanged. Native AreaLight uses length as an aspect.
   area.size=1.04f;area.length=1.55f;
   // Keep the receiver inside the projection. The old volume ended in air
   // 9 cm above the floor, hiding the panel effect on the floor itself.
   float floor=l.name.Contains("b:")?-2.60f:pos.y>8.9f?8.90f:pos.y>4.2f?4.20f:0f;
   // The fan and storage bays are centred under their own lenses. Their
   // equipment lies outside the standard 1.875 m half-width. Extend the
   // diffuse volume to just inside the partition axes, never past them.
   bool fan=l.name=="Passage119 b:03 MainSpot",store=l.name=="Passage119 b:14 MainSpot";
   bool exchanger=l.name=="Passage120 b:04 MainSpot";
   bool wide=fan||store||exchanger;
   area.depth=Mathf.Clamp(pos.y-floor+(wide?1.12f:.52f),.25f,4.35f);
   area.m_ClipBoxSize=wide?new Vector3(fan||exchanger?6.45f:5.95f,5.15f,area.depth):
                              new Vector3(3.75f,3.32f,area.depth);
   float power=store?4.12f:fan?3.35f:2.65f;
   area.m_Color=l.color;area.m_Intensity=power;area.m_Angle=108f;
   all.Add(new Entry{area=area,main=l,power=power,position=l.transform.position});
  }
  state="ready";
 }
 internal static void Tick(Camera eye){
  if(!owner||!PassageClimate.Ready93)return;
  if(!tried){
   tried=true;
   try{Create();}catch(Exception e){state="failed";Debug.LogWarning("Rect120 "+e);Clear();return;}
  }
  on=0;
  var at=eye.transform.position;
  foreach(var item in all){
   float distance=(at-item.position).sqrMagnitude;
   if(distance>=196f&&item.asleep)continue;
   var l=item.main;var a=item.area;
   if(!l||!a)continue;
   float t=Mathf.Clamp01((distance-64f)/132f);
   float falloff=1f-t*t*(3f-2f*t);
   bool active=!Bypass&&l.isActiveAndEnabled&&l.intensity>0f&&falloff>0f;
   if(active){
    a.m_Intensity=item.power*falloff*Mathf.Clamp01(l.intensity/2.5f);
    on++;
   }
   if(a.gameObject.activeSelf!=active)a.gameObject.SetActive(active);
   item.asleep=!active;
  }
 }
 internal static void Clear(){
  foreach(var item in all)if(item.area){
   item.area.gameObject.SetActive(false);
   UnityEngine.Object.Destroy(item.area.gameObject);
  }
  all.Clear();owner=null;on=0;tried=false;state="pending";Bypass=false;
 }
}
