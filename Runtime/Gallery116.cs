using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Only mark open contours. Weld matching positions for adjacency, not for rendering.
// Corner data is local to our temporary render mesh. The collider is left untouched.
internal sealed class Gallery116 : IDisposable {
 readonly List<(MeshFilter filter, Mesh original, Mesh visual)> owned=new List<(MeshFilter,Mesh,Mesh)>();
 public string Attach(GameObject root){
  int edges=0, tested=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
   Mesh src=f.sharedMesh;
   if(!src || !src.name.EndsWith("|glass",StringComparison.Ordinal) || !src.name.StartsWith("ОК",StringComparison.Ordinal))continue;
   var r=f.GetComponent<MeshRenderer>();
   if(!r || !r.enabled || !r.sharedMaterial || r.sharedMaterial.shader.name!="Passage/Glazing63")continue;
   var c=r.bounds.center;
   if(c.y<4.2f||c.y>8.5f||c.x>1f||c.x< -32f||c.z< -20f||c.z>1f)continue;
   tested++;
   if(!src.isReadable || src.subMeshCount!=1 || src.HasVertexAttribute(VertexAttribute.TexCoord2))continue;
   var v=src.vertices;var ix=src.triangles;
   if(ix.Length==0||ix.Length>65000)continue;
   var keys=new int[v.Length];
   var unique=new Dictionary<Vector3Int,int>();
   for(int i=0;i<v.Length;i++){
    var pos=Vector3Int.RoundToInt(v[i]*10000f);
    if(!unique.TryGetValue(pos,out int id)){id=unique.Count;unique.Add(pos,id);}
    keys[i]=id;
   }
   long Key(int a,int b){
    int i=keys[a],j=keys[b];
    return ((long)Math.Min(i,j)<<32)|(uint)Math.Max(i,j);
   }
   var counts=new Dictionary<long,int>();
   long Opposite(int start,int corner)=>Key(ix[start+(corner+1)%3],ix[start+(corner+2)%3]);
   for(int j=0;j<ix.Length;j+=3)for(int k=0;k<3;k++){
    long edge=Opposite(j,k);counts.TryGetValue(edge,out int n);counts[edge]=n+1;
   }
   var coords=new List<Vector4>(ix.Length);
   int open=0;
   for(int j=0;j<ix.Length;j+=3){
    var a=Vector4.one;
    for(int k=0;k<3;k++)if(counts[Opposite(j,k)]==1){a[k]=0f;open++;}
    for(int k=0;k<3;k++){var b=a;b[k]=1f;coords.Add(b);}
   }
   if(open==0)continue;
   T[] Corners<T>(T[] channel)=>channel.Length==v.Length?Array.ConvertAll(ix,i=>channel[i]):Array.Empty<T>();
   var m=new Mesh{name=src.name};
   m.vertices=Corners(v);m.normals=Corners(src.normals);m.uv=Corners(src.uv);
   if(src.HasVertexAttribute(VertexAttribute.TexCoord1))m.uv2=Corners(src.uv2);
   if(src.HasVertexAttribute(VertexAttribute.Tangent))m.tangents=Corners(src.tangents);
   if(src.HasVertexAttribute(VertexAttribute.Color))m.colors=Corners(src.colors);
   m.SetUVs(2,coords);
   for(int j=0;j<ix.Length;j++)ix[j]=j;
   m.triangles=ix;m.bounds=src.bounds;
   owned.Add((f,src,m));f.sharedMesh=m;edges+=open;
  }
  return $"Passage116 gallery sheets={owned.Count}/{tested} openEdges={edges}";
 }
 public void Dispose(){
  foreach(var e in owned){
   if(e.filter&&e.filter.sharedMesh==e.visual)e.filter.sharedMesh=e.original;
   if(e.visual)UnityEngine.Object.Destroy(e.visual);
  }
  owned.Clear();
 }
}
