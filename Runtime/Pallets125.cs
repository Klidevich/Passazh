using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Single indoor pallets only. The original source also backs linked collision.
internal sealed class Pallets125 : MonoBehaviour {
 static readonly Dictionary<string,int> Targets=new Dictionary<string,int>{
  {"1:13-06|1:13|part",180},{"1:05-05|1:05|part",0},{"1:05-06|1:05|part",180},
  {"b:15-01|b:15|part",0},{"b:12-05|b:12|part",0},{"a:04-01|a:04|part",90},
  {"1:32-01|1:32|part",64},{"b:15-04|b:15|part",270}
 };
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}

 // Match the eight corners of each of the ten source cuboids, independently
 // of vertex order. A replaced or deformed mesh must fail this test.
 static bool Original(Mesh mesh,Matrix4x4 toMM){
  if(!mesh.isReadable||mesh.vertexCount!=360||mesh.subMeshCount!=1||mesh.GetIndexCount(0)!=360)return false;
  int[] mask=new int[10];
  foreach(V v in mesh.vertices){
   V p=toMM.MultiplyPoint3x4(v);
   bool deck=Mathf.Abs(p.x)>585;
   int slot=deck?Mathf.RoundToInt(p.z/117f):Mathf.RoundToInt(p.x/500f);
   if(Mathf.Abs(slot)>(deck?3:1))return false;
   p-=deck?new V(0,200,slot*117f):new V(slot*500f,90,0);
   V half=deck?new V(600,20,49.5f):new V(68,90,410);
   if(Mathf.Abs(Mathf.Abs(p.x)-half.x)>2||Mathf.Abs(Mathf.Abs(p.y)-half.y)>2||
      Mathf.Abs(Mathf.Abs(p.z)-half.z)>2)return false;
   mask[slot+(deck?6:1)]|=1<<((p.x>0?1:0)+(p.y>0?2:0)+(p.z>0?4:0));
  }
  foreach(int m in mask)if(m!=255)return false;
  return true;
 }

 sealed class Timber {
  readonly List<V> points=new List<V>();
  readonly List<int> indices=new List<int>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<Color32> colors=new List<Color32>();
  float offset;
  void Face(Color tint,params V[] ring){
   V n=V.Cross(ring[1]-ring[0],ring[2]-ring[0]).normalized;
   int first=points.Count;
   tint.a=1;
   foreach(V p in ring){
    Vector2 q=Mathf.Abs(n.y)>.62f?new Vector2(p.x,p.z):
              Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);
    points.Add(p);colors.Add(tint);uv.Add(q*.0013f+new Vector2(offset,offset*.57f));
   }
   for(int i=2;i<ring.Length;i++){indices.Add(first);indices.Add(first+i-1);indices.Add(first+i);}
  }
  void Strip(V[] a,V[] b,Color c){
   for(int i=0;i<a.Length;i++){
    int j=(i+1)%a.Length;
    Face(c,a[i],a[j],b[j],b[i]);
   }
  }
  static V[] Ring(float x,float y,float z,float w,float d,float r){
   float l=x-w*.5f,h=x+w*.5f,f=z-d*.5f,b=z+d*.5f;
   return new[]{new V(l+r,y,f),new V(l,y,f+r),new V(l,y,b-r),new V(l+r,y,b),
    new V(h-r,y,b),new V(h,y,b-r),new V(h,y,f+r),new V(h-r,y,f)};
  }
  void Board(Color c,float x,float z,float low,float top,float w,float d,int seed){
   offset=.17f*seed;
   float r=6+seed%6;
   var a=Ring(x,low,z,w-6,d-6,r-2);
   var b=Ring(x,low+3,z,w,d,r);
   var e=Ring(x,top-3,z,w,d,r);
   var f=Ring(x,top,z,w-6,d-6,r-2);
   Strip(a,b,c*.86f);Strip(b,e,c*.94f);Strip(e,f,c);
   Array.Reverse(a);Face(c*.8f,a);Face(c,f);
  }
  void Head(float x,float z){
   var c=new Color(.245f,.224f,.19f);
   V[] a=new V[6],b=new V[6];
   for(int i=0;i<6;i++){
    float angle=Mathf.PI*i/3;
    a[i]=new V(x+7*Mathf.Sin(angle),218,z+7*Mathf.Cos(angle));
    b[i]=a[i]+V.up*4;
   }
   Strip(a,b,c);Face(c,b);
  }
  internal int Fill(Mesh dst,Matrix4x4 mat,Color wood,int seed){
   for(int j=-1;j<=1;j++){
    Board(wood*.87f,0,344*j,0,27,1180,132,seed++);
    Board(wood*.94f,500*j,0,146,180,136,820,seed++);
    for(int k=-1;k<=1;k++)Board(wood*.79f,500*j,344*k,27,146,132,129,seed++);
   }
   for(int k=-3;k<=3;k++){
    float z=117.14f*k;
    Board(wood*(.93f+.026f*(seed%5)),0,z,180,220,1200,98.4f,seed++);
    for(int j=-1;j<=1;j++)Head(500*j+(seed%5-2)*4,z+(seed%3-1)*8);
   }
   for(int i=0;i<points.Count;i++)points[i]=mat.MultiplyPoint3x4(points[i]);
   dst.SetVertices(points);dst.SetColors(colors);dst.SetUVs(0,uv);dst.SetTriangles(indices,0);
   dst.RecalculateNormals();dst.RecalculateTangents();dst.RecalculateBounds();
   return indices.Count/3;
  }
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Pallets125>(out var existing))return "Pallets125 present="+existing.owned.Count;
  var owner=root.AddComponent<Pallets125>();
  int count=0,triangles=0,errors=0;
  var seen=new HashSet<string>();
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   Mesh src=f.sharedMesh;
   if(!src||src.vertexCount!=360||!Targets.TryGetValue(src.name,out int yaw))continue;
   if(!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch||!r.sharedMaterial)continue;
   try{
    Bounds bounds=r.bounds;
    V p=bounds.center;p.y=bounds.min.y;
    Matrix4x4 mat=f.transform.worldToLocalMatrix*Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),V.one*.001f);
    if(!Original(src,mat.inverse)||!seen.Add(src.name))continue;
    var c=src.colors32;
    Color wood=c.Length==360?(Color)c[0]:new Color(.74f,.53f,.34f);
    var dst=new Mesh{name=src.name,hideFlags=HideFlags.DontSave};
    owner.owned.Add(dst);
    triangles+=new Timber().Fill(dst,mat,wood,src.name[3]+src.name[6]);
    f.sharedMesh=dst;count++;
   }catch(Exception e){Debug.LogWarning("Pallets125 "+src.name+" "+e.Message);errors++;}
  }
  return $"Pallets125 replaced={count} skipped={Targets.Count-count} triangles={triangles} errors={errors}";
 }
}
