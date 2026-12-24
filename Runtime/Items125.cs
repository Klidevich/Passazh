using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Small items from the original catalogue only. Run after Returns105 and Props124.
// No changes to object hierarchy, physics, lookup keys, light or loot components.
internal sealed partial class Items125 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 static readonly Dictionary<string,(int count,float yaw)> targets=new Dictionary<string,(int,float)>{
   {"a:01-02",(180,0f)},{"a:01-04",(180,28f)},{"a:01-06",(180,62f)},
   {"a:01-08",(180,90f)},{"a:01-12",(180,139f)},{"r:11-02",(180,0f)},
   {"r:08-03",(180,67.6f)},{"r:09-03",(180,119.5f)},{"r:13-03",(180,0f)},
   {"s:05-01",(36,0f)},{"b:33-01",(684,22f)},
  {"2:33-20",(252,349f)},
   {"s:18-08",(252,299f)},
  {"1:33-02",(252,97f)},
  {"1:33-03",(252,97f)},
  {"b:23-03",(36,90.0f)},
  {"r:07-27",(36,344f)},
  {"1:29-06",(252,346f)},
  {"a:01-17",(252,0f)},
  {"a:16-03",(360,90.0f)},
  {"a:16-04",(360,0.0f)},
  {"a:16-06",(180,90.0f)},
  {"b:11-04",(396,270.0f)},
  {"b:17-06",(576,0f)},
  {"b:27-04",(180,0f)},
  {"b:27-05",(180,0f)},
  {"b:27-06",(180,0f)},
  {"b:27-07",(180,0f)},
  {"b:27-08",(612,0f)},
  {"b:23-01",(144,90.0f)},
  {"1:33-04",(396,7f)},
  {"s:29-13",(396,90.0f)},
  {"b:36-06",(396,284.0f)},
  {"2:02-02",(396,270.0f)},
  {"2:20-07",(396,270.0f)},
  {"b:09-04",(396,270.0f)},
  {"a:02-05",(396,90.0f)},
  {"b:35-05",(396,284.0f)},
  {"b:17-09",(396,0.0f)},
  {"1:30-05",(396,313.5f)},
  {"a:09-05",(396,90.0f)},
  {"b:18-04",(396,90.0f)},
  {"1:26-12",(252,9f)},
  {"b:21-03",(1116,90.0f)},
  {"b:17-07",(324,0f)},
  {"a:15-05",(396,270.0f)},
  {"1:31-05",(396,234.0f)},
  {"2:37-03",(396,126.0f)},
  {"1:35-07",(396,126.0f)},
  {"2:29-01",(396,20.0f)},
  {"1:09-05",(396,180.0f)},
  {"1:20-06",(396,0.0f)},
 };
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Items125>(out var previous))return "Items125 present="+previous.owned.Count;
  var owner=root.AddComponent<Items125>();int count=0,tris=0,errors=0,contacts=0;
  var supports=new List<string>();
  var local=root.transform.Find("Локальная библиотека EFT");
  var draw=new Builder();
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=f.sharedMesh;
   if(!src||src.subMeshCount!=1)continue;
   string key=src.name;
   if(!key.EndsWith("|part",StringComparison.Ordinal))continue;
   string id=key.Substring(0,key.IndexOf('|'));
   if(!targets.TryGetValue(id,out var spec)||src.vertexCount!=spec.count||
     !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   try{
    V p=r.bounds.center;p.y=r.bounds.min.y;
    if(id=="1:29-06"||id=="1:26-12")p.y=.0006f;
    if(id=="1:33-02"||id=="1:33-03"||id=="s:18-08"||id=="2:33-20"){
     bool sofa=id.StartsWith("1:33-",StringComparison.Ordinal);
     if(sofa)p=new V(-16.264f,.87f,-28.289f);
     // LocalScenes names the host with both the placement key and the asset.
     var name=sofa?"1:33-01 · Sofa_old_01":id=="s:18-08"?"s:18-07 · bench_park":"2:33-08_0 · Couch_02";
     var support=local?local.Find(name):null;
     // The bench was relocated after 0.78. Anchor to its local seat,
     // not to the discarded jacket's world position three metres away.
     if(support&&id=="s:18-08")p=support.position+support.right*.31f;
     if(support&&Seat(support,ref p,id=="2:33-20"?4.2f:0f)){
      contacts++;
      supports.Add(id+"@"+Mathf.RoundToInt(p.y*1000f));
     }else supports.Add(id+(support?"-miss":"-missing"));
     if(id=="1:33-03")p+=new V(-.034f,.148f,-.026f);
    }
    draw.Clear();draw.Create(id);
    var mat=f.transform.worldToLocalMatrix*Matrix4x4.TRS(p,Quaternion.Euler(0,spec.yaw,0),V.one*.001f);
    var mesh=new Mesh{name=key,hideFlags=HideFlags.DontSave};
    owner.owned.Add(mesh);tris+=draw.Fill(mesh,mat);
    f.sharedMesh=mesh;Props122.Track(r);count++;
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Items125 "+id+" "+e);}
  }
  return $"Items125 objects={count}/{targets.Count} seats={contacts}/4 triangles={tris} errors={errors} support_mm="+string.Join(",",supports);
 }
 static bool Seat(Transform host,ref V p,float baseY){
  if(!host||!host.gameObject.activeInHierarchy)return false;
  // A soft bundle spans narrow gaps in a slatted seat or a cushion seam.
  // Probe the actual top of the seat within the central 14 cm of its footprint.
  float best=-100;
  foreach(var mf in host.GetComponentsInChildren<MeshFilter>()){
   var mesh=mf.sharedMesh;
   if(!mesh||!mesh.isReadable||!mf.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff)continue;
   var v=mesh.vertices;var t=mesh.triangles;
   var matrix=mf.transform.localToWorldMatrix;
   for(int k=0;k<v.Length;k++)v[k]=matrix.MultiplyPoint3x4(v[k]);
   for(int k=0;k+2<t.Length;k+=3){
    var a=v[t[k]];var u=v[t[k+1]]-a;var w=v[t[k+2]]-a;var d=p-a;
    float det=u.x*w.z-u.z*w.x;
    if(Mathf.Abs(det)<.000001f)continue;
    if(det*det<.56f*V.Cross(u,w).sqrMagnitude)continue;
    for(int ix=-2;ix<=2;ix++)for(int iz=-2;iz<=2;iz++){
     float x=d.x+ix*.035f,z=d.z+iz*.035f;
     float s=(x*w.z-z*w.x)/det,b=(u.x*z-u.z*x)/det;
     if(s<0||b<0||s+b>1)continue;
     float y=a.y+s*u.y+b*w.y;
     if(y>best&&y>baseY+.20f&&y<baseY+.63f)best=y;
    }
   }
  }
  if(best< -50)return false;
  p.y=best+.0006f;return true;
 }
 sealed partial class Builder {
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
}
