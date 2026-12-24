using System;
using System.Collections.Generic;
using UnityEngine;

// Fit surface details before the static batch is built. Keep the collision
// meshes, door transforms, UV2 and the shared stock materials unchanged.
internal sealed class Walls126 : MonoBehaviour {
 readonly List<Mesh> visuals=new List<Mesh>();
 readonly Dictionary<(Material,int),Material> variants=new Dictionary<(Material,int),Material>();
 readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
 Material grain;
 Texture paint;
 int bricks,spalls,boards,faces,posts,slabs,sides,missed;

 void OnDestroy(){
  foreach(var m in visuals)if(m)Destroy(m);
  foreach(var m in variants.Values)if(m)Destroy(m);
 }

 // Wall-only overlays. Mortar and chipped plaster now live on the skin.
 // Debris on the ground, pipework and bricked-up apertures remain solid.
 static bool ObsoleteSpall(string k){
  return k.StartsWith("12_brick_",StringComparison.Ordinal)||
         k.StartsWith("47|break-",StringComparison.Ordinal)||
         k.StartsWith("48|loading|",StringComparison.Ordinal)||
         k.StartsWith("73|failure-pier|",StringComparison.Ordinal)||
         k.StartsWith("78|lintel-exposed|",StringComparison.Ordinal)||
         k.StartsWith("84|Осыпь фасадов|",StringComparison.Ordinal);
 }

 static bool Detached(string k){
  // The chipped wall patches and the bricked-up entrance 1:33-07 already
  // have 4 m UVs (16 clay units across). Keep their continuous bonded courses.
  if(k=="2:38-16|2:38|part")return true;
  return k.EndsWith("|brick",StringComparison.Ordinal)&&
   !k.StartsWith("46|outer",StringComparison.Ordinal)&&
   !k.StartsWith("47|housing-",StringComparison.Ordinal)&&
   !k.StartsWith("47|street-",StringComparison.Ordinal)&&
   !k.StartsWith("48|block-",StringComparison.Ordinal)&&
   !k.StartsWith("63|district-",StringComparison.Ordinal)&&
   !k.StartsWith("73|far-",StringComparison.Ordinal);
 }

 static bool Timber(string k){
  return (k=="Cube"||k.EndsWith("|board",StringComparison.Ordinal)||
          k.StartsWith("13_board_",StringComparison.Ordinal)||
          k.StartsWith("12_board_",StringComparison.Ordinal)||
          k.StartsWith("14_board_",StringComparison.Ordinal))&&
          !k.StartsWith("47|housing-",StringComparison.Ordinal)&&
          !k.StartsWith("48|block-",StringComparison.Ordinal);
 }

 // Six slabs abut continuous masonry at every perimeter face. Their vertical
 // returns coincide with the outer finish at y=.29..45. The central corridor
 // has exposed risers, and the staircase has an inner opening: retain both.
 static bool Raised(string k){
  switch(k){
   case "1:05|1:05|floor":case "1:06|1:06|floor":case "1:07|1:07|floor":
   case "1:08|1:08|floor":case "1:09|1:09|floor":case "1:Л4|1:Л4|floor":return true;
   default:return false;
  }
 }

 Mesh Visual(Mesh m){
  var copy=Instantiate(m);copy.name=m.name;copy.hideFlags=HideFlags.DontSave;
  visuals.Add(copy);return copy;
 }

 void Slab(MeshFilter f,Mesh m){
  if(!m.isReadable||m.subMeshCount!=1){missed++;return;}
  var p=m.vertices;var t=m.triangles;
  var keep=new List<int>(t.Length);
  Matrix4x4 mat=f.transform.localToWorldMatrix;
  for(int j=0;j<t.Length;j+=3){
   Vector3 a=mat.MultiplyPoint3x4(p[t[j]]),b=mat.MultiplyPoint3x4(p[t[j+1]]),c=mat.MultiplyPoint3x4(p[t[j+2]]);
   var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
   if(Mathf.Abs(lo.y-.29f)<.001f&&Mathf.Abs(hi.y-.45f)<.001f&&
      (hi.x-lo.x<.001f&&hi.z-lo.z>5.9f||hi.z-lo.z<.001f&&hi.x-lo.x>5.9f))continue;
   keep.Add(t[j]);keep.Add(t[j+1]);keep.Add(t[j+2]);
  }
  if(t.Length-keep.Count!=24){missed++;return;}
  var copy=Visual(m);copy.SetTriangles(keep,0,false);f.sharedMesh=copy;
  sides+=(t.Length-keep.Count)/6;slabs++;
 }

