using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Furniture125 {
 sealed partial class Shapes {
  internal void Service(string id,float ceiling){
   bool cable=id=="2:01-05"||id=="b:05-04"||id=="b:19-04";
   bool heat=id=="2:26-05"||id=="2:Г1-04";
   bool duct=id=="b:40-01"||id=="b:09-05"||id=="b:28-02"||id=="1:01-01";
   bool hook=id=="1:07-01"||id=="b:08-04";
   // The top of each rod comes from its own original suspension, including
   // compact boiler corridors and the high gallery over the courtyard.
   foreach(int x in new[]{-840,840}){
    Box(x,ceiling-10,0,96,10,117,Cast);
    Rod(P(x,ceiling-10,0),P(x,205,0),10,Zinc,8);
    Rod(P(x,198,0),P(x,229,0),19,Steel,6);
    Box(x,184,0,57,20,170,Cast);
    foreach(int side in new[]{-1,1})
     Box(x,42,side*76,34,143,14,Steel);
    Box(x,30,0,49,15,167,Steel);
    Bolt(x,165,-83);Bolt(x,60,-83);
   }
   if(heat){
    foreach(int y in new[]{64,162}){
     Rod(P(-996,y,0),P(996,y,0),23,Cast,12);
     foreach(int x in new[]{-990,990})Rod(P(x-22,y,0),P(x+22,y,0),34,Brass,8);
    }
    for(int i=-18;i<=18;i++){
     Box(i*51,45,0,18,140,111,Steel);
     Box(i*51,52,-58,11,117,8,Zinc);
    }
    foreach(int x in new[]{-996,996})Rod(P(x,65,0),P(x,161,0),23,Cast,10);
   }else if(cable){
    foreach(int z in new[]{-58,58})Box(0,43,z,2050,69,11,Steel);
    for(int i=-9;i<=9;i++)Box(i*108,44,0,22,12,119,Cast);
    for(int i=-2;i<=2;i++){
     float z=i*20;
     Color col=i==1?Teal:i==-2?Rust:Ink;
     Rod(P(-1025,67,z),P(-467,67,z),9,col,8);
     Rod(P(-467,67,z),P(130,87,z),9,col,8);
     Rod(P(130,87,z),P(1025,68,z),9,col,8);
    }
    for(int i=-3;i<=3;i++)Box(i*260,57,-64,108,36,3,Ink);
   }else if(duct){
    Box(0,44,0,2040,136,135,Zinc);
    Box(0,49,-69,2036,12,5,Steel);
    for(int i=-1;i<=1;i++){
     Box(i*607,38,0,22,151,154,Steel);
     Bolt(i*607,58,-77,5);Bolt(i*607,169,-77,5);
    }
    foreach(int x in new[]{-1009,1009})Box(x,39,0,29,150,155,Cast);
    Box(252,67,-69,353,96,12,Cast);
    for(int j=0;j<5;j++)Box(252,74+j*17,-77,313,8,11,Steel);
   }else if(hook){
    Box(0,118,0,2045,34,91,Cast);
    foreach(int x in new[]{-840,840})Box(x,149,0,44,39,42,Steel);
    Rod(P(-1025,99,0),P(1025,99,0),19,Zinc,12);
    for(int i=0;i<8;i++){
     int x=-735+209*i;
     Rod(P(x-9,99,0),P(x+9,99,0),29,Steel,10);
     Rod(P(x,92,0),P(x,29,0),6,Steel,7);
     Rod(P(x,29,0),P(x+13,9,0),6,Steel,7);
     Rod(P(x+13,9,0),P(x+35,9,0),6,Steel,7);
     Rod(P(x+35,9,0),P(x+46,27,0),6,Steel,7);
    }
   }else{
    bool lagged=id=="b:22-05",air=id=="a:14-03"||id=="a:18-03";
    Color body=lagged?Paper:air?Teal:Steel;
    float radius=lagged?61:air?42:52;
    float axis=44+radius;
    Rod(P(-1025,axis,0),P(1025,axis,0),radius,body,16);
    foreach(int x in new[]{-840,-470,470,840}){
     Rod(P(x-19,axis,0),P(x+19,axis,0),radius+9,Cast,14);
     Rod(P(x-5,axis,0),P(x+5,axis,0),radius+11,Brass,14);
    }
    foreach(int x in new[]{-1011,1011}){
     Rod(P(x-13,axis,0),P(x+13,axis,0),radius+19,Cast,14);
     for(int j=0;j<6;j++){
      float a=j*Mathf.PI/3,r=radius+11;
      V p=P(x-16,axis+r*Mathf.Sin(a),r*Mathf.Cos(a));
      Rod(p,p+32*V.right,6,Zinc,6);
     }
    }
    int takeoffs=id=="b:07-03"?5:1;
    for(int j=0;j<takeoffs;j++){
     float x=(j-(takeoffs-1)*.5f)*163;
     Rod(P(x,axis-11,0),P(x,11,0),22,Steel,10);
     Rod(P(x,5,0),P(x,29,0),29,Brass,8);
     Rod(P(x,41,0),P(x,41,-69),8,Steel,8);
     Box(x+23,36,-71,91,12,14,Red);
    }
   }
  }
 }
}
