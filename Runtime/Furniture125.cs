using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Furniture125 : MonoBehaviour {
 // Same flat-face and texture conventions as Props124Shapes.
 // Local dimensions in mm, matching the conventions of Equipment122.
 sealed partial class Shapes {
  readonly List<V> v=new List<V>();
  readonly List<int> idx=new List<int>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<Color32> color=new List<Color32>();
  static readonly Color Ink=new Color(.13f,.15f,.14f),Cast=new Color(.34f,.37f,.35f),
   Zinc=new Color(.69f,.70f,.63f),Steel=new Color(.48f,.53f,.52f),
   Paper=new Color(.98f,.91f,.74f),Enamel=new Color(.92f,.94f,.87f),
   Rust=new Color(.48f,.25f,.14f),Red=new Color(.76f,.24f,.13f),
   Blue=new Color(.22f,.43f,.57f),Wood=new Color(.74f,.51f,.31f),
   Brass=new Color(.83f,.62f,.34f),Teal=new Color(.27f,.52f,.47f);
  static V P(float x,float y,float z)=>new V(x,y,z);
  internal void Clear(){v.Clear();idx.Clear();uv.Clear();color.Clear();}
  internal int Fill(Mesh m,Matrix4x4 mat){
   for(int i=0;i<v.Count;i++)v[i]=mat.MultiplyPoint3x4(v[i]);
   m.SetVertices(v);m.SetUVs(0,uv);m.SetColors(color);m.SetTriangles(idx,0);
   m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
   return idx.Count/3;
  }
  void Point(V p,V n,Color c){
   v.Add(p);color.Add(c);
   uv.Add((Mathf.Abs(n.y)>.62f?new Vector2(p.x,p.z):
           Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y))*.0013f);
  }
  void Face(V a,V b,V c,V d,Color col,bool tri=false){
   int i=v.Count;
   var n=V.Cross(b-a,c-a).normalized;
   Point(a,n,col);Point(b,n,col);Point(c,n,col);
   idx.Add(i);idx.Add(i+1);idx.Add(i+2);
   if(tri)return;
   Point(d,n,col);idx.Add(i);idx.Add(i+2);idx.Add(i+3);
  }
  void Box(float x,float y,float z,float w,float h,float d,Color c){
   V a=P(x-w*.5f,y,z-d*.5f),b=a+V.right*w,f=V.forward*d,u=V.up*h;
   Face(a,a+u,b+u,b,c);Face(b+f,b+f+u,a+f+u,a+f,c);
   Face(a+f,a+f+u,a+u,a,c);Face(b,b+u,b+u+f,b+f,c);
   Face(a+u,a+u+f,b+u+f,b+u,c);Face(a,b,b+f,a+f,c);
  }
  void Tube(V a,V b,float r,float end,Color c,int n=16,bool caps=true){
   V axis=(b-a).normalized;
   V u=V.Cross(axis,Mathf.Abs(axis.z)<.87f?V.forward:V.right).normalized;
   V w=V.Cross(u,axis),last=u;
   for(int i=1;i<=n;i++){
    float angle=2*Mathf.PI*i/n;
    V q=i==n?u:u*Mathf.Cos(angle)+w*Mathf.Sin(angle);
    V p0=a+r*last,p1=b+end*last,p2=b+end*q,p3=a+r*q;
    Face(p0,p1,p2,p3,c);
    if(caps){Face(a,p0,p3,a,c,true);Face(b,p2,p1,b,c,true);}
    last=q;
   }
  }
  void Rod(V a,V b,float r,Color c,int n=10)=>Tube(a,b,r,r,c,n);
  void Disc(float y,float r,float h,Color c,int n=22)=>Rod(P(0,y,0),P(0,y+h,0),r,c,n);
  void Shell(float y,float r,float h,float top,Color c,int n=24)=>
   Tube(P(0,y,0),P(0,y+h,0),r,top,c,n,false);
  V At(float a,float y,float r)=>P(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r);
  void Hoop(float y,float r,float size,Color c,int n=24){
   for(int i=0;i<n;i++)Rod(At(2*Mathf.PI*i/n,y,r),At(2*Mathf.PI*(i+1)/n,y,r),size,c,6);
  }

 }
 static readonly Dictionary<string,(int count,float yaw)> targets=new Dictionary<string,(int,float)>{
  {"1:07-02",(180,180.0f)},
  {"1:12-05",(216,0.0f)},
  {"1:12-06",(216,180.0f)},
  {"1:14-07",(360,180.0f)},
  {"1:17-02",(360,90.0f)},
  {"1:17-03",(360,180.0f)},
  {"1:17-04",(360,270.0f)},
  {"1:18-02",(180,90.0f)},
  {"1:23-01",(288,90.0f)},
  {"2:23-01",(288,270.0f)},
  {"2:24-01",(288,0.0f)},
  {"2:28-07",(288,10.0f)},
  {"2:37-06",(216,126.0f)},
  {"a:04-05",(216,180.0f)},
  {"a:08-03",(180,90.0f)},
  {"a:15-04",(180,270.0f)},
  {"a:18-04",(216,90.0f)},
  {"b:01-06",(288,180.0f)},
  {"b:36-01",(216,190.5f)},
  {"b:36-02",(216,96.0f)},
  {"b:39-02",(504,166.6f)},
  {"b:40-04",(684,321.5f)},
  {"1:01-01",(360,180.0f)},
  {"1:07-01",(360,0.0f)},
  {"2:01-05",(360,180.0f)},
  {"2:26-05",(360,242.5f)},
  {"2:Г1-04",(360,173.0f)},
  {"a:14-03",(360,0.0f)},
  {"a:18-03",(360,0.0f)},
  {"b:01-04",(360,0.0f)},
  {"b:04-06",(360,0.0f)},
  {"b:05-04",(360,270.0f)},
  {"b:07-03",(360,0.0f)},
  {"b:08-04",(360,0.0f)},
  {"b:09-05",(360,180.0f)},
  {"b:19-04",(360,90.0f)},
  {"b:22-05",(360,180.0f)},
  {"b:28-02",(360,90.0f)},
  {"b:40-01",(360,234.0f)},
  {"b:35-01",(396,8.4f)},
  {"b:35-02",(396,96.0f)},
 };
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Furniture125>(out var existing))return "Furniture125 present="+existing.owned.Count;
  var owner=root.AddComponent<Furniture125>();
  var pending=new HashSet<string>(targets.Keys);
  int parts=0,suspended=0,triangles=0,errors=0;
  var shape=new Shapes();
  foreach(var filter in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=filter.sharedMesh;
   if(!src||src.subMeshCount!=1)continue;
   string key=src.name;
   bool top=key.EndsWith("|top",StringComparison.Ordinal);
   if(!top&&!key.EndsWith("|part",StringComparison.Ordinal))continue;
   string id=key.Substring(0,key.IndexOf('|'));
   if(!pending.Contains(id)||!targets.TryGetValue(id,out var spec)||src.vertexCount!=spec.count||
      !filter.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   try{
    var bounds=r.bounds;
    V origin=bounds.center;origin.y=bounds.min.y;
    var rot=Quaternion.Euler(0,spec.yaw,0);
    // The asymmetric tripod feet were originally modelled slightly above the landing.
    if(id.StartsWith("1:17-",StringComparison.Ordinal))
     origin-=rot*new V(.0485f,id=="1:17-03"?.010f:.011f,0f);
    shape.Clear();
    if(top)shape.Service(id,bounds.size.y*1000f);
    else if(!shape.Part(id))continue;
    var matrix=filter.transform.worldToLocalMatrix*Matrix4x4.TRS(origin,rot,V.one*.001f);
    var mesh=new Mesh{name=key,hideFlags=HideFlags.DontSave};
    owner.owned.Add(mesh);
    triangles+=shape.Fill(mesh,matrix);
    // Physics and linked interactables keep the authored mesh and original transform.
    filter.sharedMesh=mesh;
    Props122.Track(r);
    pending.Remove(id);
    if(top)suspended++;else parts++;
   }catch(Exception e){if(++errors<3)Debug.LogWarning("Furniture125 "+id+" "+e);}
  }
  return $"Furniture125 parts={parts}/24 suspended={suspended}/17 triangles={triangles} errors={errors} skipped={string.Join(",",pending)}";
 }
}
