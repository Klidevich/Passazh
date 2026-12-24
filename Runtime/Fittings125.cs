using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Explicit matches only. Replace the visual mesh on an already visible object.
// The source collider, material, persistent object and visibility flags stay intact.
internal sealed class Fittings125 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 static readonly Dictionary<string,(int count,float yaw)> targets=new Dictionary<string,(int,float)>{
  {"1:04-01|1:04|part",(396,0.0f)},
  {"1:04-03|1:04|part",(396,180.0f)},
  {"1:16-01|1:16|part",(396,180.0f)},
  {"1:32-04|1:32|part",(396,64.0f)},
  {"1:38-04|1:38|part",(396,348.0f)},
  {"1:39-01|1:39|part",(396,0.0f)},
  {"2:09-06|2:09|part",(396,0.0f)},
  {"2:11-05|2:11|part",(396,45.0f)},
  {"2:12-06|2:12|part",(396,90.0f)},
  {"2:16-06|2:16|part",(396,180.0f)},
  {"2:28-08|2:28|part",(396,287.4f)},
  {"2:36-05|2:36|part",(396,296.0f)},
  {"2:41-01|2:41|part",(396,178.0f)},
  {"2:41-05|2:41|part",(396,178.0f)},
  {"b:10-05|b:10|part",(396,148.5f)},
  {"b:12-06|b:12|part",(396,180.0f)},
  {"b:20-02|b:20|part",(396,0.0f)},
  {"b:28-03|b:28|part",(396,270.0f)},
  {"b:34-05|b:34|part",(396,104.0f)},
  {"b:37-03|b:37|part",(396,162.6f)},
  {"b:38-05|b:38|part",(396,335.5f)},
  {"b:39-03|b:39|part",(396,72.0f)},
  {"b:39-04|b:39|part",(396,260.0f)},
  {"r:02-04|r:02|part",(396,90.0f)},
  {"2:04-04|2:04|part",(540,90.0f)},
  {"2:20-08|2:20|part",(540,270.0f)},
  {"2:29-06|2:29|part",(540,291.4f)},
  {"a:07-02|a:07|part",(540,90.0f)},
  {"b:30-02|b:30|part",(540,208.5f)},
  {"b:38-03|b:38|part",(540,252.0f)},
 };
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Fittings125>(out var prev))return "Fittings125 present="+prev.owned.Count;
  var owner=root.AddComponent<Fittings125>();
  var draw=new Builder();
  int n=0,tris=0,errors=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=f.sharedMesh;
   if(!src||src.subMeshCount!=1)continue;
   string key=src.name;
   if(!targets.TryGetValue(key,out var spec)||src.vertexCount!=spec.count||
     !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch||
     !f.gameObject.activeInHierarchy||Mathf.Abs(r.bounds.size.y-.437f)>.003f)continue;
   try{
    string id=key.Substring(0,key.IndexOf('|'));
    draw.Clear();draw.Make(id);
    V p=r.bounds.center;p.y=r.bounds.min.y;
    var mat=f.transform.worldToLocalMatrix*Matrix4x4.TRS(p,Quaternion.Euler(0,spec.yaw,0),V.one*.001f);
    var mesh=new Mesh{name=key,hideFlags=HideFlags.DontSave};
    owner.owned.Add(mesh);tris+=draw.Fill(mesh,mat);
    f.sharedMesh=mesh;n++;
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Fittings125 "+key+" "+e);}
  }
  return $"Fittings125 fitted={n}/{targets.Count} skipped={targets.Count-n} triangles={tris} errors={errors}";
 }
 sealed class Builder {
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
  void Plate(float w,float h,Color c,float baseZ=-8){
   float bottom=218-h*.5f;
   Box(0,bottom,baseZ-9,w,h,18,c);
   foreach(int s in new[]{-1,1}){
    Box(0,218+s*(h*.5f-9),baseZ-18,w-4,9,10,Steel);
    Box(s*(w*.5f-9),bottom+13,baseZ-18,9,h-26,10,Steel);
    foreach(int t in new[]{-1,1})Bolt(s*(w*.5f-25),218+t*(h*.5f-24),baseZ-17);
   }
  }
  void Bolt(float x,float y,float z){
   Rod(P(x,y,z),P(x,y,z-6),6,Zinc,8);
   Box(x,y-1,z-6,9,2,2,Ink);
  }
  void Flex(V a,V b,V c,float radius,Color col){
   var p=a;
   for(int i=1;i<=9;i++){
    float t=i/9f,s=1-t;
    var q=a*s*s+b*(2*t*s)+c*t*t;
    Rod(p,q,radius,col,7);p=q;
   }
  }
  void Patch(){
   Plate(752,327,Cast);
   for(int j=0;j<3;j++){
    float y=126+j*91;
    Box(0,y-38,-31,673,74,14,Steel);
    Box(0,y-34,-39,617,65,6,Ink);
    for(int s=-1;s<=1;s+=2)Bolt(s*322,y,-36);
    for(int i=0;i<12;i++){
     float x=i*50-275;
     Box(x,y+14,-43,36,13,4,Paper);
     Box(x,y+18,-45,15,4,3,Ink);
     Rod(P(x,y-9,-40),P(x,y-9,-50),15,Zinc,12);
     Rod(P(x,y-9,-49),P(x,y-9,-52),10,Cast,10);
     Rod(P(x,y-9,-51),P(x,y-9,-54),7,Ink,10);
    }
   }
   for(int i=0;i<4;i++){
    float x=-274+i*149,u=x+50;
    var col=i==0?Red:i==1?Blue:i==2?Brass:Teal;
    foreach(float px in new[]{x,u}){
     float y=px==x?117:208;
     Rod(P(px,y,-50),P(px,y,-75),8,Steel);
     Rod(P(px,y,-73),P(px,y,-86),7,col);
    }
    Flex(P(x,117,-84),P(x,9,-138),P(u,76,-133),4,col);
    Flex(P(u,76,-133),P(u+39,151,-139),P(u,208,-84),4,col);
   }
  }
  void Grille(bool blind,bool air){
   Plate(798,423,air?Enamel:Steel);
   Box(0,45,-29,714,347,12,Ink);
   if(air){
    Box(0,129,-65,772,256,80,Enamel);
    Box(0,122,-81,702,21,59,Steel);
    Box(253,175,-106,90,31,6,Cast);
    Box(278,184,-109,12,9,5,Teal);
   }
   int count=air?3:blind?11:16;
   for(int i=0;i<count;i++){
    float y=53+i*(blind?30:21);
    Box(0,y,air?-66:-44,705,blind?19:11,air?79:25,blind?Paper:Zinc);
    Box(0,y-3,air?-104:-56,706,7,6,Steel);
   }
   foreach(int s in new[]{-1,1}){
    float x=s*(blind?254:166);
    Rod(P(x,46,-56),P(x,388,-56),blind?2:6,blind?Cast:Steel);
   }
   if(blind){
    Rod(P(358,372,-38),P(368,73,-72),2,Paper);
    Rod(P(368,78,-72),P(368,47,-72),7,Wood);
   }
  }
  void Peg(bool second){
   Plate(796,427,second?Steel:Wood);
   for(int i=0;i<19;i++)for(int j=0;j<9;j++){
    float x=-342+38*i,y=67+38*j;
    Rod(P(x,y,-25),P(x,y,-28),5,Ink,8);
   }
   for(int i=0;i<6;i++){
    float x=-304+i*114,y=i%2==0?333:295;
    Rod(P(x,y,-24),P(x,y,-70),5,Zinc);
    Rod(P(x,y,-68),P(x,y+19,-68),5,Zinc);
    if(i==2||second&&i==4)continue;
    Rod(P(x,y-10,-44),P(x,y-10,-59),19,Steel,12);
    Rod(P(x,y-10,-57),P(x,y-10,-61),7,Ink);
    float h=126+i*13;
    Rod(P(x,y-21,-52),P(x,y-h,-52),8,Zinc);
    Rod(P(x,y-h,-52),P(x,y-h-25,-52),14,second?Red:Cast,8);
   }
  }
  void Hooks(string id){
   bool mop=id=="b:20-02";
   bool cloth=id.StartsWith("2:",StringComparison.Ordinal);
   Plate(790,115,cloth?Wood:Steel);
   for(int i=0;i<6;i++){
    float x=-305+i*122;
    Rod(P(x,218,-25),P(x,218,-39),25,Cast,14);
    Rod(P(x,218,-37),P(x,196,-75),8,Zinc);
    Rod(P(x,195,-75),P(x,222,-99),8,Zinc);
    Rod(P(x,216,-95),P(x,226,-103),11,cloth?Wood:Ink);
    if(mop){
     foreach(int s in new[]{-1,1})Rod(P(x+21*s,207,-52),P(x+21*s,242,-52),12,Teal);
    }else if(cloth){
     Rod(P(x,218,-38),P(x,296,-78),7,Zinc);
     Rod(P(x,292,-76),P(x,310,-85),11,Wood);
    }
   }
  }
  void Dryer(bool blue){
   Plate(369,408,Steel);
   Box(0,60,-66,311,310,86,blue?Blue:Enamel);
   Box(0,78,-113,283,265,14,blue?Steel:Zinc);
   Box(0,102,-121,237,42,11,Ink);
   for(int i=-5;i<=5;i++)Box(i*20,106,-127,6,34,8,Zinc);
   Box(0,205,-124,103,63,12,Cast);
   Rod(P(0,236,-127),P(0,236,-137),22,Brass,16);
   Rod(P(0,236,-136),P(0,236,-141),15,Ink,16);
   foreach(int s in new[]{-1,1})Bolt(122*s,315,-119);
   Box(0,54,-66,187,12,52,Ink);
  }
  void Valve(float x,float y){
   Rod(P(x,y,-23),P(x,y,-88),15,Steel);
   Rod(P(x,y,-73),P(x,y,-94),23,Brass,6);
   for(int s=-1;s<=1;s+=2)Rod(P(x,y,-94),P(x+42*s,y,-94),8,Red);
  }
  void Pipes(string id){
   if(id=="2:12-06"){
    Plate(122,381,Steel);
    Rod(P(0,96,-24),P(0,96,-65),22,Zinc);
    Rod(P(0,93,-65),P(0,305,-65),13,Zinc);
    Rod(P(0,301,-65),P(0,333,-143),14,Steel);
    Tube(P(0,335,-143),P(0,281,-143),19,70,Zinc,24);
    Rod(P(0,285,-143),P(0,276,-143),63,Cast,24);
    for(int j=0;j<16;j++){
     float a=j*Mathf.PI/8;
     V p=P(44*Mathf.Cos(a),278,-143+44*Mathf.Sin(a));
     Rod(p,p-V.up*7,4,Zinc,6);
    }
   }else if(id=="b:34-05"){
    foreach(int s in new[]{-1,1}){
     float x=s*278;
     Rod(P(x,28,-80),P(x,405,-80),17,Zinc);
     for(int j=0;j<2;j++){
      float y=79+j*274;
      Rod(P(x,y,-8),P(x,y,-81),13,Steel);
      Rod(P(x,y,-8),P(x,y,-25),30,Zinc);
     }
    }
    for(int i=0;i<6;i++)Rod(P(-279,61+i*61,-80),P(279,61+i*61,-80),13,Zinc);
   }else if(id=="b:39-04"){
    Plate(548,401,Steel);
    Box(0,74,-77,477,298,111,Enamel);
    Box(0,361,-80,495,31,122,Zinc);
    Rod(P(0,46,-77),P(0,83,-77),33,Steel);
    Rod(P(147,297,-132),P(147,297,-143),27,Zinc,16);
    Rod(P(147,297,-142),P(147,297,-148),19,Cast,16);
   }else if(id=="b:28-03"){
    Plate(343,209,Steel);
    Rod(P(-121,218,-28),P(121,218,-28),24,Zinc);
    for(int s=-1;s<=1;s+=2){
     Rod(P(s*86,218,-24),P(s*86,218,-85),15,Steel);
     Rod(P(s*86,218,-80),P(s*86,218,-93),21,Brass,6);
    }
    Box(0,202,-73,188,32,14,Cast);
   }else{
    Plate(523,136,Steel);
    for(int s=-1;s<=1;s+=2){
     float x=148*s;
     Valve(x,218);
     Rod(P(x,59,-62),P(x,382,-62),13,Zinc);
     foreach(int y in new[]{84,352})Rod(P(x,y-9,-62),P(x,y+9,-62),19,Brass,8);
    }
   }
  }
  void Control(string id){
   if(id=="1:39-01"){
    Plate(678,434,Red);
    Box(0,39,-36,598,358,26,Cast);Box(0,47,-50,579,342,17,Red);
    Box(-44,117,-58,310,203,12,Steel);Box(-44,129,-65,289,179,9,Ink);
    foreach(int y in new[]{86,303})Box(-296,y,-51,32,55,26,Zinc);
    Rod(P(216,218,-56),P(216,218,-72),27,Zinc,16);
    Rod(P(216,218,-71),P(216,218,-76),11,Cast,12);
   }else if(id=="b:12-06"){
    Plate(258,348,Red);
    foreach(int s in new[]{-1,1})Rod(P(s*66,208,-24),P(s*66,208,-88),13,Steel);
    Rod(P(-76,208,-87),P(76,208,-87),16,Zinc);
   }else if(id=="2:09-06"){
    Plate(501,179,Steel);
    Box(0,159,-57,427,121,67,Red);
    for(int s=-1;s<=1;s+=2)Box(216*s,156,-58,24,128,80,Cast);
    for(int i=-3;i<=3;i++)Box(i*54,163,-91,5,111,8,Brass);
   }else if(id=="1:04-01"){
    Plate(789,101,Zinc);
    for(int i=-5;i<=5;i++){
     float x=i*63;
     Box(x,176,-37,38,53,23,Steel);
     Bolt(x,207,-48);
     Rod(P(x,171,-46),P(x,151,-67),6,Zinc);
    }
   }else if(id=="1:32-04"){
    Plate(456,241,Steel);
    for(int j=0;j<2;j++)for(int i=0;i<5;i++){
     float x=i*74-148,y=135+j*86;
     Box(x,y,-32,67,79,16,Paper);
     Box(x,y+12,-42,41,49,9,Ink);
     Box(x,y+(i==2?38:19),-51,34,21,14,i==2?Red:Cast);
    }
   }else{
    bool starter=id=="r:02-04";
    Plate(184,351,starter?Steel:Paper);
    Box(0,91,-37,117,252,31,Cast);
    for(int j=0;j<2;j++){
     float y=153+j*116;
     Rod(P(0,y,-50),P(0,y,-63),40,Steel,16);
     Rod(P(0,y,-61),P(0,y,-75),31,j==0?Red:Teal,16);
     if(!starter){
      float sign=j==0?-1:1;
      foreach(int s in new[]{-1,1})Rod(P(0,y+11*sign,-75),P(s*13,y-7*sign,-75),3,Enamel);
     }
    }
   }
  }
  internal void Make(string id){
   switch(id){
    case "2:36-05":Patch();break;
    case "1:16-01":case "2:41-01":Peg(id=="2:41-01");break;
    case "2:11-05":case "2:28-08":Grille(true,false);break;
    case "2:41-05":case "b:38-05":Grille(false,false);break;
    case "2:16-06":Grille(false,true);break;
    case "b:37-03":case "1:38-04":Dryer(id=="b:37-03");break;
    case "b:39-04":case "b:39-03":case "2:12-06":case "b:34-05":case "b:28-03":Pipes(id);break;
    case "2:20-08":case "a:07-02":case "2:04-04":case "2:29-06":case "b:30-02":case "b:38-03":case "b:20-02":Hooks(id);break;
    default:Control(id);break;
   }
  }
 }
}
