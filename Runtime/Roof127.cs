using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed class Roof127:MonoBehaviour {
 // Surveyed X,Z pairs from the union of the 20 deck meshes at 8.90 m.
 // Seven roof rooms including all stair cores are cut out before tracing.
 // The three courtyard boundaries close on themselves across the bridges.
 // Reproduce with outputs/Review127/roof/check.py from the workspace.
 static readonly float[][] runs={
  new[]{-39.599f,-28.833f,-42.442f,-26.570f,-45.090f,-24.058f,-47.508f,-21.324f,-49.679f,-18.391f,-50.855f,-16.544f,-51.934f,-14.638f,-53.505f,-11.345f,-54.307f,-9.307f,-55.002f,-7.230f,-55.587f,-5.120f,-55.973f,-3.415f,-56.687f,-3.499f,-57.128f,-3.470f,-57.980f,-3.241f,-58.744f,-2.800f,-59.368f,-2.176f,-59.809f,-1.412f,-60.038f,-0.560f,-60.038f,0.322f,-59.809f,1.174f,-59.368f,1.938f,-58.744f,2.562f,-57.980f,3.003f,-57.562f,3.145f,-56.792f,3.254f,-56.829f,4.830f,-42.169f,4.830f,-42.121f,3.373f,-30.252f,4.830f,-22.830f,4.830f,-22.830f,12.785f},
  new[]{3.324f,-32.603f,0.669f,-33.784f,-1.381f,-34.551f,-3.470f,-35.210f,-5.590f,-35.758f,-7.737f,-36.195f,-9.902f,-36.518f,-12.082f,-36.728f,-15.000f,-36.830f,-17.918f,-36.728f,-20.098f,-36.518f,-22.263f,-36.195f,-24.410f,-35.758f,-26.530f,-35.210f,-28.619f,-34.551f,-30.669f,-33.784f,-33.324f,-32.603f},
  new[]{-22.830f,25.015f,-22.830f,36.830f,-7.170f,36.830f,-7.170f,17.830f,1.985f,17.830f},
  new[]{8.015f,17.830f,46.930f,17.830f,53.260f,11.500f,46.930f,5.170f,39.015f,5.170f},
  new[]{32.985f,5.170f,26.831f,5.170f,26.772f,2.811f,26.601f,0.628f,26.315f,-1.543f,25.758f,-4.410f,25.002f,-7.230f,24.307f,-9.307f,23.214f,-12.014f,22.271f,-13.991f,20.855f,-16.544f,19.679f,-18.391f,18.407f,-20.174f,17.044f,-21.888f,15.593f,-23.528f,13.528f,-25.593f,11.888f,-27.044f,9.599f,-28.833f},
  new[]{-41.671f,-0.184f,-41.117f,-2.489f,-40.192f,-5.178f,-38.990f,-7.756f,-37.787f,-9.798f,-36.115f,-12.099f,-34.544f,-13.874f,-32.464f,-15.813f,-30.415f,-17.373f,-20.387f,-0.684f,-21.085f,0.072f,-21.566f,0.735f,-22.037f,1.567f,-22.384f,2.391f,-41.708f,0.018f,-41.671f,-0.184f},
  new[]{-16.494f,-2.686f,-17.489f,-2.424f,-27.517f,-19.114f,-26.051f,-19.821f,-24.737f,-20.366f,-23.396f,-20.841f,-21.573f,-21.363f,-19.719f,-21.757f,-18.311f,-21.968f,-16.422f,-22.133f,-15.000f,-22.170f,-13.578f,-22.133f,-11.689f,-21.968f,-10.281f,-21.757f,-8.427f,-21.363f,-6.604f,-20.841f,-5.263f,-20.366f,-3.949f,-19.821f,-2.482f,-19.114f,-12.511f,-2.424f,-13.506f,-2.686f,-14.454f,-2.811f,-15.546f,-2.811f,-16.494f,-2.686f},
  new[]{-7.341f,3.372f,-7.642f,2.322f,-8.151f,1.205f,-8.830f,0.180f,-9.613f,-0.684f,0.415f,-17.373f,2.825f,-15.505f,4.212f,-14.212f,5.191f,-13.181f,6.115f,-12.099f,7.256f,-10.585f,8.290f,-8.994f,8.990f,-7.756f,9.821f,-6.051f,10.366f,-4.737f,10.841f,-3.396f,11.363f,-1.573f,11.757f,0.281f,11.968f,1.689f,12.133f,3.578f,12.171f,5.170f,-7.169f,5.170f,-7.199f,4.318f,-7.341f,3.372f},
 };
 const float deck=8.9f;
 readonly List<Mesh> owned=new List<Mesh>();
 readonly List<V> positions=new List<V>();
 readonly List<Vector2> uv=new List<Vector2>();
 readonly List<Color32> colors=new List<Color32>();
 readonly List<int> indices=new List<int>();
 Material metal;
 int spans,posts,removed,cut,doors,leaves;
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);owned.Clear();}

 void Quad(V p,V x,V y,byte shade){
  int i=positions.Count;
  float u=x.magnitude,v=y.magnitude;
  float shift=(i%113)*.019f;
  void Emit(V a,float b,float c){
   positions.Add(a);uv.Add(new Vector2(b+shift,c+.371f));
   colors.Add(new Color32(shade,(byte)(shade-4),(byte)(shade-11),255));
  }
  Emit(p,0,0);Emit(p+x,u,0);Emit(p+x+y,u,v);Emit(p+y,0,v);
  indices.Add(i);indices.Add(i+1);indices.Add(i+2);
  indices.Add(i);indices.Add(i+2);indices.Add(i+3);
 }
 void Plate(V center,V x,V y,V z,byte shade){
  var p=center-(x+y+z)*.5f;
  Quad(p+z,x,y,shade);Quad(p,y,x,shade);
  Quad(p+x,y,z,shade);Quad(p,z,y,shade);
  Quad(p+y,z,x,shade);Quad(p,x,z,shade);
 }
 void Box(V center,float x,float y,float z,byte shade){
  Plate(center,V.right*x,V.up*y,V.forward*z,shade);
 }
 void Finish(string label){
  var m=new Mesh{name=label};
  m.SetVertices(positions);m.SetUVs(0,uv);m.SetColors(colors);
  m.SetTriangles(indices,0);m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
  owned.Add(m);positions.Clear();uv.Clear();colors.Clear();indices.Clear();
  var go=new GameObject(label);go.transform.SetParent(transform,false);
  go.AddComponent<MeshFilter>().sharedMesh=m;
  go.AddComponent<MeshRenderer>().sharedMaterial=metal;
 }
 static V Point(float[] data,int index)=>new V(data[index],deck,data[index+1]);
 void Upright(V center,V d,V n){
  posts++;
  Plate(center+V.up*.013f,d*.128f,V.up*.026f,n*.146f,88);
  Plate(center+V.up*.055f,d*.076f,V.up*.066f,n*.074f,105);
  Plate(center+V.up*.493f,d*.045f,V.up*.842f,n*.046f,145);
  foreach(float sign in new[]{-1f,1f})
   Plate(center+n*(sign*.054f)+V.up*.031f,d*.017f,V.up*.011f,n*.017f,135);
 }
 void Rail(float[] data,int ordinal){
  for(int i=2;i<data.Length;i+=2){
   var a=Point(data,i-2);var b=Point(data,i);
   float length=(b-a).magnitude;
   var d=(b-a)/length;var n=V.Cross(d,V.up);
   var mid=(a+b)*.5f;
   Plate(mid+V.up*.914f,d*(length+.018f),V.up*.052f,n*.054f,148);
   Plate(mid+V.up*.466f,d*(length+.017f),V.up*.034f,n*.032f,117);
   int count=Mathf.Max(1,Mathf.CeilToInt(length/1.94f));
   for(int j=0;j<count;j++)Upright(a+d*(length*j/count),d,n);
   if(i+2==data.Length && (b-Point(data,0)).sqrMagnitude>.0001f)Upright(b,d,n);
   // One solid low-poly obstacle per straight run. Nothing above the
   // 94 cm handrail and no individual colliders on the bars or feet.
   var go=new GameObject("Roof rail "+ordinal+"."+i/2);
   go.layer=18;go.transform.SetParent(transform,false);
   go.transform.SetPositionAndRotation(mid+V.up*.47f,Quaternion.LookRotation(n));
   var c=go.AddComponent<BoxCollider>();c.size=new V(length+.006f,.94f,.18f);
   spans++;
  }
  Finish("Roof127 rail "+ordinal);
 }

 // Keep mixed-mesh details outside the two obsolete doorway footprints,
 // including the actual stairwell exit at (36,10.2), and the lower eaves.
 void Trim(MeshFilter f,string key){
  var m=f.sharedMesh;
  if(!m.isReadable||m.subMeshCount!=1)return;
  var vs=m.vertices;var ix=m.triangles;
  var w=f.transform.localToWorldMatrix;
  var keep=new List<int>(ix.Length);
  for(int i=0;i<ix.Length;i+=3){
   V p=w.MultiplyPoint3x4((vs[ix[i]]+vs[ix[i+1]]+vs[ix[i+2]])/3f);
   bool discard=key.StartsWith("84|",StringComparison.Ordinal)
    ?p.y>8.85f && p.z>5.1f
    :Mathf.Abs(p.x-14f)<1.25f && Mathf.Abs(p.z-(key.StartsWith("37|r:05",StringComparison.Ordinal)?5f:10.2f))<.2f;
   if(discard)continue;
   keep.Add(ix[i]);keep.Add(ix[i+1]);keep.Add(ix[i+2]);
  }
  if(keep.Count==ix.Length)return;
  cut++;
  if(keep.Count==0){f.gameObject.SetActive(false);return;}
  var copy=Instantiate(m);copy.name=m.name;owned.Add(copy);
  copy.SetTriangles(keep,0);
  f.sharedMesh=copy;
  if(f.TryGetComponent<MeshCollider>(out var c)&&c.sharedMesh==m)c.sharedMesh=copy;
 }

 void Cleanup(GameObject root){
  foreach(var obj in root.scene.GetRootGameObjects()){
   if(obj.name!="Passage public doors")continue;
   foreach(Transform pivot in obj.transform){
    if(pivot.name=="Hinge Д170 0"||pivot.name=="Hinge Д170 1"||
       pivot.name=="Hinge Д171 0"||pivot.name=="Hinge Д171 1"){
     pivot.gameObject.SetActive(false);leaves++;
    }
   }
  }
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
   if(!f.sharedMesh)continue;
   string key=f.sharedMesh.name;
   if(key.StartsWith("Д170|",StringComparison.Ordinal)||key.StartsWith("Д171|",StringComparison.Ordinal)){
    var p=f.transform.parent;
    if(p && (p.name.StartsWith("Д170 ",StringComparison.Ordinal)||p.name.StartsWith("Д171 ",StringComparison.Ordinal))){
     if(p.gameObject.activeSelf)doors++;
     p.gameObject.SetActive(false);
    }
    f.gameObject.SetActive(false);continue;
   }
   if(key=="84|Стена двора|iron"&&f.TryGetComponent<MeshRenderer>(out var r)&&r.sharedMaterial)metal=r.sharedMaterial;
   if(key=="r:07|r:07|edge"&&!metal&&f.TryGetComponent<MeshRenderer>(out var edge))metal=edge.sharedMaterial;
   switch(key){
    case "37|r:05|frame":case "37|r:05|cast":case "37|r:05|lime":
    case "37|r:01|frame":case "37|r:01|cast":case "37|r:01|lime":
    case "84|Стена двора|iron":case "84|Стена двора|cast":
     Trim(f,key);break;
    case "r:07|r:07|edge":case "r:06-06|r:06|part":
    case "r:05-02|r:05|top":case "r:05-03|r:05|top":case "r:05-04|r:05|trace":
    case "r:01-03|r:01|part":case "r:01-02|r:01|top":case "r:01-04|r:01|top":
     f.gameObject.SetActive(false);removed++;break;
   }
  }
 }

 // Local coordinates face out from an existing wall plane.
 void Grille(V center,V n,float width){
  V d=V.Cross(V.up,n);
  Plate(center+n*.012f,d*width,V.up*.66f,n*.038f,53);
  foreach(float sign in new[]{-1f,1f}){
   Plate(center+n*.055f+d*(sign*(width-.04f)*.5f),d*.04f,V.up*.66f,n*.082f,120);
   Plate(center+n*.053f+V.up*(sign*.316f),d*width,V.up*.032f,n*.088f,108);
  }
  for(int j=0;j<8;j++)
   Plate(center+n*.071f+V.up*(j*.072f-.253f),d*(width-.08f),V.up*.016f+n*.009f,n*.092f-V.up*.049f,143);
 }
 void Hood(V top,V n,float width){
  V d=V.Cross(V.up,n);
  Plate(top+n*.32f,d*width,V.up*.045f,n*.68f-V.up*.087f,124);
  Plate(top+n*.65f-V.up*.062f,d*width,V.up*.06f,n*.032f,103);
  foreach(float sign in new[]{-1f,1f}){
   V p=top+d*((width*.5f-.125f)*sign);
   Plate(p-V.up*.15f+n*.014f,d*.063f,V.up*.344f,n*.044f,82);
   Plate(p-V.up*.17f+n*.239f,d*.039f,V.up*.041f-n*.021f,n*.471f+V.up*.25f,88);
  }
 }
 void Details(){
  // Stair and service entries, ventilation plant and radio room.
  Hood(new V(36,11.46f,10.2f),V.forward,1.98f);
  Hood(new V(-20,11.46f,12.8f),V.back,1.98f);
  Hood(new V(5,11.46f,12.8f),V.back,2.14f);
  Hood(new V(41,11.46f,11.5f),V.left,2.04f);
  Grille(new V(35.9f,10.92f,5),V.back,1.21f);
  Grille(new V(33,10.98f,7.58f),V.left,1.21f);
  Grille(new V(-16.5f,10.9f,15.4f),V.right,2.14f);
  Grille(new V(2,10.92f,15.35f),V.left,1.34f);
  Grille(new V(44,10.99f,7.5f),V.back,1.03f);
  V basePoint=new V(43.2f,12.01f,11.6f);
  Box(basePoint+V.up*.095f,.48f,.2f,.48f,88);
  Box(basePoint+V.up*1.7f,.071f,3.21f,.071f,135);
  Box(basePoint+V.up*2.9f,.044f,.054f,1.43f,140);
  for(int i=0;i<6;i++)Box(basePoint+V.up*2.937f+V.forward*(i*.255f-.636f),1.31f-.086f*i,.026f,.027f,159);
  Finish("Roof127 plant and entry canopies");
 }

 internal static string Install(GameObject root){
  if(root.GetComponentInChildren<Roof127>(true))return "Roof127 already installed";
  if(LayerMask.NameToLayer("LowPolyCollider")!=18)return "Roof127 missing EFT layer";
  var go=new GameObject("Roof127");
  go.transform.SetParent(root.transform,true);
  var roof=go.AddComponent<Roof127>();
  roof.Cleanup(root);
  if(!roof.metal)return "Roof127 missing railing material";
  for(int i=0;i<runs.Length;i++)roof.Rail(runs[i],i);
  roof.Details();
  Physics.SyncTransforms();
  return $"Roof127 lines={runs.Length} spans={roof.spans} posts={roof.posts} old={roof.removed} mixed={roof.cut} doors={roof.doors} leaves={roof.leaves}";
 }
}

