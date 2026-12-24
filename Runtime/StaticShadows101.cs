using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using EFT.Interactive;

// For fixed, opaque architecture only. All Faceted materials have the same
// two-sided shadow pass. The only clipping in this pass is in world space.
// The full mesh stays available for local lights and the pre-raid scene.
internal sealed class StaticShadows101 : IDisposable {
 sealed class Block {
  public readonly List<MeshRenderer> parts=new List<MeshRenderer>();
  public readonly List<Vector3> coords=new List<Vector3>();
  public readonly List<int> indices=new List<int>();
  public readonly List<(int first,int end)> covers=new List<(int,int)>();
  public readonly Dictionary<Vector3,int> ids=new Dictionary<Vector3,int>();
  public int input;
  public void Add(MeshRenderer r,Mesh m,List<Vector3> vs,List<int> ix,List<int> remap){
   m.GetVertices(vs);m.GetTriangles(ix,0);remap.Clear();
   var matrix=r.localToWorldMatrix;
   foreach(var vert in vs){
    Vector3 p=matrix.MultiplyPoint3x4(vert);
    if(!ids.TryGetValue(p,out int id)){
     id=coords.Count;ids.Add(p,id);coords.Add(p);
    }
    remap.Add(id);
   }
   int first=indices.Count;
   for(int i=0;i<ix.Count;i++)indices.Add(remap[ix[i]]);
   if(Sun108.Cover(r))covers.Add((first,indices.Count));
   input+=vs.Count; parts.Add(r);
  }
 }
 readonly List<MeshRenderer> originals=new List<MeshRenderer>();
 readonly List<ShadowCastingMode> modes=new List<ShadowCastingMode>();
 readonly List<MeshRenderer> combined=new List<MeshRenderer>();
 readonly List<Mesh> owned=new List<Mesh>();
 readonly Sun108 sunlight=new Sun108();
 internal string SunStats=>sunlight.Summary;
 internal int Objects=>originals.Count;
 internal int Cells=>combined.Count;
 internal HashSet<MeshRenderer> Sources102()=>new HashSet<MeshRenderer>(originals);
 public int Input,Output;
 public StaticShadows101(GameObject root){
  var groups=new Dictionary<(int layer,int x,int y,int z),Block>();
  var vs=new List<Vector3>();var ix=new List<int>();var remap=new List<int>();
  try{
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
    if(!r.enabled || r.forceRenderingOff || r.isPartOfStaticBatch || r.gameObject.layer==22 ||
       r.shadowCastingMode==ShadowCastingMode.Off || r.shadowCastingMode==ShadowCastingMode.ShadowsOnly ||
       !r.sharedMaterial || r.sharedMaterial.shader.name!="Passage/Faceted" ||
       !r.TryGetComponent<MeshFilter>(out var f) || !f.sharedMesh || !f.sharedMesh.isReadable ||
       f.sharedMesh.subMeshCount!=1 || f.sharedMesh.GetTopology(0)!=MeshTopology.Triangles ||
       r.HasPropertyBlock() || r.GetComponentInParent<Door>() || r.GetComponentInParent<Animator>() ||
       r.GetComponentInParent<LODGroup>() || r.GetComponentInParent<Rigidbody>())continue;
    var box=r.bounds;
    // Do not absorb small pieces controlled by District93's dynamic distances.
    var size=box.size;
    if(Mathf.Max(size.x,Mathf.Max(size.y,size.z))<=3.9f || box.center.sqrMagnitude>140*140)continue;
    Vector3 c=box.center;
    var key=(r.gameObject.layer,Mathf.FloorToInt(c.x/9),Mathf.FloorToInt((c.y+.2f)/4.3f),Mathf.FloorToInt(c.z/9));
    if(!groups.TryGetValue(key,out var block))groups[key]=block=new Block();
    block.Add(r,f.sharedMesh,vs,ix,remap);
   }
   foreach(var b in groups.Values){
    if(b.parts.Count<3 || b.coords.Count==0 || b.indices.Count==0)continue;
    var first=b.parts[0];
    var mesh=new Mesh{name="Passage101 static depth"};
    owned.Add(mesh);
    if(b.coords.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
    mesh.SetVertices(b.coords);mesh.SetTriangles(b.indices,0,true);
    // Vertices are in world space. Keep the transform identity after parenting.
    var go=new GameObject("Depth101"){layer=first.gameObject.layer};
    go.transform.SetParent(root.transform,true);
    var filter=go.AddComponent<MeshFilter>();
    filter.sharedMesh=mesh;
    if(b.covers.Count!=0)sunlight.Prepare(filter,b.coords,b.indices,b.covers,owned);
    var caster=go.AddComponent<MeshRenderer>();
    combined.Add(caster);
    caster.enabled=false;
    caster.sharedMaterial=first.sharedMaterial;
    caster.shadowCastingMode=ShadowCastingMode.ShadowsOnly;
    caster.receiveShadows=false;caster.lightProbeUsage=LightProbeUsage.Off;
    caster.reflectionProbeUsage=ReflectionProbeUsage.Off;
    caster.allowOcclusionWhenDynamic=false;
    mesh.UploadMeshData(true);
    foreach(var item in b.parts){
     originals.Add(item);modes.Add(item.shadowCastingMode);
    }
    Input+=b.input;Output+=b.coords.Count;
   }
   // Commit after every cell is ready. Do not mix the two sets of casters.
   foreach(var item in originals)item.shadowCastingMode=ShadowCastingMode.Off;
   foreach(var item in combined)item.enabled=true;
   sunlight.Start(root);
  }catch{Dispose();throw;}
 }
 public void Dispose(){
  sunlight.Dispose();
  for(int i=0;i<originals.Count;i++)if(originals[i])originals[i].shadowCastingMode=modes[i];
  foreach(var item in combined)if(item){item.enabled=false;UnityEngine.Object.Destroy(item.gameObject);}
  foreach(var mesh in owned)if(mesh)UnityEngine.Object.Destroy(mesh);
  owned.Clear();combined.Clear();originals.Clear();modes.Clear();
 }
}
