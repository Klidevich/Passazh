using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Items125 {
 sealed partial class Builder {
  // Nine fixed rack parts, eleven bottle positions from Layout.p8mesh.
  // Shelves have deliberately unequal spacing in the source.
  void Glassware(){
   foreach(int s in new[]{-1,1})foreach(int t in new[]{-1,1}){
    Box(s*672,0,t*202,48,1640,48,Steel);
    for(int j=0;j<20;j++)Box(s*672,52+79*j,t*226,11,24,3,Ink);
   }
   foreach(int h in new[]{36,435,834,1232,1631}){
    Box(0,h-36,0,1580,36,480,Steel);
    foreach(int s in new[]{-1,1}){
     Box(0,h-32,s*241,1578,19,5,Zinc);
     Box(-89,h-32,s*245,102,18,4,Paper);
     foreach(int t in new[]{-1,1})Rod(P(t*673,h-20,s*242),P(t*673,h-20,s*246),6,Ink,6);
    }
   }
   void Jar(float x,float y,float h,Color c,int type){
    var p=P(x,y,3);
    V A(float dy)=>p+V.up*dy;
    float r=type==1?33:19;
    Tube(A(.45f),A(9),49,56,c,20);
    Rod(A(8),A(h*.66f),56,c,20);
    Tube(A(h*.65f),A(h*.8f),56,r,c,20);
    Rod(A(h*.79f),A(h-7),r,c,18);
    Rod(A(h-25),A(h-19),r+3,Zinc,18);
    Rod(A(h-14),A(h),r+5,type==1?Red:Cast,12);
    Rod(A(h*.23f),A(h*.55f),57.5f,Paper,20);
    foreach(int s in new[]{-1,1}){
     Box(x,h*.3f,3+s*57,48,9,3,type==1?Rust:Blue);
     Box(x,h*.44f,3+s*57,27,6,3,Ink);
    }
   }
   Jar(143,36,274,Teal,0);Jar(429,36,144,Brass,1);
   Jar(-429,435,230,Steel,1);Jar(143,435,312,Teal,0);Jar(429,435,311,Teal,0);
   Jar(143,834,220,Brass,1);Jar(429,834,268,Steel,0);
   Jar(-429,1232,244,Cast,1);Jar(-143,1232,272,Teal,0);
   Jar(143,1232,313,Teal,0);Jar(429,1232,150,Brass,1);
  }
  void Curtain(){
   Rod(P(-605,1874,0),P(605,1874,0),16,Steel,16);
   V Draped(int i,int j){
    float a=i*Mathf.PI/4,b=j/18f;
    return P(260+i*4.85f+9*Mathf.Sin(6*b)*(1-b),
     b*1847+(1-b)*(11+9*Mathf.Cos(a*.4f)),Mathf.Sin(a+.32f*Mathf.Cos(5*b))*(27-6*b));
   }
   for(int i=0;i<64;i++){
    for(int j=0;j<18;j++){
     V a=Draped(i,j),b=Draped(i+1,j),c=Draped(i+1,j+1),d=Draped(i,j+1);
     Color col=j==0||j==17?Steel:(i%8<3?Teal:Teal*.84f);
     V gap=V.forward*2;
     Face(a,b,c,d,col);Face(d-gap,c-gap,b-gap,a-gap,col);
    }
    if(i%8==4){
     var p=Draped(i,18);
     Rod(p-V.up*21,p+V.up*37,6,Zinc);
     Rod(p+V.up*27-V.forward*15,p+V.up*27+V.forward*15,7,Steel);
    }
   }
  }
  void Fallen(){
   Rod(P(-559,45,0),P(559,45,0),16,Zinc,14);
   Rod(P(-559,45,0),P(-513,45,0),45,Cast,24);
   for(int i=-1;i<=1;i++){
    float x=349*i;
    Rod(P(x,45,0),P(x+26,45,0),38,Steel);
    Rod(P(x+13,42,-184),P(x+13,42,184),13,Zinc);
    foreach(int s in new[]{-1,1}){
     Rod(P(x+13,42,181*s),P(x+13,7,181*s),8,Cast);
     Box(x+13,0,181*s,24,12,17,Cast);
     for(int j=0;j<3;j++){
      float z=s*(60+46*j);
      Rod(P(x+13,51,z),P(x+13,75,z),6,Cast);
      Box(x+13,69,z,39,19,8,Steel);
      Box(x+13,76,z,31,5,11,Ink);
     }
    }
   }
  }
  void Samples(string id){
   Board(784,430,Cast);
   Color[] tones={Brass,Wood,Blue,Rust,Teal,Steel,Paper};
   for(int i=0;i<7;i++){
    float x=-300+i*100;
    var c=tones[i];
    Rod(P(x,374,-25),P(x,374,-54),9,Zinc);
    if(id=="1:20-06"){
     for(int j=0;j<3;j++){
      float u=x-20+j*20;
      Rod(P(u,107+21*j,-42),P(u,363,-42),8,c);
      Rod(P(u,73+21*j,-42),P(u,112+21*j,-42),4,Brass);
      Box(u,339,-42,18,21,17,Cast);
     }
     Box(x,354,-40,72,25,16,Steel);
    }else{
     Box(x,76,-40,81,299,8,c);
     for(int j=0;j<4;j++)Box(x,97+65*j,-45,72,54,4,tones[(i+j+3)%7]);
    }
    Box(x,37,-30,73,28,10,Paper);
    Box(x,45,-36,38,7,4,Ink);
   }
  }
  void Keys(bool tags){
   Board(772,428,Wood);
   for(int i=0;i<8;i++)for(int j=0;j<2;j++){
    float x=-304+i*87,y=359-j*176;
    Rod(P(x,y,-25),P(x,y,-51),5,Zinc);
    Box(x,y+15,-28,48,19,6,Paper);
    for(int q=0;q<3;q++)Box(x+q*8-9,y+20,-32,3+(q+i)%4,8,3,Ink);
    if((i+3*j)%5==0)continue;
    if(tags){
     Rod(P(x,y,-43),P(x,y-38,-43),4,Zinc);
     Rod(P(x,y-63,-38),P(x,y-63,-46),28,i%2==0?Blue:Red,14);
     Box(x,y-69,-46,27,14,4,Paper);
    }else{
     Rod(P(x,y-13,-40),P(x,y-13,-47),19,Brass,12);
     Rod(P(x,y-13,-46),P(x,y-13,-48),7,Ink,10);
     Rod(P(x,y-23,-43),P(x,y-102,-43),6,Brass);
     for(int q=0;q<3;q++)Box(x+6,y-100+9*q,-43,18-q*3,6,7,Brass);
    }
   }
  }
  void Calendar(){
   Board(326,425,Paper);
   Box(0,39,-32,278,269,16,Enamel);
   Box(0,301,-32,278,92,16,Red);
   for(int i=0;i<7;i++)for(int j=0;j<5;j++){
    if(i<1&&j==0||j==4&&i>3)continue;
    float x=-110+i*37,y=252-j*44;
    var c=i>4?Red:Ink;
    Box(x,y,-41,6,19,4,c);Box(x+10,y,-41,8,15,4,c);
   }
   int q=0;
   foreach(int mask in new[]{91,63,63,127}){
    float x=-79+50*q++;
    for(int j=0;j<7;j++){
     if((mask&(1<<j))==0)continue;
     int[] ox={0,14,14,0,-14,-14,0},oy={30,15,-15,-30,-15,15,0};
     Box(x+ox[j],346+oy[j]-(ox[j]==0?3:12),-41,ox[j]==0?29:6,ox[j]==0?6:23,5,Paper);
    }
   }
  }
 }
}
