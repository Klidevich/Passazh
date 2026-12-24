using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Props124 {
 // Local dimensions in mm, matching the conventions of Equipment122.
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

  // Read the nine original cuboids in the rack's local frame. Both rack
  // widths use different depths and pitch. Do not cover their carrying faces.
  internal bool Rack(Mesh src,MeshFilter f,V centre,float yaw){
   var raw=src.vertices;
   var frame=Matrix4x4.TRS(centre,Quaternion.Euler(0,yaw,0),V.one*.001f).inverse*f.transform.localToWorldMatrix;
   Bounds Block(int j){
    int start=j*36;
    var b=new Bounds(frame.MultiplyPoint3x4(raw[start]),V.zero);
    for(int k=1;k<36;k++)b.Encapsulate(frame.MultiplyPoint3x4(raw[start+k]));
    return b;
   }
   for(int j=0;j<4;j++){
    var b=Block(j);
    if(b.size.y<1639||b.size.y>1731||b.size.x>51||b.size.z>51)return false;
    float x=b.center.x,z=b.center.z;
    Box(x,0,z,b.size.x+16,8,b.size.z+12,Cast);
    // Recesses in the outward side of each upright.
    float outer=x+Mathf.Sign(x)*(b.extents.x+.7f);
    for(int k=0;k<14;k++)Box(outer,85+k*112,z,2,24,7,Ink);
    Box(x,b.size.y-18,z,b.size.x+3,18,b.size.z+3,Steel);
   }
   for(int j=4;j<=8;j++){
    var b=Block(j);
    if(Mathf.Abs(b.size.x-1585)>6||Mathf.Abs(b.size.y-36)>1)return false;
    for(int s=-1;s<=1;s+=2){
     float z=b.extents.z*s;
     Box(0,b.min.y,z,2*b.extents.x,7,5,Cast);
     Box(0,b.max.y-5,z,2*b.extents.x,4,4,Zinc);
     Box((s*103+j*91)%441-106,b.min.y+10,z+3*s,85,18,3,Paper);
     for(int i=-1;i<=1;i+=2){
      float x=Block(i<0?0:2).center.x;
      Box(x,b.min.y+4,z+3*s,69,28,5,Steel);
      for(int q=-1;q<=1;q+=2)
       Rod(P(x+19*q,b.center.y,z+5*s),P(x+19*q,b.center.y,z+10*s),6,Cast,6);
      if(j==4)continue;
      float side=x+i*24;
      // Brace to the outside of the upright, clear of the occupied shelf.
      var leg=P(side,b.min.y-85,Block(0).center.z);
      leg.z=s*Mathf.Abs(leg.z);
      Rod(leg,P(side+71*i,b.min.y-4,leg.z),6,Steel,5);
     }
    }
   }
   for(int j=9;j<raw.Length/36;j++){
    var b=Block(j);
    for(int s=-1;s<=1;s+=2){
     float z=b.center.z+s*b.extents.z;
     Box(b.center.x,b.min.y+9,z,b.size.x,11,4,Cast);
     Box(b.center.x,b.max.y-18,z,b.size.x,13,4,Wood);
     Box(b.center.x,b.center.y-19,z,94,42,5,Paper);
     for(int k=0;k<5;k++)Box(b.center.x-28+k*13,b.center.y-10,z+s*3,3+k%3,20,2,Ink);
    }
   }
   return true;
  }
  void Line(V a,V b,V c,float radius,Color tint){
   V p=a;
   for(int i=1;i<=9;i++){
    float s=i/9f,t=1-s;
    var q=a*(t*t)+b*(2*t*s)+c*(s*s);
    Tube(p,q,radius,radius,tint,6,false);p=q;
   }
  }
  void Tray(float w,float d,float h,float y,Color color){
   Box(0,y,0,w,4,d,color);
   for(int i=-1;i<=1;i+=2){
    Box(i*(w/2-2),y+4,0,4,h-4,d,color);
    Box(0,y+4,i*(d/2-2),w-8,h-4,4,color);
    Box(i*(w/2-2),y+h-2,0,8,3,d,Zinc);
   }
  }
  void Wrench(float x,float z,float l,float r){
   Box(x,0,z,l,9,16,Steel);
   Box(x,9,z,l-17,1,6,Cast);
   for(int s=-1;s<=1;s+=2){
    float p=x+s*l*.5f;
    Box(p,0,z,12,10,r*2,Zinc);
    for(int t=-1;t<=1;t+=2)Box(p+8*s,0,z+t*r,24,10,7,Zinc);
   }
  }
  void Knife(bool cutter){
   Box(-67,0,0,127,19,cutter?34:27,cutter?Red:Wood);
   Box(-66,19,0,102,2,7,Ink);
   Box(-92,20,0,25,5,13,Cast);
   Box(-3,0,0,14,20,36,Zinc);
   V a=P(2,7,-18),b=P(2,7,17),c=P(130,7,15),d=P(cutter?111:84,7,-17);
   Face(a,b,c,d,Steel);Face(d,c,c+V.up*4,d+V.up*4,Zinc);
   Face(a+V.up*4,b+V.up*4,c+V.up*4,d+V.up*4,Zinc);
   if(cutter)for(int j=0;j<5;j++)Rod(P(12+j*20,11,-16),P(29+j*20,11,15),.7f,Cast,5);
  }
  void Radio(bool terminal){
   Box(0,0,0,258,8,119,Ink);
   Box(0,8,0,265,126,116,Cast);
   Box(0,134,0,257,5,108,Steel);
   Box(0,14,-59,249,111,5,Ink);
   if(terminal){
    Box(0,24,-62,224,91,4,Steel);
    Box(0,30,-66,211,79,5,Teal);
    Box(0,0,-79,241,16,44,Zinc);
    for(int i=0;i<11;i++)Box(i*20-100,16,-79,17,5,23,i==10?Red:Cast);
   }else{
    for(int i=-1;i<=1;i+=2){
     float x=i*84;
     Rod(P(x,72,-61),P(x,72,-64),39,Steel,18);
     Rod(P(x,72,-64),P(x,72,-68),32,Ink,18);
     for(int k=-3;k<=3;k++)Box(x+k*8,42,-69,2,61,2,Cast);
     Rod(P(i*21,54,-61),P(i*21,54,-72),9,Zinc,10);
     Box(i*96,139,0,11,31,17,Ink);
    }
    Box(0,165,0,202,9,17,Ink);
    Box(0,76,-62,67,29,4,Teal);
    for(int j=0;j<4;j++)Box(-22+j*15,139,-33,12,9,18,j==0?Red:Zinc);
   }
  }
  void Sew(){
   Box(0,0,0,351,15,184,Cast);
   Box(0,14,0,361,22,182,Paper);
   Box(82,34,0,98,186,123,Enamel);
   Box(-10,204,0,295,71,125,Enamel);
   Box(-121,145,0,74,80,113,Enamel);
   Box(-22,222,-63,176,26,4,Teal);
   Rod(P(108,210,0),P(151,210,0),52,Cast,24);
   Rod(P(151,210,0),P(164,210,0),47,Zinc,24);
   Rod(P(164,210,0),P(169,210,0),19,Ink);
   Rod(P(81,118,-61),P(81,118,-74),28,Steel,18);
   Rod(P(82,118,-74),P(82,118,-80),20,Ink,14);
   Box(-117,36,0,75,3,78,Steel);
   Rod(P(-120,49,0),P(-120,150,0),5,Steel);
   Rod(P(-120,39,0),P(-120,51,0),1,Ink,6);
   Box(-115,40,0,12,5,35,Zinc);
   Rod(P(51,275,0),P(51,330,0),4,Zinc);
   Rod(P(51,278,0),P(51,318,0),19,Red);
   Rod(P(51,317,0),P(51,323,0),24,Paper);
   Line(P(51,315,0),P(-60,357,-22),P(-117,275,-32),1,Rust);
  }
  internal bool Item(string id){
   switch(id){
    case "1:14-02":Sew();break;
    case "1:33-10":
     Box(0,0,0,63,4,36,Steel);Rod(P(0,5,-21),P(0,5,21),5,Brass);
     for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j+=2)Rod(P(20*s,4,10*j),P(20*s,5,10*j),3,Ink,6);break;
    case "1:33-11":
     Box(0,0,0,412,6,109,Wood);Box(0,6,0,397,3,95,Paper);
     for(int i=0;i<6;i++)Box(-135+i*52,9,0,34,2,43,i<2?Rust:Cast);
     break;
    case "1:37-04":
     for(int i=0;i<8;i++)Box(-126+i*36,0,0,36,23,186,Wood*(.76f+.06f*(i%4)));
     Box(-125,23,0,14,1,69,Cast);break;
    case "2:33-06":
     Box(0,0,0,80,18,53,Paper);Box(-17,18,0,43,1,48,Rust);Box(24,18,0,15,2,44,Cast);
     for(int i=0;i<3;i++)Rod(P(34,8,-11+i*9),P(49,8,-11+i*9),4,Paper);
     break;
    case "2:33-22":
     Line(P(-110,3,-151),P(-181,3,-99),P(-95,3,-32),3,Ink);
     Line(P(-95,3,-32),P(-8,3,39),P(110,3,1),3,Ink);
     Rod(P(108,3,1),P(148,3,-7),4,Zinc);break;
    case "2:33-04":
     Tube(P(-116,13,0),P(59,29,0),13,21,Cast);
     Rod(P(-139,10,0),P(-116,13,0),8,Ink);
     Rod(P(55,29,0),P(65,29,0),23,Red);
     Rod(P(65,29,0),P(100,29,0),29,Steel,16);
     Tube(P(100,29,0),P(116,29,0),29,15,Zinc);
     for(int i=0;i<5;i++)Rod(P(68+6*i,29,0),P(70+6*i,29,0),30,Cast);
     Line(P(-138,10,0),P(-148,4,5),P(-156,3,9),3,Ink);break;
    case "1:07-04":
     Box(0,0,0,264,3,184,Steel);
     Box(0,3,-90,264,13,4,Zinc);Box(0,3,90,264,13,4,Zinc);
     Box(124,3,0,13,1,82,Paper);break;
    case "1:33-22":
     Face(P(-56,0,-38),P(-56,0,38),P(21,1,38),P(21,1,-38),Paper);
     Face(P(21,1,-38),P(21,1,38),P(54,16,38),P(54,16,-38),Enamel);break;
    case "2:30-06":
     Box(0,0,0,104,4,47,Steel);
     Box(0,4,0,7,63,7,Cast);Box(0,58,0,138,76,6,Brass);Box(0,62,-4,128,68,4,Paper);
     for(int k=0;k<4;k++)Box(19*k-29,81,-7,11,26,2,Red);break;
    case "2:32-03":case "2:37-05":
     for(int i=-2;i<=2;i++){
      float x=i*47;
      Box(x,0,0,38,5,76,id=="2:32-03"?Brass:Blue);
      Rod(P(x,5,27),P(x,6,27),4,Ink,8);
      Box(x,5,-12,22,1,21,Paper);Box(x,6,-13,4,1,16,Cast);
     }
     break;
    case "b:16-04":
     Tray(225,148,74,0,Wood);
     Box(0,6,0,194,81,123,Paper);
     for(int i=0;i<13;i++){
      float z=9*i-54;Box(0,84,z,187,17+i%3*3,3,i%2==0?Enamel:Paper);
      Box(-66+(i%4)*44,98,z,34,12,3,i%3==0?Red:Teal);
     }
     Box(0,22,-75,90,30,4,Brass);Box(0,25,-78,83,23,3,Paper);break;
    case "b:25-05":
     Disc(0,26,11,Zinc);Disc(11,24,8,Brass);Disc(19,11,25,Steel);
     Tube(P(0,44,0),P(0,93,0),10,23,Wood);Disc(92,23,6,Wood);
     Box(78,0,0,77,13,57,Ink);Box(78,13,0,68,1,49,Blue);break;
    case "1:03-02":Knife(false);break;
    case "1:35-03":case "2:22-03":Knife(true);break;
    case "1:10-06":
     Tray(266,184,37,0,Teal);
     for(int i=-3;i<=3;i++){
      float x=32*i;
      Rod(P(x-4,85,0),P(x+4,85,0),81,Paper,20);
      Rod(P(x+4,85,0),P(x+6,85,0),46,Zinc,16);
      Rod(P(x+11,5,-75),P(x+11,87,-75),4,Teal);
     }
     break;
    case "1:36-02":case "1:10-08":
     for(int i=0;i<(id=="1:36-02"?3:1);i++)Tray(267,166,19,19*i,i==1?Blue:Zinc);
     break;
    case "1:22-03":
     Tray(231,163,28,0,Wood);Box(0,4,0,218,3,151,Blue);
     for(int i=0;i<4;i++)Box(-75+i*50,7,0,5,17,152,Wood);
     Rod(P(-46,7,0),P(-46,13,0),14,Brass,16);break;
    case "1:34-02":
     Disc(0,57,9,Steel);Shell(7,57,81,99,Zinc);Shell(88,95,-79,54,Steel);
     Hoop(88,98,4,Zinc);Disc(9,17,3,Ink);Disc(12,13,2,Steel);break;
    case "2:12-04":
     Box(0,0,0,250,6,170,Teal);
     for(int i=-1;i<=1;i+=2){
      for(int k=-6;k<=6;k++)Box(k*19,6,80*i,7,85,6,Teal);
      for(int k=-4;k<=4;k++)Box(121*i,6,k*17,6,85,7,Teal);
      Box(0,86,i*81,250,9,8,Teal);Box(121*i,86,0,8,9,162,Teal);
     }
     break;
    case "2:17-04":
     Tray(253,166,42,0,Cast);
     for(int i=0;i<8;i++)Box(i%3*3,4+4*i,i%2*4,213,4,139,i%2==0?Enamel:Paper);
     for(int j=0;j<7;j++)Box(-20,36,-44+j*12,114+j*3,1,2,Steel);break;
    case "2:22-04":
     Box(0,0,0,298,4,32,Zinc);
     for(int k=-27;k<=27;k++)Box(k*5,4,-9,1,1,k%5==0?14:7,Ink);
     break;
    case "a:03-03":
     Box(-47,0,0,33,34,133,Blue);Box(0,0,54,110,34,27,Blue);Box(0,0,-54,110,34,27,Blue);
     for(int j=-1;j<=1;j+=2)Rod(P(35,0,39*j),P(35,35,39*j),15,Zinc,12);
     Rod(P(-125,17,0),P(-3,17,0),8,Steel);
     Rod(P(-126,17,0),P(-91,17,0),17,Ink,12);
     Rod(P(-1,0,0),P(-1,34,0),23,Cast,16);break;
    case "a:03-05":
     Rod(P(-82,28,0),P(83,28,0),19,Brass,12);
     for(int i=-1;i<=1;i+=2)Rod(P(50*i,28,0),P(83*i,28,0),28,Brass,8);
     Disc(34,18,35,Brass,8);Disc(67,9,39,Zinc);
     Box(-26,103,0,134,11,24,Red);Disc(113,7,5,Steel,6);break;
    case "a:13-03":Wrench(-12,-54,196,13);Wrench(7,0,161,13);Wrench(14,52,134,12);break;
    case "b:15-03":
     Box(-43,0,0,160,6,132,Zinc);Box(34,6,0,6,49,132,Steel);
     for(int i=-1;i<=1;i+=2)Box(-43,6,65*i,160,42,4,Steel);
     Rod(P(35,35,0),P(144,73,0),13,Wood);break;
    case "b:32-06":
     Tray(214,157,49,0,Cast);
     for(int i=0;i<14;i++){
      float x=48*(i%3-1),z=i*8-51;
      Rod(P(x-40,7,z),P(x+43,7,z+5),3,Zinc,6);
      Rod(P(x-42,9,z),P(x-39,9,z),6,Steel,8);
     }
     break;
    case "b:36-05":
     Rod(P(-68,0,0),P(-68,6,0),51,Steel);
     Tube(P(-68,6,0),P(-68,73,0),51,69,Steel,22,false);
     Tube(P(-68,73,0),P(-68,6,0),66,48,Cast,22,false);
     Rod(P(-5,58,0),P(123,79,0),8,Zinc);
     Rod(P(77,71,0),P(153,84,0),13,Wood);
     break;
    case "r:04-05":
     for(int i=-1;i<=1;i+=2){
      Rod(P(-105,10,i*43),P(31,10,-i*8),10,i==1?Red:Ink);
      Rod(P(28,10,-i*8),P(75,10,-i*16),10,Zinc);
      Rod(P(75,10,-i*16),P(94,10,-i*6),8,Steel);
     }
     Rod(P(31,0,0),P(31,24,0),16,Cast);break;
    case "r:06-02":case "r:06-03":
     Disc(0,49,10,Steel);Disc(9,17,119,Paper);
     for(int k=0;k<4;k++)Tube(P(0,21+k*27,0),P(0,37+k*27,0),45,25,Enamel);
     Disc(126,12,15,Brass,6);break;
    case "r:06-04":
     for(int i=-1;i<=1;i+=2){Box(60*i,0,0,44,6,55,Steel);Box(42*i,6,0,9,55,51,Zinc);}
     Box(0,60,0,93,7,51,Zinc);break;
    case "2:23-03":Radio(true);break;
    case "a:02-03":case "s:14-24":Radio(false);break;
    case "2:38-13":
     Tray(1135,383,77,0,Ink);
     Box(0,6,0,1117,13,368,Rust);
     for(int j=-1;j<=1;j+=2){
      Box(j*320,51,-195,66,21,13,Brass);
      Box(j*83,22,-209,15,15,40,Zinc);
     }
     Box(0,22,-228,176,15,14,Ink);
     Box(0,74,188,1121,103,11,Cast);break;
    default:return false;
   }
   return true;
  }
 }
}
