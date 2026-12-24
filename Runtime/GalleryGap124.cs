using System;
using System.Collections.Generic;
using UnityEngine;

// Only the eastern elevated link. Curtain84 stretched the masonry openings
// and the window profiles by different amounts. Join each standing jamb
// to its own reveal, irrespective of how much glazing has survived.
internal sealed class GalleryGap124 : MonoBehaviour {
 static readonly Vector3 Origin=new Vector3(-5.94f,0f,-6.475f);
 static readonly Vector3 Run=new Vector3(-2.06f,0f,3.43f).normalized;
 static readonly Vector3 Across=new Vector3(3.43f,0f,2.06f).normalized;
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 static Vector3[] Survey(MeshFilter f){
  var v=f.sharedMesh.vertices;
  var world=f.transform.localToWorldMatrix;
  for(int i=0;i<v.Length;i++){
   var w=world.MultiplyPoint3x4(v[i])-Origin;
   v[i]=new Vector3(Vector3.Dot(w,Run),w.y,Vector3.Dot(w,Across));
  }
  return v;
 }
 sealed class Flashing {
  readonly List<Vector3> pos=new List<Vector3>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<int> ix=new List<int>();
  public int count;
  // A folded cover with a small chamfer. Its broad face sits slightly
  // behind the weather face of the frame. Both ends enter the existing
  // sill and header, and the long edges have 14 mm of concealed lap.
  public void Add(float a,float b,float depth,float bottom,float top){
   float left=Mathf.Min(a,b)-.014f,right=Mathf.Max(a,b)+.014f;
   float near=depth-.05f,far=depth+.05f;
   const float r=.005f;
   var ring=new[]{
    new Vector2(left+r,near),new Vector2(right-r,near),
    new Vector2(right,near+r),new Vector2(right,far-r),
    new Vector2(right-r,far),new Vector2(left+r,far),
    new Vector2(left,far-r),new Vector2(left,near+r)};
   Vector3 At(Vector2 p,float y)=>Run*p.x+Across*p.y+Vector3.up*y;
   float u=left;
   for(int i=0;i<8;i++){
    var p=ring[i];var q=ring[(i+1)%8];
    int start=pos.Count;
    float next=u+Vector2.Distance(p,q);
    pos.Add(At(p,bottom));pos.Add(At(q,bottom));pos.Add(At(q,top));pos.Add(At(p,top));
    uv.Add(new Vector2(u,bottom));uv.Add(new Vector2(next,bottom));
    uv.Add(new Vector2(next,top));uv.Add(new Vector2(u,top));u=next;
    ix.Add(start);ix.Add(start+1);ix.Add(start+2);
    ix.Add(start);ix.Add(start+2);ix.Add(start+3);
   }
   for(int cap=0;cap<2;cap++){
    int start=pos.Count;
    for(int i=0;i<8;i++){
     var pt=ring[cap==1?i:7-i];
     pos.Add(At(pt,cap==1?top:bottom));uv.Add(pt);
    }
    for(int i=1;i<7;i++){ix.Add(start);ix.Add(start+i);ix.Add(start+i+1);}
   }
   count++;
  }
  public Mesh Finish(string name){
   var mesh=new Mesh{name=name,hideFlags=HideFlags.DontSave};
   mesh.SetVertices(pos);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);
   mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
   return mesh;
  }
 }
 internal static string Install(GameObject root){
  if(root.GetComponent<GalleryGap124>())return "P124 gallery already fitted";
  var windows=new MeshFilter[8];
  MeshFilter skin=null;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   var m=f.sharedMesh;
   if(!m||!m.isReadable||m.subMeshCount!=1)continue;
   string key=m.name;
   if(key=="2:Г3|2:Г3|skin"){skin=f;continue;}
   if(key.Length<6||!key.StartsWith("ОК",StringComparison.Ordinal)||
      !key.EndsWith("|2:Г3|window",StringComparison.Ordinal))continue;
   if(int.TryParse(key.Substring(2,3),out int id)&&id>=94&&id<=101)windows[id-94]=f;
  }
  if(!skin)return "P124 gallery skin unavailable";
  var owner=root.AddComponent<GalleryGap124>();
  var wall=Survey(skin);
  int total=0;
  float min=1f,max=0f;
  for(int face=0;face<2;face++){
   // The nominal frame planes select the side only. Measure each gap
   // against the outermost full-height upright, not the projecting sill.
   float plane=face==0?0f:-3.72f;
   var strip=new Flashing();
   MeshRenderer source=null;
   for(int bay=0;bay<4;bay++){
    var f=windows[face*4+bay];
    if(!f||!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||!r.sharedMaterial)continue;
    var p=Survey(f);var indices=f.sharedMesh.GetTriangles(0);
    float centre=4f*(1-bay);
    for(int sign=-1;sign<=1;sign+=2){
     float jamb=float.NegativeInfinity,reveal=float.NegativeInfinity;
     float low=99f,high=-99f,loZ=99f,hiZ=-99f;
     for(int j=0;j<indices.Length;j+=3){
      Vector3 a=p[indices[j]],b=p[indices[j+1]],c=p[indices[j+2]];
      var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
      if(lo.y>=4.865f||hi.y<=8.24f||hi.x-lo.x>=.115f)continue;
      for(int k=0;k<3;k++){
       var q=p[indices[j+k]];
       if(Mathf.Abs((q.x-centre)*sign-1.734f)>.04f||Mathf.Abs(q.z-plane)>.1f)continue;
       jamb=Mathf.Max(jamb,q.x*sign);
       low=Mathf.Min(low,q.y);high=Mathf.Max(high,q.y);
       loZ=Mathf.Min(loZ,q.z);hiZ=Mathf.Max(hiZ,q.z);
      }
     }
     foreach(var q in wall){
      if(Mathf.Abs(q.z-plane)>.04f||q.y<4.79f||q.y>8.31f||
         Mathf.Abs((q.x-centre)*sign-1.865f)>.03f)continue;
      reveal=Mathf.Max(reveal,q.x*sign);
     }
     if(high-low<3.3f||hiZ-loZ<.1f||float.IsInfinity(reveal))continue;
     float gap=reveal-jamb;
     if(gap<.035f||gap>.18f)continue;
     // Two independent steel profiles bound the reveal. At close range
     // the inner glazing stop is separated from the 69 mm upright by
     // another 32 mm. Continue the same return behind both profiles.
     strip.Add(sign*(jamb-.102f),sign*reveal,(loZ+hiZ)*.5f,low-.012f,high+.012f);
     min=Mathf.Min(min,gap);max=Mathf.Max(max,gap);source=r;
    }
   }
   if(strip.count==0)continue;
   var mesh=strip.Finish("Gallery124|2:Г3|jamb-"+face);
   owner.owned.Add(mesh);
   var go=new GameObject(mesh.name){layer=source.gameObject.layer};
   go.transform.SetParent(root.transform,false);
   go.transform.SetPositionAndRotation(Origin,Quaternion.identity);
   go.AddComponent<MeshFilter>().sharedMesh=mesh;
   go.AddComponent<MeshRenderer>().sharedMaterial=source.sharedMaterial;
   total+=strip.count;
  }
  return $"P124 gallery jambs={total}/16 sides={owner.owned.Count} gap_mm={(total>0?min*1000f:0f):F1}..{max*1000f:F1}";
 }
}
