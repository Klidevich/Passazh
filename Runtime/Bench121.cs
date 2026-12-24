using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Replace the one-box desktop stand-ins in the original plan. All dimensions
// here are millimetres. Generated trim uses the existing surface and its wear
// maps, no additional renderer or collider. The caller owns temporary meshes.
internal sealed class Bench121 {
 readonly List<V> pos=new List<V>();
 readonly List<Color32> colors=new List<Color32>();
 readonly List<Vector2> tex=new List<Vector2>();
 readonly List<int> idx=new List<int>();
 static readonly Color Steel=new Color(.69f,.70f,.68f), Nick=new Color(.94f,.91f,.8f),
  Cast=new Color(.28f,.33f,.31f), Black=new Color(.16f,.14f,.13f),
  Blue=new Color(.19f,.43f,.52f), Red=new Color(.66f,.22f,.13f),
  Wood=new Color(.65f,.43f,.25f), Canvas=new Color(.88f,.76f,.52f);
 static V P(float x,float y,float z)=>new V(x,y,z);
 void Corner(V v,Color c,V n){
  pos.Add(v);
  colors.Add(c);
  Vector2 uv=Mathf.Abs(n.y)>.62f?new Vector2(v.x,v.z):Mathf.Abs(n.z)>.62f?new Vector2(v.x,v.y):new Vector2(v.z,v.y);
  tex.Add(uv*.0021f+new Vector2(.42f,.31f));
 }
 void Face(V a,V b,V c,V d,Color col,bool tri=false){
  int i=pos.Count;
  V n=V.Cross(b-a,c-a).normalized;
  Corner(a,col,n);Corner(b,col,n);Corner(c,col,n);
  idx.Add(i);idx.Add(i+1);idx.Add(i+2);
  if(!tri){Corner(d,col,n);idx.Add(i);idx.Add(i+2);idx.Add(i+3);}
 }
 // Rounded end bands. The local XZ polygon runs clockwise viewed from above.
 void Body(V a,V b,float r,float w,float d,Color color,int n=16){
  V axis=(b-a).normalized;
  V x=Mathf.Abs(axis.z)<.85f?V.Cross(axis,V.forward).normalized:V.Cross(axis,V.right).normalized;
  V z=V.Cross(x,axis);
  float inset=Mathf.Min((a-b).magnitude*.2f,Mathf.Min(.33f*r,2f));
  V Radial(int i,float radius){
   i%=n;
   float t=i*2f*Mathf.PI/n;
   if(w>0||d>0)t=(i/3+(i%3)*.5f)*Mathf.PI*.5f;
   return x*((i<n/4||i>=3*n/4?w:-w)+radius*Mathf.Cos(t))+
          z*((i<n/2?d:-d)+radius*Mathf.Sin(t));
  }
  for(int j=0;j<n;j++){
   V p=Radial(j,r),q=Radial(j+1,r),s=Radial(j,r-inset),t=Radial(j+1,r-inset);
   V up=axis*inset;
   Face(a,a+s,a+t,V.zero,color,true);
   Face(a+s,a+p+up,a+q+up,a+t,color*.82f);
   Face(a+p+up,b+p-up,b+q-up,a+q+up,color);
   Face(b+p-up,b+s,b+t,b+q-up,color*1.07f);
   Face(b,b+t,b+s,V.zero,color,true);
  }
 }
 void Box(float x,float y,float z,float w,float h,float d,Color c,float radius=3){
  float r=Mathf.Min(radius,Mathf.Min(w,d)*.38f);
  Body(P(x,y,z),P(x,y+h,z),r,w*.5f-r,d*.5f-r,c,12);
 }
 void Rod(V a,V b,float r,Color c,int n=14)=>Body(a,b,r,0,0,c,n);
 void Disc(float x,float y,float z,float r,float h,Color c)=>Rod(P(x,y,z),P(x,y+h,z),r,c,24);
 void Loop(float x,float height,float z,float radius,float thickness,Color c,float end=2){
  V At(float a)=>P(x+Mathf.Cos(a)*radius,height,z+Mathf.Sin(a)*radius);
  int n=end==2?26:16;
  for(int i=0;i<n;i++)Rod(At(i*Mathf.PI*end/n),At((i+1)*Mathf.PI*end/n),thickness,c,7);
 }
 void Cable(V a,V b,V c,V d,float r){
  V last=a;
  for(int j=1;j<=16;j++){
   float t=j/16f,s=1-t;
   V p=a*(s*s*s)+b*(3*t*s*s)+c*(3*t*t*s)+d*(t*t*t);
   Rod(last,p,r,Black,7);last=p;
  }
 }
 void Bolts(float w,float y,float d){
  foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
   Disc(w*i,y,d*j,4,4,Nick);
 }
 void Vise(){
  Disc(0,0,0,83,16,Cast);Disc(0,16,0,68,12,Blue);
  Box(0,25,0,139,49,71,Blue,9);
  Box(-9,57,0,195,27,42,Steel);
  foreach(int x in new[]{-65,38}){
   Box(x,53,0,36,68,94,Blue,7);Box(x,113,0,38,21,111,Cast);
   Box(x+(x<0?19:-19),118,0,6,16,111,Steel);
  }
  Rod(P(36,68,0),P(118,68,0),12,Cast);
  Rod(P(95,68,0),P(119,68,0),17,Nick);
  Rod(P(111,13,-27),P(111,131,31),4,Steel);
  Rod(P(111,9,-29),P(111,17,-25),8,Black);
  Rod(P(111,128,29),P(111,137,34),8,Black);
 }
 void Scale(){
  Box(0,0,0,196,10,156,Black,12);Box(0,8,0,206,33,166,Canvas,15);
  Disc(0,40,16,49,16,Cast);Disc(0,54,16,84,10,Nick);Loop(0,65,16,81,3,Steel);
  Box(0,41,-62,102,3,31,Black);Box(-17,44,-62,56,1,24,Steel);
  Disc(29,44,-62,9,4,Red);
 }
 void Iron(){
  Body(P(-11,0,0),P(-11,10,0),32,69,20,Steel,12);
  Body(P(-9,9,0),P(-9,48,0),29,66,21,Canvas,12);
  Box(-21,45,0,147,15,68,Black,16);
  Rod(P(-78,59,0),P(-70,114,0),16,Cast);
  Rod(P(37,59,0),P(55,107,0),15,Cast);
  Rod(P(-78,110,0),P(61,106,0),16,Cast);
  Disc(0,56,0,24,15,Steel);
  Cable(P(-88,69,0),P(-132,67,0),P(-121,5,21),P(-124,5,70),4);
 }
 void Magnifier(){
  Loop(-58,7,0,51,6,Cast);
  Disc(-58,6,0,45,2,Steel);
  Rod(P(-8,7,0),P(32,9,0),6,Nick);
  Rod(P(28,10,0),P(120,10,0),10,Black);
  Rod(P(31,10,0),P(38,10,0),11,Steel);
 }
 void Abacus(){
  foreach(int i in new[]{-1,1}){
   Box(i*122,0,0,15,26,183,Wood);Box(0,0,i*90,258,26,13,Wood);
  }
  for(int j=-4;j<=4;j++){
   Rod(P(-117,14,j*18),P(117,14,j*18),1.6f,Steel,7);
   for(int k=0;k<10;k++){
    float x=(k<4-(j%3)?-110:0)+10*k;
    Rod(P(x,14,j*18),P(x+8,14,j*18),8,k==4||k==5?Black:Canvas,8);
   }
  }
 }
 void Gear(bool grinding){
  Box(0,0,0,187,13,104,Cast,7);Bolts(81,13,42);
  Box(0,10,0,104,48,70,Blue);
  Rod(P(-68,74,0),P(68,74,0),48,Blue);
  for(int i=-4;i<=4;i++)Rod(P(i*10,74,0),P(i*10+4,74,0),52,Cast);
  Rod(P(-102,74,0),P(105,74,0),16,Steel);
  foreach(int i in new[]{-1,1}){
   Rod(P(i*77,74,0),P(i*99,74,0),grinding?62:42,grinding?Steel:Cast);
   Rod(P(i*99,74,0),P(i*109,74,0),11,Nick);
  }
 }
 bool Draw(string id){
  switch(id){
   case "a:03-02":case "b:06-02":Vise();break;
   case "a:05-03":case "1:14-06":Iron();break;
   case "1:06-05":Abacus();break;
   case "1:15-02":case "1:22-05":case "2:13-05":Magnifier();break;
   case "1:22-04":case "a:10-02":case "b:13-05":Scale();break;
   case "b:18-02":case "b:22-02":Gear(id=="b:18-02");break;
   case "1:03-04":
    Box(0,0,0,221,17,125,Blue,9);
    foreach(int side in new[]{-1,1})Box(0,13,side*54,223,21,12,Blue);
    for(int j=0;j<7;j++)Box(-52+j*11,18,0,5,12,94,Nick);
    Box(58,18,0,76,15,88,Canvas,12);Disc(58,30,0,17,29,Red);break;
   case "1:08-05":
    for(int j=-5;j<=5;j++){
     Rod(P(j*16,2,-77),P(j*16,2,77),1.6f,Steel,7);
     Rod(P(-81,5,j*15),P(81,5,j*15),1.6f,Steel,7);
    }
    foreach(int side in new[]{-1,1}){
     Rod(P(side*82,4,-78),P(side*82,4,78),4,Cast);
     Rod(P(-85,4,side*77),P(85,4,side*77),4,Cast);
    }
    break;
   case "1:13-04":case "2:10-09":
    for(int j=-1;j<=1;j++){
     Box(0,0,j*54,206-10*j,5,31,Steel);
     Box(0,4,j*54+13,206-10*j,18,5,Cast);
     Disc(71,5,j*54-2,4,2,Black);Disc(-71,5,j*54-2,4,2,Black);
    }
    break;
   case "1:28-05":case "1:28-06":case "b:14-03":
    if(id=="1:28-05"){
     Rod(P(-128,39,0),P(128,39,0),19,Wood);
     Rod(P(-111,39,0),P(111,39,0),39,Nick);
     Box(0,0,38,217,1,71,Steel);
    }else{
     float r=id=="b:14-03"?33:52;
     Disc(0,0,0,r,43,Canvas);
     for(int j=0;j<7;j++)Loop(0,3+j*6,0,r,2.4f,Wood);
     Disc(0,42,0,r*.64f,1.5f,Black);
     Rod(P(r,2,0),P(r+18,2,69),2,Canvas);
    }
    break;
   case "1:34-06":
    Box(0,0,0,77,34,68,Black,15);Disc(0,33,0,29,5,Red);
    Box(-10,37,0,21,6,36,Steel);Box(74,0,5,77,1,22,Canvas);
    Box(111,0,5,2,8,22,Steel);break;
   case "1:36-03":case "2:35-03":{
    bool bread=id=="1:36-03";Color c=bread?Wood:Red;
    float w=bread?250:181;
    Box(0,0,0,w,64,126,c,25);
    for(int i=1;i<=5;i++)Box(0,54+i*9,0,w-i*4,11,126-i*i*3,c,20);
    Box(0,105,0,w*.51f,6,14,Black);
    Rod(P(-29,109,0),P(29,109,0),6,Steel);break;
   }
   case "2:09-05":
    Loop(0,19,-18,79,8,Black,1f);
    foreach(int i in new[]{-1,1}){
     Box(i*79,13,-24,18,11,37,Steel);
     Disc(i*79,0,-53,34,20,Black);Disc(i*79,19,-53,30,10,Cast);
     Disc(i*79,28,-53,19,4,Steel);
    }
    Cable(P(97,14,-63),P(155,15,-79),P(154,3,41),P(83,3,70),2);break;
   case "2:11-02":
    Loop(-48,11,0,43,8,Steel);
    Rod(P(-6,11,0),P(54,11,0),8,Steel);
    Rod(P(36,15,0),P(101,15,0),15,Black);
    Cable(P(101,15,0),P(160,10,12),P(94,4,98),P(23,4,67),3);break;
   case "2:15-04":
    Disc(0,0,0,34,6,Black);Disc(0,6,0,36,13,Wood);Disc(0,19,0,11,55,Wood);
    Disc(0,61,0,20,21,Red);Disc(0,81,0,16,6,Red);break;
   case "2:34-02":
    Disc(0,0,0,49,11,Cast);
    for(int i=0;i<6;i++)Box(i-6,11+2*i,i,75,2,110,Nick);
    Disc(0,23,0,2,85,Steel);break;
   case "2:36-03":
    for(int i=0;i<4;i++){
     Disc(-23+i*8,i*3,-7-i*4,60,3,Steel);
     Disc(-23+i*8,i*3+2.7f,-7-i*4,26,.6f,i%2==0?Red:Blue);
     Disc(-23+i*8,i*3+3,-7-i*4,7,.6f,Black);
    }
    break;
   case "a:04-03":
    Disc(0,0,0,49,11,Cast);Disc(0,11,0,21,72,Blue);Disc(0,82,0,13,30,Steel);
    Rod(P(-54,113,0),P(54,113,0),11,Black);
    Cable(P(13,57,0),P(101,82,0),P(133,15,31),P(48,4,65),4);break;
   case "a:12-05":
    Disc(0,0,0,44,74,Steel);
    for(int j=0;j<3;j++)Disc(0,53+j*7,0,45,3,Black);
    Rod(P(0,30,-45),P(0,30,45),12,Cast);break;
   case "b:15-02":
    Box(0,0,0,216,78,149,Canvas,42);Box(0,71,0,162,20,98,Canvas,33);
    Box(0,90,0,145,8,12,Wood);break;
   case "b:15-06":
    Disc(0,0,0,79,3,Steel);Loop(0,4,0,76,3,Nick);
    Disc(0,3,0,19,6,Black);Disc(0,8,0,11,9,Black);break;
   case "b:23-02":
    for(int j=0;j<5;j++)Loop(j*2,4+j*7,-j,69,4,Black);
    Rod(P(68,4,0),P(120,4,0),4,Black);Rod(P(108,8,0),P(140,8,0),8,Steel);break;
   case "b:32-05":case "r:03-06":
    Disc(0,0,0,55,108,id=="b:32-05"?Blue:Wood);Disc(0,18,0,56,65,Canvas);
    Disc(0,106,0,57,6,Nick);Disc(0,112,0,49,1,Cast);break;
   case "r:03-02":
    Disc(0,0,0,86,19,Steel);Disc(0,18,0,53,36,Cast);
    for(int i=0;i<6;i++)Disc(Mathf.Cos(i*1.0472f)*39,54,Mathf.Sin(i*1.0472f)*39,6,8,Nick);
    Disc(0,54,0,23,1,Black);break;
   case "r:04-04":
    Box(0,0,0,161,65,121,Cast);Bolts(68,65,48);
    for(int i=-4;i<=4;i++)Box(i*11,65,0,6,2,71,Black);
    Box(0,11,-63,31,22,7,Black);break;
   case "s:14-21":
    Box(0,0,0,137,19,112,Cast);Box(0,17,0,112,51,95,Steel);
    foreach(int i in new[]{-1,1}){
     Disc(i*25,67,0,23,27,Nick);Disc(i*25,94,0,19,1,Black);
    }
    Bolts(57,18,44);Rod(P(44,40,0),P(92,40,0),9,Nick);break;
   default:return false;
  }
  return true;
 }

