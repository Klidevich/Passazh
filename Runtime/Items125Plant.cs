using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Items125 {
 sealed partial class Builder {
  void Hatch125(){
   Disc(0,455,14,Cast,48);Disc(14,439,9,Ink,48);
   Tube(P(0,23,0),P(0,35,0),432,367,Steel,48);
   Hoop(33,334,5,Cast,36);
   for(int i=0;i<16;i++){
    var centre=At(.39269908f*i,25,399);
    Rod(centre,centre+V.up*6,17,Zinc,10);
    Rod(centre+V.up*6,centre+V.up*16,12,i%5==1?Rust:Cast,6);
   }
   for(int i=-1;i<=1;i+=2){
    Box(75*i,35,0,45,7,48,Cast);
    Rod(P(75*i,42,0),P(75*i,58,0),7,Steel);
   }
   Rod(P(-81,58,0),P(81,58,0),7,Zinc,12);
   Rod(P(-90,38,-401),P(90,38,-401),18,Rust,14);
   Box(0,35,-334,77,13,134,Cast);
  }
  void Roof125(string id){
   bool vent=id=="r:11-02"||id=="r:08-03";
   int width=id=="r:09-03"?299:300;
   Disc(0,width,19,Cast,36);
   Disc(19,258,16,Steel,36);
   Tube(P(0,35,0),P(0,110,0),228,155,Cast,32);
   for(int i=0;i<8;i++){
    var o=At(Mathf.PI*i/4,18,275);Rod(o,o+V.up*14,12,Rust,6);
   }
   int neck=vent?208:102;
   Disc(110,151,neck,Steel,32);
   Hoop(117,151,7,Ink);Hoop(105+neck,151,7,Zinc);
   if(vent){
    Disc(318,164,9,Ink,32);
    for(int i=0;i<6;i++)Rod(At(i*Mathf.PI/3,315,153),At(i*Mathf.PI/3,423,209),9,Cast,8);
    if(id=="r:08-03")
     for(int i=0;i<3;i++)Tube(P(0,325+29*i,0),P(0,347+29*i,0),218,170,Cast,32,false);
    Hoop(405,285,8,Rust,36);
    Tube(P(0,411,0),P(0,512,0),293,32,Steel,36);
    Disc(512,32,8,Cast);
   }else{
    // Strainer with a recessed inside, not a closed cylinder.
    Disc(212,154,10,Ink,32);
    int radius=id=="r:09-03"?165:138;
    for(int i=0;i<20;i++){
     float a=i*Mathf.PI/10;
     Rod(At(a,219,146),At(a,417,radius),7,Cast,7);
     Rod(At(a,417,radius),At(a,508,28),7,Steel,7);
    }
    Hoop(418,radius,9,Cast,32);Hoop(302,Mathf.Lerp(146,radius,.42f),6,Rust);
    Disc(503,34,17,Zinc);
   }
  }
  void Louver125(){
   Box(0,0,0,2120,540,24,Ink);
   foreach(int side in new[]{-1,1}){
    Box(0,0,side*23,2120,22,32,Cast);Box(0,518,side*23,2120,22,32,Cast);
    for(int i=-2;i<=2;i++)Box(i*522,22,side*22,20,496,19,Steel);
    for(int i=0;i<8;i++){
     float y=27+62*i;
     V a=P(-1048,y,39*side),b=P(1048,y,39*side),c=P(1048,y+46,14*side),d=P(-1048,y+46,14*side);
     if(side==1)Face(a,b,c,d,Steel);else Face(b,a,d,c,Steel);
     Box(0,y-3,36*side,2098,6,6,Cast);
    }
   }
  }
  void Trolley125(){
   for(int i=-1;i<=1;i+=2){
    for(int j=-1;j<=1;j+=2){
     V hub=P(272*i,66,201*j);
     Rod(hub-V.forward*22,hub+V.forward*22,66,Ink,20);
     Rod(hub-V.forward*24,hub+V.forward*24,44,Steel,18);
     Rod(hub-V.forward*29,hub+V.forward*29,13,Zinc,8);
     Box(272*i,62,201*j+26,32,98,6,Cast);
     Box(272*i,62,201*j-26,32,98,6,Cast);
    }
    Rod(P(-363,162,243*i),P(-363,654,243*i),15,Steel);
    Rod(P(344,162,243*i),P(344,316,243*i),14,Cast);
    Rod(P(-363,303,243*i),P(344,303,243*i),13,Steel);
    Box(0,185,242*i,713,64,14,Rust);
   }
   Rod(P(-363,654,-250),P(-363,654,250),16,Cast);
   Rod(P(-363,654,-141),P(-363,654,141),16.7f,Ink);
   Box(0,154,0,771,31,535,Cast);
   for(int i=-3;i<=3;i++)Box(i*103,185,0,97,13,454,Wood);
   for(int i=0;i<2;i++){
    V p=P(i*327-149,198,0);
    Rod(p,p+V.up*286,141,i==0?Zinc:Steel,24);
    Tube(p+V.up*286,p+V.up*317,141,94,Steel,24);
    Rod(p+V.up*317,p+V.up*351,87,Cast,20);
    Rod(p+V.up*351,p+V.up*365,98,Steel,24);
    for(int j=-1;j<=1;j+=2)Rod(p+P(0,217,j*142),p+P(0,272,j*142),12,Cast);
   }
  }
 }
}
