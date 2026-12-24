using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// The original static part, material and physics remain on their GameObject.
// Only the MeshFilter receives the new map-owned render mesh.
internal sealed class Equipment122 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);}
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Equipment122>(out var previous))return "Equipment122 present="+previous.owned.Count;
  var owner=root.AddComponent<Equipment122>();
  var draw=new Shapes();
  int pumps=0,stalls=0,small=0,bins=0,wall=0,floor=0,errors=0,unsupported=0,tris=0;
  float drop=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var m=f.sharedMesh;
   if(!m||m.subMeshCount!=1)continue;
   int count=m.vertexCount;
   if(count!=300&&count!=708&&count!=720&&count!=756)continue;
   var name=m.name;
   if(!name.EndsWith("|part",StringComparison.Ordinal)||
      !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   try{
    string id=name.Substring(0,name.IndexOf('|'));
    var b=r.bounds;
    V pos=b.center;pos.y=b.min.y;
    float angle=0;
    string host=null;
    draw.Clear();
    switch(id){
     case "1:14-04":angle=90;draw.Spool();small++;break;
     case "s:14-22":angle=270;draw.Lens();small++;break;
     case "b:15-05":angle=270;draw.Can();small++;break;
     case "1:39-03":
      // Shelf 3 is at .8335, while the old placement hint was .93.
      if(Mathf.Abs(pos.y-.93f)>.003f)continue;
      angle=178;pos.y=.834f;draw.Wheel(false);small++;break;
     case "1:39-04":case "2:39-06":
      angle=id=="1:39-04"?178:245.5f;draw.Clipboard();wall++;break;
     case "b:04-02":host="V19_b:04_1904 · Pump_reducer";angle=270;draw.Gauge(false);break;
     case "b:04-04":host="V19_b:04_1905 · Pump_connector";draw.Wheel(false);break;
     case "b:08-02":host="V19_b:08_1908 · Pump_connector";angle=90;draw.Gauge(true);break;
     case "b:09-02":case "b:09-03":
      host="V19_b:09_1909 · Pump_reducer";draw.Wheel(id=="b:09-03");break;
     case "2:28-06":angle=200;draw.Computer();floor++;break;
     case "b:06-06":
      if(Mathf.Abs(b.size.y-1.6072f)>.003f)continue;
      angle=270;draw.Panel();floor++;break;
     case "b:17-01":angle=90;draw.Crates();floor++;break;
     case "2:24-04":angle=270;draw.Basket();bins++;break;
     case "b:20-05":draw.Basin(false);bins++;break;
     case "b:36-04":angle=187.5f;draw.Basin(true);bins++;break;
     case "1:14-08":case "1:38-01":case "1:38-02":case "2:40-01":
     case "b:38-01":case "b:38-02":case "b:39-01":
      // All seven are static, single-part double-fronted boxes in Layout.p8mesh.
      // Keep the solid outline and never traverse or modify interactive leaves.
      if(count!=756||Mathf.Abs(b.size.y-1.9404f)>.003f)continue;
      angle=id=="1:14-08"?0:id=="1:38-01"?158:id=="b:38-01"?157.4f:
       id=="b:38-02"?159.5f:id=="b:39-01"?260:348;
      draw.Screen(id=="b:38-02",id=="1:14-08");stalls++;break;
     default:continue;
    }
    if(host!=null){
     var pump=root.transform.Find("Локальная библиотека EFT/"+host);
     if(!Seat(pump,pos,out var contact)){
      Debug.LogWarning("Equipment122 no visible pump support "+id);unsupported++;continue;
     }
     drop=Mathf.Max(drop,pos.y-contact.y);
     pos=contact;pumps++;
    }
    var matrix=f.transform.worldToLocalMatrix*Matrix4x4.TRS(pos,Quaternion.Euler(0,angle,0),V.one*.001f);
    var mesh=new Mesh{name=name,hideFlags=HideFlags.DontSave};
    owner.owned.Add(mesh);
    tris+=draw.Fill(mesh,matrix);
    f.sharedMesh=mesh;
    Props122.Track(f.GetComponent<MeshRenderer>());
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Equipment122 "+name+" "+e);}
  }
  return $"Equipment122 pump={pumps} unsupported={unsupported} drop_mm={drop*1000:F1} stalls={stalls} small={small} bins={bins} wall={wall} floor={floor} triangles={tris} errors={errors}";
 }

 // Look only at the identified replacement pump's visible triangle surface.
 // Allow a short offset onto a casing instead of seating on a void or collider.
 static bool Seat(Transform host,V hint,out V hit){
  hit=hint;
  if(!host||!host.gameObject.activeInHierarchy)return false;
  float best=1e6f;
  foreach(var filter in host.GetComponentsInChildren<MeshFilter>()){
   var mesh=filter.sharedMesh;
   if(!mesh||!mesh.isReadable||!filter.TryGetComponent<MeshRenderer>(out var r)||
      !r.enabled||r.forceRenderingOff||r.bounds.size.y<.04f)continue;
   V[] v=mesh.vertices;
   var matrix=filter.transform.localToWorldMatrix;
   for(int i=0;i<v.Length;i++)v[i]=matrix.MultiplyPoint3x4(v[i]);
   var idx=mesh.triangles;
   for(int j=0;j+2<idx.Length;j+=3){
    V a=v[idx[j]],u=v[idx[j+1]]-a,w=v[idx[j+2]]-a;
    var n=V.Cross(u,w);
    if(Mathf.Abs(n.y)<.000001f||Mathf.Abs(n.y)<n.magnitude*.53f)continue;
    float det=u.x*w.z-u.z*w.x;
    for(int x=-3;x<=3;x++)for(int z=-3;z<=3;z++){
     float dx=x*.055f,dz=z*.055f;
     float px=hint.x+dx-a.x,pz=hint.z+dz-a.z;
     float s=(px*w.z-pz*w.x)/det,t=(u.x*pz-u.z*px)/det;
     if(s<0||t<0||s+t>1)continue;
     var p=a+u*s+w*t;
     if(p.y>hint.y+.03f||p.y<hint.y-.95f)continue;
     float score=hint.y-p.y+Mathf.Sqrt(dx*dx+dz*dz)*.65f;
     if(score<best){best=score;hit=p;}
    }
   }
  }
  return best<1e5f;
 }

 sealed class Shapes {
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
  internal void Spool(){
   Disc(0,49,6,Paper);Disc(6,42,101,Red);
   for(int i=0;i<17;i++)Disc(8+i*6,43,3,i%4==0?Rust:Red*.85f);
   Disc(107,49,6,Paper);Disc(113,16,2,Ink);
   Rod(P(40,18,0),P(66,1,29),1.2f,Red,6);
   Rod(P(66,1,29),P(113,1,33),1.2f,Red,6);
  }
  internal void Lens(){
   Box(0,0,9,119,8,90,Cast);
   Tube(P(0,76,48),P(0,76,-26),41,76,Steel,24);
   Rod(P(0,76,-26),P(0,76,-34),77,Ink,24);
   Rod(P(0,76,-34),P(0,76,-39),72,Zinc,24);
   Rod(P(0,76,-39),P(0,76,-44),64,Enamel,24);
   for(int i=-5;i<=5;i++){
    float h=Mathf.Sqrt(63*63-i*i*121);
    Box(11*i,76-h,-44,3,2*h,2,Zinc);
   }
   Rod(P(0,76,49),P(0,76,74),23,Ink,12);
   foreach(int s in new[]{-1,1})Box(49*s,8,4,9,47,37,Steel);
  }
  internal void Can(){
   Disc(0,49,5,Zinc);Disc(5,47,115,Teal);Disc(28,48,70,Paper);
   Disc(52,48.5f,12,Red);Disc(118,49,5,Steel);Disc(123,44,2,Ink);
   Disc(125,40,1,Zinc);
   Box(0,126,-11,15,2,25,Cast);Box(0,128,-12,8,1,11,Ink);
  }
  internal void Wheel(bool blue){
   var c=blue?Blue:Red;
   Disc(-2,47,11,Steel);Disc(9,29,33,Cast,8);Disc(41,36,6,Zinc);
   Disc(46,23,17,Brass,6);Disc(62,11,56,Zinc);
   Disc(109,26,17,c);Disc(126,12,7,Brass,6);
   Hoop(118,83,9,c);
   for(int i=0;i<5;i++){
    var a=i*1.256637f;
    Rod(At(a,117,19),At(a,118,82),6,c,7);
    Rod(At(a,2,37),At(a,14,37),5,Ink,6);
   }
  }
  internal void Gauge(bool meter){
   Disc(-2,42,10,Steel);Disc(7,22,18,Brass,6);Disc(24,13,28,Cast);
   Rod(P(0,101,21),P(0,101,-22),64,Ink,24);
   Rod(P(0,101,-22),P(0,101,-29),61,Zinc,24);
   Rod(P(0,101,-29),P(0,101,-31),55,Paper,24);
   for(int i=-8;i<=8;i++){
    float t=.278f*i;
    V ray=P(Mathf.Sin(t),Mathf.Cos(t),0),a=P(0,101,-31);
    Rod(a+ray*(i%2==0?39:45),a+ray*50,1.3f,i>5?Red:Ink,6);
   }
   if(meter){
    Box(0,75,-32,68,16,3,Ink);
    for(int j=0;j<5;j++)Box(12*j-24,78,-34,6,10,2,j==4?Red:Zinc);
   }
   Rod(P(-8,97,-33),P(30,126,-33),2,Red,6);
   Rod(P(0,101,-33),P(0,101,-36),5,Ink,10);
  }
  internal void Clipboard(){
   // The front plane of the wall is 10.6 mm from the original centre.
   Box(0,12,-16,305,430,12,Wood);
   Box(0,29,-25,278,382,7,Paper);
   Box(-127,29,-30,9,382,3,Red);
   Box(0,395,-31,131,31,9,Steel);
   Box(0,423,-28,48,17,6,Ink);
   Box(-45,363,-29,133,10,2,Blue);
   for(int j=0;j<16;j++){
    float y=63+18*j;
    Box(5,y,-29,235,1.5f,2,Steel);
    if(j>2)Box(-81,y+5,-30,39+7*(j%4),3,2,Blue);
   }
   for(int j=-1;j<=1;j++)Box(64*j,63,-29,1,271,2,Steel);
   foreach(int i in new[]{-1,1})Rod(P(i*58,410,-35),P(i*58,410,-38),4,Zinc,6);
  }
  internal void Computer(){
   // A floor cradle with a tower, an adjacent battery unit and a spare bay.
   Box(0,0,0,780,26,528,Cast);
   foreach(int s in new[]{-1,1}){
    Box(s*379,24,0,20,512,519,Steel);
    Box(s*379,52,-262,22,450,9,Zinc);
   }
   Box(0,534,0,780,24,529,Cast);
   Box(-120,25,0,19,510,512,Steel);
   Box(-249,26,0,205,486,487,Steel);
   Box(-249,36,-246,192,465,9,Zinc);
   for(int i=0;i<3;i++){
    Box(-249,439-i*55,-252,166,45,5,Cast);
    Box(-249,462-i*55,-255,150,6,2,Ink);
    Box(-189,447-i*55,-255,16,6,3,Zinc);
   }
   Rod(P(-247,257,-249),P(-247,257,-260),18,Ink,16);
   Rod(P(-247,257,-260),P(-247,257,-262),13,Steel,16);
   for(int i=0;i<9;i++)Box(-249,79+15*i,-252,154,6,4,Ink);
   Box(18,26,0,197,362,451,Cast);
   Box(18,284,-227,161,67,8,Ink);
   Box(18,296,-232,97,35,3,Teal);
   for(int i=-5;i<=5;i++)Box(18+i*13,57,-226,6,181,4,Ink);
   Box(231,26,209,187,479,13,Ink);
   Box(231,26,35,170,152,236,Wood);
   for(int i=0;i<3;i++)Box(231,41+49*i,-85,166,9,4,Brass);
  }
  internal void Panel(){
   // Top at 1623.6 mm above the floor, supporting P108_b:06-07.
   Box(0,0,0,1441,46,455,Cast);
   Box(0,46,209,1441,1530,24,Steel);
   Box(0,1576.2f,0,1467,31,475,Zinc);
   foreach(int j in new[]{-1,0,1})Box(j*707,46,0,32,1531,464,Cast);
   for(int j=0;j<4;j++){
    float y=190+j*367;
    Box(0,y,-2,1430,25,454,Steel);
    Box(0,y,-232,1430,31,12,Zinc);
    foreach(int s in new[]{-1,1}){
     Box(s*355,y+48,148,605,190,67,Cast);
     Box(s*355,y+123,87,580,59,61,Zinc);
     for(int q=-5;q<=5;q++){
      float x=s*355+q*48;
      Box(x,y+105,43,42,89,58,q==5?Blue:Paper);
      Box(x,y+120,12,13,56,4,Ink);
      Rod(P(x,y+166,10),P(x,y+166,6),5,Zinc,6);
     }
     Box(s*355,y+6,-239,79,18,3,Paper);
    }
   }
  }
  internal void Crates(){
   for(int j=-1;j<=1;j++){
    float x=683*j;
    Box(x,0,0,635,394,744,Wood*.64f);
    Box(x,394,0,668,16,770,Wood);
    foreach(int side in new[]{-1,1}){
     for(int k=0;k<4;k++)Box(x,7+97*k,side*381,661,91,19,Wood*(.89f+.04f*((j+k+3)%3)));
     foreach(int s in new[]{-1,1}){
      Box(x+s*246,0,side*399,61,410,19,Steel);
      for(int k=0;k<4;k++)Rod(P(x+s*246,44+97*k,side*407),P(x+s*246,44+97*k,side*410),6,Ink,6);
     }
     Box(x,309,side*394,223,31,8,Cast);
     Box(x,319,side*405,194,12,15,Zinc);
     Box(x,134,side*391,154,89,6,Paper);
     for(int k=0;k<5;k++)Box(x,145+k*10,side*395,91+(k%2)*30,3,3,Ink);
    }
   }
  }
  internal void Basket(){
   Disc(0,227,22,Steel,32);
   Hoop(28,222,10,Cast,32);Hoop(745,283,10,Cast,32);
   for(int j=0;j<20;j++){
    float a=j*Mathf.PI*.1f;
    Rod(At(a,18,221),At(a,745,283),6,Steel,6);
   }
   for(int j=1;j<=6;j++)Shell(j*100,221+j*8.6f,12,222+j*8.6f,Cast,32);
   Shell(719,281,28,284,Teal,32);
   Shell(747,284,15,289,Steel,32);
   for(int i=-1;i<=1;i+=2)Box(277*i,693,0,17,45,138,Cast);
  }
  internal void Basin(bool sauna){
   float baseY=sauna?467:609;
   float radius=sauna?273:221;
   float h=sauna?303:221;
   var c=sauna?Wood:Enamel;
   Disc(baseY-23,radius*.92f,23,sauna?Wood:Steel);
   for(int i=0;i<4;i++){
    float a=i*1.57079633f+.78539816f;
    Rod(At(a,5,radius*.94f),At(a,baseY-11,radius*.76f),19,sauna?Wood:Steel,10);
    Rod(At(a,0,radius*.94f),At(a,20,radius*.94f),23,Cast,10);
    Rod(At(a,155,radius*.895f),At(a+1.57079633f,155,radius*.895f),11,sauna?Wood:Steel);
   }
   Disc(baseY,radius*.74f,12,c);
   Shell(baseY+6,radius*.74f,h-14,radius,c,32);
   Shell(baseY+h-8,radius-8,20-h,radius*.70f,c*.88f,32);
   Hoop(baseY+h-8,radius-4,9,sauna?Cast:Blue,32);
   if(sauna){
    for(int i=0;i<16;i++){
     float a=i*Mathf.PI*.125f;
     Rod(At(a,baseY+6,radius*.74f),At(a,baseY+h-10,radius),3,Rust,6);
    }
    Shell(baseY+41,215,19,220,Steel,32);
    Shell(baseY+224,260,19,265,Steel,32);
    // Bridge for the independent b:36-05 ladle at 794.5 mm above the floor.
    Box(0,768,0,568,26,202,Wood);
   }else{
    foreach(int i in new[]{-1,1})Box(219*i,806,0,36,13,91,Blue);
   }
  }
  internal void Screen(bool narrow,bool fitting){
   float w=narrow?532:472,d=narrow?246:512;
   Color post=fitting?Wood:Steel;
   Color fabric=fitting?Red:narrow?Zinc:Teal;
   Box(0,-19,0,2*w,65,2*d,Cast);
   Box(0,46,0,2*w-56,1818,2*d-40,Cast);
   Box(0,1860,0,2*w,78,2*d,post);
   foreach(int side in new[]{-1,1}){
    Box(side*(w-19),40,0,36,1824,2*d-47,Zinc);
    Box(side*(w-1),148,0,3,1558,2*d-144,Enamel);
    for(int j=0;j<8;j++)Box(side*(w+1),1431+25*j,0,3,11,d,Cast);
    foreach(int i in new[]{-1,1}){
     Box(i*(w-17),41,side*(d-7),34,1860,32,post);
     for(int j=0;j<4;j++)Rod(P(i*(w-17),128+j*554,side*(d+8)),P(i*(w-17),128+j*554,side*(d+13)),6,Cast,6);
    }
   }
   // Closed hanging privacy screen on the passage side, fixed ribbed backing.
   Box(0,60,d-7,2*w-72,1795,20,Steel);
   for(int j=-4;j<=4;j++)Box(j*w*.197f,80,d+7,17,1744,15,Zinc);
   float reach=d+(narrow?17:28);
   Rod(P(-w+11,1808,-reach),P(w-11,1808,-reach),12,Zinc);
   int waves=fitting?12:10;
   V Edge(int i,float t){
    float angle=i*Mathf.PI*.25f;
    float x=(i/(4f*waves)-1)*(w-35);
    float z=-reach+Mathf.Sin(angle+t*.48f)*(narrow?13:22)*(1-t*.26f);
    return P(x,138+9*Mathf.Sin(angle*.54f)+t*(1635-9*Mathf.Sin(angle*.54f)),z);
   }
   for(int j=0;j<waves*8;j++){
    Face(Edge(j,0),Edge(j,.023f),Edge(j+1,.023f),Edge(j+1,0),fabric*.68f);
    Face(Edge(j,.023f),Edge(j,1),Edge(j+1,1),Edge(j+1,.023f),fabric*(.86f+.12f*Mathf.Cos(j*.7854f)));
   }
   for(int j=0;j<=waves;j++){
    V p=Edge(j*8,1);
    Rod(p,P(p.x,1818,-reach),5,Brass,7);
   }
  }
 }
}
