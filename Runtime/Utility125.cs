using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Utility125 : MonoBehaviour {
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

  internal void Lamp(){
   // A passive fixture. The existing daylight, local shadows and wetness
   // remain responsible for its appearance.
   Box(0,0,0,490,86,490,Cast);Box(0,86,0,417,21,417,Steel);
   foreach(int x in new[]{-163,163})foreach(int z in new[]{-163,163}){
    Rod(P(x,107,z),P(x,134,z),27,Rust,6);
    Rod(P(x,134,z),P(x,149,z),14,Zinc,8);
   }
   Disc(106,167,42,Ink);Tube(P(0,148,0),P(0,310,0),164,102,Cast);
   Disc(310,102,531,Teal);Disc(326,112,23,Steel);
   Box(0,394,-98,129,294,19,Cast);Box(0,405,-109,108,272,9,Steel);
   foreach(int y in new[]{424,658})Rod(P(0,y,-112),P(0,y,-119),8,Zinc,6);
   for(int i=0;i<4;i++)Box(0,462+34*i,-116,70,9,6,Ink);
   Disc(841,111,22,Steel);Tube(P(0,863,0),P(0,992,0),99,63,Teal);
   Tube(P(0,992,0),P(0,2695,0),62,44,Cast);
   Disc(991,68,25,Steel);Disc(2634,55,36,Steel);
   Tube(P(0,2695,0),P(0,2818,0),49,211,Cast);
   Disc(2818,218,24,Steel);
   Tube(P(0,2842,0),P(0,3212,0),175,208,Zinc,8);
   for(int j=0;j<8;j++){
    float a=j*Mathf.PI/4f;
    Rod(At(a,2835,180),At(a,3217,215),11,Ink,8);
   }
   Hoop(3025,196,7,Cast,8);Disc(3212,238,29,Cast);
   Tube(P(0,3241,0),P(0,3351,0),245,54,Teal,16);
   Disc(3351,55,21,Steel);Disc(3372,18,28,Ink);
  }
  internal void Insulators(){
   foreach(int x in new[]{-201,201}){
    Box(x,0,0,83,27,487,Cast);
    foreach(int z in new[]{-196,196}){
     Rod(P(x,27,z),P(x,41,z),21,Rust,6);
     Box(x,27,z*.68f,32,175,32,Steel);
    }
    Box(x,191,0,51,36,317,Zinc);
    Rod(P(x,46,-139),P(x,191,139),9,Cast);
   }
   foreach(int z in new[]{-127,127}){
    Box(0,221,z,490,34,49,Cast);
    Box(0,248,z,490,11,64,Steel);
    for(int i=-1;i<=1;i++){
     var a=P(i*162,0,z);
     void Pin(int from,int to,int r,Color color,int sides=14)=>
      Rod(a+V.up*from,a+V.up*to,r,color,sides);
     Pin(259,287,43,Brass,8);Pin(287,484,24,Zinc);
     for(int j=0;j<4;j++){
      int y=305+44*j;
      Tube(a+V.up*y,a+V.up*(y+23),59,27,Enamel,14);
      Pin(y-5,y,58,Paper);
     }
     Pin(480,505,34,Steel);Pin(505,520,19,Brass,6);
    }
    Rod(P(-211,497,z-30),P(211,497,z-30),6,Rust,8);
   }
  }
  internal void Shelter(){
   // Preserve the separate glass panel at z -595..-574 and support
   // it along its perimeter. The four original anchors remain in place.
   foreach(int x in new[]{-1054,1054})foreach(int z in new[]{-533,533}){
    Box(x,0,z,157,24,156,Cast);Box(x,24,z,98,148,94,Steel);
    Box(x,172,z,67,2116,67,Teal);
    Box(x,189,z,73,71,73,Paper);Box(x,2085,z,83,114,83,Steel);
    foreach(int dx in new[]{-56,56})foreach(int dz in new[]{-54,54})
     Rod(P(x+dx,24,z+dz),P(x+dx,41,z+dz),11,Rust,6);
    Rod(P(x,1991,z),P(x,2265,z*.51f),19,Teal);
   }
   foreach(int x in new[]{-1212,0,1212})Box(x,143,-585,54,1798,62,Steel);
   Box(0,125,-585,2480,48,68,Cast);Box(0,1899,-585,2480,48,68,Cast);
   Box(0,1947,-585,2476,330,46,Teal);
   Box(0,1968,-559,2416,289,12,Zinc);
   for(int j=0;j<5;j++)Box(-985+92*j,2035,-548,53,149,18,Cast);
   foreach(int x in new[]{-1100,-554,0,554,1100})Box(x,2226,0,47,63,1231,Steel);
   Box(0,2289,0,2479,52,1268,Teal);
   for(int j=-11;j<=11;j++)Box(j*107,2341,0,25,18,1253,Steel);
   foreach(int z in new[]{-618,618})Box(0,2265,z,2480,105,34,Cast);
   foreach(int x in new[]{-940,940}){
    Box(x,0,-356,147,21,148,Cast);
    Box(x,21,-356,78,349,90,Teal);
    Box(x,360,-352,79,31,398,Steel);
    Rod(P(x,220,-381),P(x,361,-191),16,Cast);
    Rod(P(x,361,-509),P(x,817,-519),16,Teal);
   }
   for(int j=0;j<5;j++){
    int z=-508+j*78;
    Box(0,391,z,2282,50,73,Wood*(1-.043f*(j%3)));
    foreach(int x in new[]{-940,940})Rod(P(x,440,z),P(x,444,z),7,Zinc,8);
   }
   for(int j=0;j<3;j++)Box(0,561+j*89,-494,2256,81,39,Wood);
  }

 }
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Utility125>(out var previous))return "Utility125 present="+previous.owned.Count;
  var owner=root.AddComponent<Utility125>();
  var pending=new HashSet<string>{"s:20-10|s:20|part","r:12-02|r:12|part","s:16-04|s:16|part"};
  var draw=new Shapes();
  int errors=0,tris=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var m=f.sharedMesh;
   if(!m||m.subMeshCount!=1||!pending.Contains(m.name)||!f.TryGetComponent<MeshRenderer>(out var r)||
      !r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch||!r.sharedMaterial)continue;
   bool shelter=m.name=="s:16-04|s:16|part",lamp=m.name=="s:20-10|s:20|part";
   if(m.vertexCount!=(shelter?324:216))continue;
   var b=r.bounds;
   if(Mathf.Abs(b.size.y-(shelter?2.37f:lamp?3.4f:.52f))>.005f)continue;
   try{
    draw.Clear();
    if(shelter)draw.Shelter();else if(lamp)draw.Lamp();else draw.Insulators();
    var p=b.center;p.y=b.min.y;
    var mat=f.transform.worldToLocalMatrix*Matrix4x4.TRS(p,Quaternion.Euler(0,shelter?0:lamp?221.5f:180f,0),V.one*.001f);
    var mesh=new Mesh{name=m.name,hideFlags=HideFlags.DontSave};
    owner.owned.Add(mesh);
    tris+=draw.Fill(mesh,mat);
    f.sharedMesh=mesh;
    Props122.Track(r);
    pending.Remove(m.name);
   }catch(Exception e){errors++;Debug.LogWarning("Utility125 "+m.name+" "+e);}
  }
  return $"Utility125 fitted={3-pending.Count}/3 triangles={tris} errors={errors} skipped={string.Join(",",pending)}";
 }
}