 // Map each complete plank face along its long axis. The plank branch in
 // PassageSurface uses U * .285 + 12/512 inside a 256 texel strip.
 // Keep both ends well inside one strip, even on the 2.81 m leaning gate.
 bool FitBoards(MeshFilter f,Mesh m){
  if(!m.isReadable||m.subMeshCount!=1)return false;
  var p=m.vertices;var uv=m.uv;var t=m.triangles;
  if(p.Length%4!=0||t.Length!=p.Length/4*6||uv.Length!=p.Length)return false;
  for(int i=0,j=0;i<p.Length;i+=4,j+=6){
   if(t[j]!=i||t[j+1]!=i+1||t[j+2]!=i+2||t[j+3]!=i||t[j+4]!=i+2||t[j+5]!=i+3)return false;
   float x=(p[i+1]-p[i]).magnitude, y=(p[i+3]-p[i]).magnitude;
   float u=Mathf.Min(1.48f,Mathf.Max(x,y)*.72f),v=Mathf.Min(.246f,Mathf.Min(x,y)*.92f);
   var xstep=x>=y?new Vector2(u,0):new Vector2(0,v);
   var ystep=x>=y?new Vector2(0,v):new Vector2(-u,0);
   var start=x>=y?Vector2.zero:new Vector2(u,0);
   uv[i]=start;uv[i+1]=start+xstep;uv[i+2]=start+xstep+ystep;uv[i+3]=start+ystep;
  }
  var copy=Visual(m);copy.uv=uv;copy.RecalculateTangents();f.sharedMesh=copy;
  faces+=p.Length/4;
  return true;
 }

 // The old stock layer mapped a pile of junk to the upright beside OK034.
 // Keep the original metal normals and use a continuous painted finish.
 void Finish(MeshRenderer r,Material source,int kind){
  if(!variants.TryGetValue((source,kind),out var m)){
   m=new Material(source){name=source.name,hideFlags=HideFlags.HideAndDontSave};
   variants.Add((source,kind),m);
   if(kind==3){
    foreach(var key in new[]{"_MainTex","_Relief","_Rough"})m.SetTexture(key,grain.GetTexture(key));
   }
   if(kind==4)m.mainTexture=paint;
   m.SetFloat("_Role28",kind==1?-1f:kind==2?-2f:kind==4?4f:0f);
   // Suppress secondary *atlases* on small parts, not the physical relief
   // of the fitted clay, wood, or metal underneath.
   m.SetFloat("_Wear28",0f);m.SetFloat("_Depth28",0f);
  }
  r.sharedMaterial=m;
  if(!r.HasPropertyBlock())return;
  r.GetPropertyBlock(block);
  float role=m.GetFloat("_Role28");
  // Facade124 explicitly preserves a wider mortar bed on the west arch.
  if(kind==1&&block.GetFloat("_Role28")==-1.25f)role=-1.25f;
  block.SetFloat("_Role28",role);block.SetFloat("_Wear28",0f);block.SetFloat("_Depth28",0f);
  if(kind==3)foreach(var key in new[]{"_MainTex","_Relief","_Rough"})block.SetTexture(key,m.GetTexture(key));
  if(kind==4)block.SetTexture("_MainTex",m.mainTexture);
  r.SetPropertyBlock(block);
 }

 internal static string Install(GameObject root){
  if(root.GetComponent<Walls126>())return "Walls126 already fitted";
  return root.AddComponent<Walls126>().Apply(root);
 }

 string Apply(GameObject root){
  var renderers=root.GetComponentsInChildren<MeshRenderer>();
  foreach(var r in renderers){
   var m=r.sharedMaterial;
   if(!m||m.shader.name!="Passage/Faceted"||!m.mainTexture)continue;
   if(m.name=="wood"&&m.mainTexture.name=="wood")grain=m;
   if(!paint&&m.name=="iron"&&m.mainTexture.name=="iron")paint=m.mainTexture;
   var rust=m.GetTexture("_Aggregate28");
   if(rust&&rust.name=="Lighthouse_Metal_Rust Blue")paint=rust;
  }
  foreach(var r in renderers){
   var m=r.sharedMaterial;
   if(!m||!r.enabled||r.isPartOfStaticBatch||m.shader.name!="Passage/Faceted"||
      !r.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh)continue;
   var mesh=f.sharedMesh;
   string k=mesh.name;
   if(ObsoleteSpall(k)&&!f.GetComponent<Collider>()){
    r.enabled=false;spalls++;continue;
   }
   if(Raised(k)){Slab(f,mesh);continue;}
   if(m.name=="brick"&&Detached(k)){
    Finish(r,m,1);bricks++;
   }else if(m.name=="board"&&Timber(k)){
    if(FitBoards(f,mesh))Finish(r,m,2);
    else if(grain)Finish(r,m,3);
    else {missed++;continue;}
    boards++;
   }else if(k.EndsWith("|cast",StringComparison.Ordinal)){
    var tex=m.mainTexture;
    if(r.HasPropertyBlock()){r.GetPropertyBlock(block);tex=block.GetTexture("_MainTex")??tex;}
    if(!tex||tex.name!="scrap_d")continue;
    if(!paint){missed++;continue;}
    Finish(r,m,4);posts++;
   }
  }
  return $"Walls126 bricks={bricks} integratedSpalls={spalls} boards={boards} faces={faces} posts={posts} slabs={slabs} sides={sides} missed={missed}";
 }
}
