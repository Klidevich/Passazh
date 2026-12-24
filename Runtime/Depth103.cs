using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using EFT.Interactive;

// Prime the deferred depth buffer with the same large opaque triangles.
// No texture, colour output, shadow, probe, gameplay or collision work.
internal sealed class Depth103:IDisposable {
 Mesh mesh;
 GameObject go;
 Material mat;
 public int Count{get;private set;}
 public Depth103(GameObject root) {
  try {
   var cut=new Bounds(new Vector3(14.68f,1.52f,-10.77f),new Vector3(.65f,1.2f,2.1f));
   var verts=new List<Vector3>();var indices=new List<int>();
   var temp=new List<Vector3>();var tris=new List<int>();
   var ids=new Dictionary<Vector3,int>();
   int Index(Vector3 at){
    if(ids.TryGetValue(at,out var id))return id;
    id=verts.Count;verts.Add(at);ids.Add(at,id);return id;
   }
   Shader pass=null;
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
    if(r.gameObject.layer!=11||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch||
       r.shadowCastingMode==ShadowCastingMode.ShadowsOnly||r.bounds.Intersects(cut)||
       !(r.name=="wall"||r.name=="skin"||r.name=="roof"||r.name=="soffit")||
       r.GetComponentInParent<Door>()||r.GetComponentInParent<LODGroup>()||r.GetComponentInParent<Rigidbody>()||
       r.GetComponentInParent<Animator>()||r.HasPropertyBlock()||
       !r.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh)continue;
    var material=r.sharedMaterial;
    if(!material||!material.shader||material.shader.name!="Passage/Faceted"||
       material.renderQueue>2450)continue;
    if(!pass)pass=material.shader.GetDependency("PassageDepth103")??Shader.Find("Hidden/Passage/Depth103");
    if(!pass||!pass.isSupported||pass.name!="Hidden/Passage/Depth103")return;
    var m=f.sharedMesh;
    if(!m.isReadable||m.subMeshCount!=1||m.GetTopology(0)!=MeshTopology.Triangles)continue;
    m.GetVertices(temp);m.GetTriangles(tris,0);
    var world=r.localToWorldMatrix;
    for(int i=0;i<temp.Count;i++)temp[i]=world.MultiplyPoint3x4(temp[i]);
    for(int i=0;i+2<tris.Count;i+=3){
     var a=temp[tris[i]];var b=temp[tris[i+1]];var c=temp[tris[i+2]];
     if(Vector3.Cross(b-a,c-a).sqrMagnitude<.055f)continue;
     indices.Add(Index(a));indices.Add(Index(b));indices.Add(Index(c));
    }
   }
   if(indices.Count==0||!pass)return;
   mesh=new Mesh{name="Passage103 opaque depth"};
   if(verts.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
   mesh.SetVertices(verts);mesh.SetTriangles(indices,0);mesh.UploadMeshData(true);
   mat=new Material(pass){name="Passage103 depth",renderQueue=1900};
   go=new GameObject("Passage103Depth"){layer=11};
   go.transform.SetParent(root.transform,true);
   go.AddComponent<MeshFilter>().sharedMesh=mesh;
   var caster=go.AddComponent<MeshRenderer>();
   caster.sharedMaterial=mat;caster.shadowCastingMode=ShadowCastingMode.Off;
   caster.receiveShadows=false;caster.lightProbeUsage=LightProbeUsage.Off;
   caster.reflectionProbeUsage=ReflectionProbeUsage.Off;
   caster.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
   Count=indices.Count/3;
  }catch{Dispose();throw;}
 }
 public void Dispose(){
  if(go){go.SetActive(false);UnityEngine.Object.Destroy(go);}
  if(mesh)UnityEngine.Object.Destroy(mesh);
  if(mat)UnityEngine.Object.Destroy(mat);
 }
}
