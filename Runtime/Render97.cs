using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using EFT.Interactive;

// Static batches retain per-renderer bounds, lightmap data and visibility in Unity.
// Only generated opaque architectural meshes belong here. Leave animated, disabled,
// shared EFT props and depth-sorted transparent geometry with their original renderers.
internal static class Render97 {
 internal static Texture2D Grain102(){
  if(!SystemInfo.SupportsTextureFormat(TextureFormat.R16))return null;
  const int width=2048;
  var table=new ushort[width*width];
  // Use the surface shader's lattice in a signed world-coordinate window.
  // Only the fine octaves wrap beyond 1024 cells. Keep all evaluations
  // scene-local and never substitute data for the van's alpha-tested mask.
  System.Threading.Tasks.Parallel.For(0,width,new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=4},y=>{
   float row=(y>=width/2?y-width:y)*97.93f;
   for(int x=0;x<width;x++){
    float key=(x>=width/2?x-width:x)*37.39f+row;
    float h=(float)Math.Sin(key)*4181.548f;
    table[y*width+x]=(ushort)((h-Math.Floor(h))*65535+.5);
   }
  });
  var tx=new Texture2D(width,width,TextureFormat.R16,false,true){
   name="Passage grain 102",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear,anisoLevel=0};
  tx.SetPixelData(table,0);tx.Apply(false,true);
  Shader.SetGlobalTexture("_PassageGrain102",tx);
  return tx;
 }
 // Keep the original material on moving objects and any geometry intersecting
 // the van cutout. Share a second instance across the remaining static users.
 internal sealed class Opaque109 : IDisposable {
  readonly Dictionary<Material,Material> copies=new Dictionary<Material,Material>();
  readonly List<(MeshRenderer renderer,Material[] original)> changed=new List<(MeshRenderer,Material[])>();
  internal string Summary=>$"opaque draws={changed.Count} shared variants={copies.Count}";
  internal void Split(List<MeshRenderer> fixedDraws,HashSet<Material> conflicts){
   foreach(var r in fixedDraws){
    var originals=r.sharedMaterials;
    Material[] assigned=null;
    for(int i=0;i<originals.Length;i++){
     var source=originals[i];
     if(!source||!conflicts.Contains(source))continue;
     if(!copies.TryGetValue(source,out var copy)){
      copy=new Material(source){name=source.name,hideFlags=HideFlags.HideAndDontSave};
      copy.DisableKeyword("PASSAGE_SOLID102");
      copy.DisableKeyword("PASSAGE_SIMPLE108");
      copy.EnableKeyword("PASSAGE_DRY109");
      copies.Add(source,copy);
     }
     if(assigned==null)assigned=(Material[])originals.Clone();
     assigned[i]=copy;
    }
    if(assigned==null)continue;
    changed.Add((r,originals));
    r.sharedMaterials=assigned;
   }
  }
  public void Dispose(){
   foreach(var entry in changed)if(entry.renderer)entry.renderer.sharedMaterials=entry.original;
   foreach(var m in copies.Values)if(m)UnityEngine.Object.Destroy(m);
   changed.Clear();copies.Clear();
  }
 }
 internal static Opaque109 Opaque;
 internal static List<Material> Solid102(GameObject root) {
  var fixedDraws=new List<MeshRenderer>();
  var possible=new HashSet<Material>();
  var keep=new HashSet<Material>();
  var block108=new HashSet<Material>();
  var cut=new Bounds(new Vector3(14.68f,1.52f,-10.77f),new Vector3(.6f,1.05f,2.1f));
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
   if(!r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Faceted")continue;
   bool preserve=r.bounds.Intersects(cut)||r.GetComponentInParent<Door>()||
      r.GetComponentInParent<Animator>()||r.GetComponentInParent<Rigidbody>();
   if(!preserve&&!r.isPartOfStaticBatch&&r.enabled&&!r.forceRenderingOff)fixedDraws.Add(r);
   foreach(var m in r.sharedMaterials)if(m&&m.shader.name=="Passage/Faceted")
   {
    (preserve?keep:possible).Add(m);
    if(r.HasPropertyBlock())block108.Add(m);
   }
  }
  Opaque=new Opaque109();
  Opaque.Split(fixedDraws,keep);
  possible.ExceptWith(keep);
  var result=possible.Where(m=>!m.IsKeywordEnabled("PASSAGE_SOLID102")).ToList();
  int count108=0;
  foreach(var m in result){
   bool plain=!block108.Contains(m)&&m.GetFloat("_Fragile")==0f&&m.GetFloat("_Patina")==0f&&
      m.GetFloat("_Wear28")==0f&&m.GetFloat("_Finish47")==0f;
   m.EnableKeyword(plain?"PASSAGE_SIMPLE108":"PASSAGE_SOLID102");
   if(plain)count108++;
  }
  Debug.Log("P108_SIMPLE mats="+count108);
  Debug.Log("P102_SOLID fast="+result.Count+" keep="+keep.Count);
  return result;
 }
 internal static Vector3[] Deck117;
 internal static string Prepare(GameObject root,bool diagnostics) {
  Deck117=null;
  int before=0,unreadable=0;long verts=0;
  var candidates=new List<GameObject>();
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
   if(!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch||!r.sharedMaterial ||
      r.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly ||
      r.sharedMaterial.shader.name!="Passage/Faceted"||!r.TryGetComponent<MeshFilter>(out var f)||
      !f.sharedMesh||f.sharedMesh.subMeshCount!=1)continue;
   if(r.GetComponentInParent<Door>() || r.GetComponentInParent<Animator>() || r.GetComponentInParent<LODGroup>())continue;
   r.allowOcclusionWhenDynamic=true;
   before++;
   var m=f.sharedMesh;
   if(!m.isReadable){unreadable++;continue;}
   if(diagnostics && (m.name.StartsWith("b:17-01|",StringComparison.Ordinal) ||
       (r.transform.parent && r.transform.parent.name.StartsWith("b:17-01 · ",StringComparison.Ordinal)))){
    // Save just the rendered triangles in world space before static batching
    // removes the original name. Never use the collision mesh as a substitute.
    var vertices=m.vertices;
    var matrix=r.localToWorldMatrix;
    Deck117=Array.ConvertAll(m.triangles,index=>matrix.MultiplyPoint3x4(vertices[index]));
   }
   if(m.vertexCount<3 || m.vertexCount>=65000 || r.HasPropertyBlock()||r.gameObject.layer==22)continue;
   candidates.Add(r.gameObject);verts+=m.vertexCount;
  }
  if(candidates.Count>1)StaticBatchingUtility.Combine(candidates.ToArray(),root);
  return "Passage97 eligible="+before+" unreadable="+unreadable+" combined="+candidates.Count(o=>o.GetComponent<MeshRenderer>().isPartOfStaticBatch)+" vertices="+verts;
 }
}
