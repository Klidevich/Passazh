using System;
using UnityEngine;
using UnityEngine.Rendering;

// Reuse the scene's existing diffuser and zinc. All parts live below the map
// root and share those materials, including on repeated loads.
internal static class Fixtures119 {
 // Apply once, after Practical120 and Extra120 have supplied their cones
 // and fills, before District93 snapshots the powers for distance fading.
 // In the six low bays the vertical cones hit pale equipment at close
 // range. Preserve more of the reflected light than the direct hotspot.
 internal static void BalanceBasement(GameObject root) {
  foreach(var l in root.GetComponentsInChildren<Light>(true)){
   string name=l.name;
   bool fill=name.StartsWith("Fill120 b:",StringComparison.Ordinal);
   if(!fill&&!name.StartsWith("Passage120 b:",StringComparison.Ordinal)&&
      !(name.StartsWith("b:",StringComparison.Ordinal)&&l.type==LightType.Spot&&l.transform.Find("Светильник")))continue;
   int start=name.IndexOf("b:",StringComparison.Ordinal);
   if(start+4>name.Length)continue;
   float direct,bounce;
   switch(name.Substring(start,4)){
    // The bright floor seen through the b:30 opening is under b:33-10
    // at (-25.095, -22.736). Keep b:30's own near wall at its original level.
    case "b:33":
     if(name.IndexOf("b:33-10",StringComparison.Ordinal)<0)continue;
     direct=.51f;bounce=.73f;break;
    case "b:07":
     direct=.245f;bounce=.62f;break;
    case "b:02":case "b:15":case "b:17":case "b:18":case "b:36":
     direct=.44f;bounce=.65f;break;
    case "b:04":case "b:11":case "b:Л5":
     direct=.65f;bounce=.77f;break;
    case "b:09":case "b:16":case "b:19":case "b:21":case "b:22":case "b:23":
    case "b:29":case "b:35":case "b:37":case "b:38":case "b:39":case "b:40":
     direct=.78f;bounce=.86f;break;
    default:continue;
   }
   l.intensity*=!fill?direct:name.EndsWith(" GI",StringComparison.Ordinal)?bounce:Mathf.Lerp(bounce,1f,.5f);
  }
 }
 internal static string Install(GameObject root) {
  Material glow=null,zinc=null;
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
   var m=r.sharedMaterial;
   if(!m)continue;
   if(m.name.Equals("Glow",StringComparison.OrdinalIgnoreCase))glow=m;
   if(m.name.Equals("zinc",StringComparison.OrdinalIgnoreCase))zinc=m;
   if(zinc&&glow)break;
  }
  if(!glow||!zinc) return "P119 missing lamp materials glow="+glow+" zinc="+zinc;
  int replaced=0;
  foreach(var l in root.GetComponentsInChildren<Light>(true)){
   if(!l.name.StartsWith("37 ·",StringComparison.Ordinal)||l.shadows!=LightShadows.None)continue;
   var p=l.transform.position;
   if((p-new Vector3(-19.89f,-.42f,25.9f)).sqrMagnitude<.05f){
    l.enabled=false;replaced++;
   }
  }
  void Part(Transform lamp,string name,Vector3 centre,Vector3 size,Material mat) {
   var part=GameObject.CreatePrimitive(PrimitiveType.Cube);
   part.name=name;part.transform.SetParent(lamp,false);
   var collider=part.GetComponent<Collider>();
   collider.enabled=false;UnityEngine.Object.Destroy(collider);
   part.transform.position=centre;part.transform.localScale=size;
   var renderer=part.GetComponent<MeshRenderer>();
   renderer.sharedMaterial=mat;
   renderer.shadowCastingMode=mat==glow?ShadowCastingMode.Off:ShadowCastingMode.On;
  }
  void Lamp(string room,Vector3 basePoint,Vector3 target,float range,float power,float ceiling,bool existing,bool utility=false){
   var node=new GameObject("Plafond119 "+room);
   node.transform.SetParent(root.transform,false);
   node.transform.position=basePoint;
   if(!existing){
    var length=ceiling-basePoint.y-.105f;
    if(length>.01f)foreach(float x in new[]{-.242f,.242f})
     Part(node.transform,"hanger",basePoint+new Vector3(x,.105f+length*.5f,0),new Vector3(.016f,length,.016f),zinc);
    Part(node.transform,"pan",basePoint+Vector3.up*.053f,new Vector3(.78f,.106f,.28f),zinc);
   }
   Part(node.transform,"diffuser",basePoint-Vector3.up*.018f,new Vector3(.66f,.036f,.168f),glow);
   foreach(float x in new[]{-.30f,.30f})
    Part(node.transform,"clip",basePoint+new Vector3(x,-.021f,0),new Vector3(.021f,.043f,.188f),zinc);
   var go=new GameObject((utility?"Passage120 ":"Passage119 ")+room+" MainSpot");
   go.transform.SetParent(node.transform,false);
   go.transform.position=basePoint-Vector3.up*.095f;
   go.transform.rotation=Quaternion.LookRotation(Vector3.Slerp(Vector3.down,(target-go.transform.position).normalized,.62f),Vector3.forward);
   var light=go.AddComponent<Light>();
   light.type=LightType.Spot;
   light.range=range;light.intensity=power;
   light.spotAngle=114f;light.innerSpotAngle=52f;
   light.color=room=="b:06"?new Color(1f,.899f,.758f):new Color(1f,.887f,.764f);
   light.shadows=LightShadows.Soft;light.shadowStrength=1f;
   light.shadowBias=.01f;light.shadowNormalBias=.23f;light.shadowNearPlane=.085f;
   light.cullingMask&=~(1<<19);
   void Fill(string key,Vector3 position,float reach,float amount,Color tint){
    var source=new GameObject((utility?"Fill120 ":"Fill119 ")+room+" "+key);
    source.transform.SetParent(node.transform,false);
    source.transform.position=position;
    var point=source.AddComponent<Light>();
    point.type=LightType.Point;point.shadows=LightShadows.None;
    point.color=tint;point.intensity=amount*(utility?.44f:1f);point.range=reach;
    point.cullingMask=light.cullingMask;
   }
   // Keep the distant unshadowed radius within the floor clearance.
   Fill("Base",basePoint-Vector3.up*.235f,existing?.65f:.79f,.24f,new Color(1f,.85f,.67f));
   var reflected=Vector3.Lerp(basePoint,target,room=="b:06"?.19f:.40f);
   reflected.y=(room.StartsWith("b:")?-2.60f:room.StartsWith("2:")?4.20f:room.StartsWith("r:")?8.90f:0f)+.96f;
  float reflectedPower=room=="b:03"?.265f:room=="b:14"?.29f:.34f;
  Fill("GI",reflected,.96f,reflectedPower,new Color(.91f,.81f,.71f));
  }
  Lamp("b:03",new Vector3(-19.75f,-.32f,15.4f),new Vector3(-22.705f,-1.69f,17.025f),5.35f,3.35f,-.16f,true);
  Lamp("b:06",new Vector3(-21.35f,-.42f,26.35f),new Vector3(-22.705f,-1.85f,27.10f),4.12f,2.76f,-.16f,false);
  Lamp("b:14",new Vector3(18f,-.32f,15.4f),new Vector3(19.94f,-1.21f,16.21f),5f,3.62f,-.16f,true);
  Lamp("2:03",new Vector3(-18.25f,6.85f,15.15f),new Vector3(-16.795f,5.151f,15.935f),4.75f,2.52f,8.74f,false);
  // Service lights over unlit landings and aisle turns. Both mounting points
  // must hit the same overhead plane. Never bridge a hole in the slab.
  int mask=LayerMask.GetMask("Terrain","HighPolyCollider","LowPolyCollider");
  Physics.SyncTransforms();
  var placed=new System.Collections.Generic.List<string>();
  void Service(string room,float x,float z,float tx,float tz){
   float floor=room.StartsWith("b:")?-2.60f:room.StartsWith("2:")?4.20f:room.StartsWith("r:")?8.90f:0f;
   var centre=new Vector3(x,floor+1.85f,z);
   // The visible underside is non-colliding. supports120.py verifies all
   // three contacts on the actual Layout.p8mesh soffit triangles.
   float height=room=="b:Л4"||room=="b:06"?.29f:floor<0f?-.16f:
     floor>8f?11.85f:floor>0f?8.74f:room=="a:17"?4.05f:4.04f;
   foreach(float offset in new[]{0f,-.242f,.242f}){
    if(Physics.Raycast(centre+Vector3.right*offset,Vector3.up,height-centre.y-.025f,mask,QueryTriggerInteraction.Ignore))return;
   }
   var p=new Vector3(x,Mathf.Min(height-.155f,floor+2.99f),z);
   if(Physics.CheckBox(p,new Vector3(.40f,.128f,.15f),Quaternion.identity,mask,QueryTriggerInteraction.Ignore))return;
   var aim=new Vector3(tx,floor+.46f,tz);
   if(Physics.Linecast(p,aim,mask,QueryTriggerInteraction.Ignore))return;
   float power=room=="b:31"?.56f:room=="b:Л6"?.72f:room=="b:10"?.85f:floor<0f?1.32f:1.75f;
   Lamp(room+" service",p,aim,4.7f,power,height,false,true);
   placed.Add(room);
  }
  Service("b:12",-5.15f,16.58f,-3.85f,16.94f);
  Service("b:Л7",-52.13f,55.80f,-52.28f,54.69f);
  Service("b:Л4",-20.28f,23.57f,-19.67f,24.07f);
  Service("b:01",38.22f,11.06f,37.30f,11.30f);
  Service("b:06",-18.47f,26.50f,-18.80f,25.89f);
  Service("b:11",48.36f,15.19f,47.74f,16.33f);
  Service("r:04",45.10f,11.80f,45.95f,11.47f);
  Service("a:17",-14.40f,62.12f,-14.92f,61.08f);
  Service("b:Л2",-30.20f,-24.21f,-30.68f,-25.23f);
  Service("b:Л3",5.37f,-24.07f,5.93f,-24.94f);
  Service("1:Л4",-19.45f,18.73f,-18.48f,18.73f);
  Service("1:01",3.53f,12.25f,4.35f,11.38f);
  Service("1:04",-9.08f,15.50f,-8.70f,14.57f);
  Service("1:Л3",4.25f,-23.29f,5.15f,-24.18f);
  Service("1:37",-45.72f,-9.10f,-45.14f,-8.60f);
  Service("1:38",-46.30f,-3.88f,-47.08f,-3.30f);
  Service("2:10",-11.15f,7.00f,-10.89f,8.03f);
  Service("2:35",-23.24f,-26.91f,-22.49f,-26.39f);
  Service("2:40",-48.15f,-5.84f,-47.47f,-5.20f);
  // Second bay and two landings beyond the effective reach of the old
  // lights. Check their six hanger contacts in supports120.py.
  Service("b:10",-10.65f,7f,-10.12f,7.88f);
  Service("b:Л6",34.5f,9.3f,33.85f,9.21f);
  Service("b:31",1.24f,-20.4f,.42f,-19.35f);
  return "P119 four physical lamps, removed fills="+replaced+" P120 supported service lamps="+placed.Count+" "+string.Join(",",placed);
 }
}