 public Mesh Create(Mesh src,MeshFilter f,MeshRenderer renderer){
  if(src.vertexCount!=36||!src.name.EndsWith("|part",StringComparison.Ordinal))return null;
  Bounds b=renderer.bounds;
  if(Mathf.Abs(b.size.y-.152f)>.001f||b.size.x<.19f||b.size.z<.19f)return null;
  string id=src.name.Split('|')[0];
  pos.Clear();colors.Clear();tex.Clear();idx.Clear();
  if(!Draw(id))return null;
  // The four shelf tops are .8335 m above their local floors. Correct the
  // old placement hint of .93 m before applying the support offsets.
  bool shelf=id=="1:13-04"||id=="a:12-05"||id=="b:14-03"||id=="r:03-06";
  V center=b.center;center.y=b.min.y-(shelf?.0965f:0);
  V[] raw=src.vertices;V longest=V.zero;
  for(int i=0;i<raw.Length;i+=3)for(int j=0;j<3;j++){
   V line=f.transform.TransformVector(raw[i+(j+1)%3]-raw[i+j]);
   if(Mathf.Abs(line.y)<.001f&&line.sqrMagnitude>longest.sqrMagnitude&&
      Mathf.Abs(line.magnitude-.31f)<.005f)longest=line;
  }
  float yaw=longest.sqrMagnitude>.04f?Mathf.Atan2(-longest.z,longest.x)*Mathf.Rad2Deg:
    b.size.x<b.size.z?90f:0f;
  var matrix=f.transform.worldToLocalMatrix*Matrix4x4.TRS(center,Quaternion.Euler(0,yaw,0),V.one*.001f);
  for(int i=0;i<pos.Count;i++)pos[i]=matrix.MultiplyPoint3x4(pos[i]);
  var m=new Mesh{name=src.name};m.SetVertices(pos);m.SetColors(colors);
  m.SetUVs(0,tex);m.SetTriangles(idx,0);m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
  return m;
 }
}
