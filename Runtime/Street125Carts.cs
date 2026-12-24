using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Street125 {
 sealed partial class Model {
  void Wheel(float x,float y,float z,float r,float w){
   V p=P(x,y,z),k=Z*Mathf.Sign(z);
   Rod(black,p-k*w/2,p+k*w/2,r,20);
   Rod(steel,p+k*(w*.5f-3),p+k*(w*.5f+4),r*.73f,16);
   Rod(iron,p+k*(w*.5f+1),p+k*(w*.5f+7),r*.58f,16);
   Rod(zinc,p+k*(w*.5f+4),p+k*(w*.5f+16),r*.24f,10);
   if(r>95)for(int j=0;j<8;j++){
    float a=j*Mathf.PI/4;V d=P(Mathf.Sin(a),Mathf.Cos(a),0);
    Rod(steel,p+k*(w/2+8)+d*r*.17f,p+k*(w/2+8)+d*r*.65f,6,6);
   }
  }
  internal void Cart(bool pram){
   foreach(int x in ends){
    Rod(steel,P(x*292,125,-245),P(x*292,125,245),16);
    foreach(int s in ends)Wheel(x*292,125,s*246,125,64);
   }
   foreach(int s in ends){
    Rod(steel,P(-292,125,s*193),P(310,456,s*193),13);
    Rod(steel,P(292,125,s*172),P(-310,456,s*172),13);
    Rod(zinc,P(0,285,s*143),P(0,285,s*217),21);
    Rod(steel,P(285,429,s*235),P(448,879,s*235),14);
    Rod(iron,P(-350,445,s*199),P(362,445,s*199),17);
   }
   Rod(black,P(448,879,-247),P(448,879,247),20,12);
   Box(iron,0,435,0,722,29,444,28);
   if(pram){
    Join(blue,Rim(0,449,0,694,427,53),Rim(0,650,0,786,500,83));
    Box(zinc,0,650,0,792,22,510,84);
    Box(cloth,0,667,0,754,19,475,78);
    V prev=P(-386,653,0);
    for(int i=1;i<=8;i++){
     float a=i*.225f;V p=P(-99-286*Mathf.Cos(a),653+246*Mathf.Sin(a),0);
     Join(i%3==0?blue*.90f:blue,new[]{prev+Z*247,prev-Z*247,p-Z*247,p+Z*247},
      new[]{prev+Z*247-Y*10,prev-Z*247-Y*10,p-Z*247-Y*10,p+Z*247-Y*10});
     foreach(int s in ends){
      V d=Z*244*s;
      Join(blue,new[]{prev+d,p+d,P(-99,649,s*244)},
        new[]{prev+d-Z*4,p+d-Z*4,P(-99,649,s*244-4)});
      if(i%2==0)Rod(steel,P(-99,649,s*250),p+Z*250*s,6,6);
     }
     prev=p;
    }
   }else{
    foreach(int s in ends){
     Box(paint,0,546,s*240,780,216,22);
     Box(paint,s*382,546,0,18,216,458);
     for(int i=-2;i<=2;i++)Box(paint*.82f,i*164,546,s*253,32,200,17,5);
     Box(steel,0,659,s*240,807,24,49,7);
     Box(steel,s*390,657,0,26,23,460);
    }
    for(int i=0;i<5;i++){
     V p=P(-96,470+i*34,44);
     for(int j=0;j<16;j++){
      float a=j*Mathf.PI/8,b=(j+1)*Mathf.PI/8;
      Rod(black,p+P(150*Mathf.Sin(a),0,146*Mathf.Cos(a)),p+P(150*Mathf.Sin(b),0,146*Mathf.Cos(b)),19,6);
     }
    }
    Rod(oak,P(270,465,170),P(-420,844,-150),19,10);
    Rod(iron,P(-340,799,-234),P(-431,851,-47),19);
    for(int j=0;j<6;j++)Rod(iron,P(-340-18*j,799+10*j,-234+37*j),P(-385-18*j,757+10*j,-234+37*j),6,6);
   }
  }
  internal void Jack(){
   foreach(int s in ends){
    Box(red,122,159,s*256,1872,70,247,53);
    Box(iron,50,123,s*256,1516,36,182);
    foreach(int x in new[]{795,925}){
     Rod(black,P(x,59,s*256-70),P(x,59,s*256+70),59,14);
     Rod(steel,P(x,59,s*256-93),P(x,59,s*256+93),19);
    }
    Wheel(-771,102,s*97,102,83);
    Rod(red,P(-802,155,s*264),P(-628,446,s*244),56,8,42);
   }
   Box(red,-672,283,0,259,227,704,46);
   Box(iron,-672,401,0,269,33,616,32);
   Rod(iron,P(-778,118,0),P(-778,358,0),110,14);
   Rod(steel,P(-778,338,0),P(-778,500,0),53,12);
   Rod(black,P(-778,453,0),P(-986,808,0),32,12);
   foreach(int s in ends){
    Rod(black,P(-986,808,0),P(-1001,836,148*s),21);
    Rod(black,P(-1001,836,148*s),P(-1033,952,148*s),23);
   }
   Rod(black,P(-1033,952,-153),P(-1033,952,153),25,12);
   Rod(red,P(-1023,926,-98),P(-1023,926,55),11);
  }
  internal void Pallet(bool stack){
   float w=stack?2200:1200,d=stack?1150:820,h=stack?170:220;
   int count=stack?5:1,n=stack?8:6;
   for(int layer=0;layer<count;layer++){
    float y=h*layer,dx=(layer%3-1)*(stack?11:0);
    foreach(int j in new[]{-1,0,1}){
     Box(oak*.86f,dx,y+14,j*(d/2-67),w,28,133,4);
     Box(oak*.89f,dx+j*(w/2-71),y+h-47,0,142,30,d,4);
     foreach(int k in new[]{-1,0,1})
      Box(cloth,dx+j*(w/2-71),y+h/2-17,k*(d/2-67),133,h-90,125,7);
    }
    for(int j=0;j<n;j++){
     float z=(j+.5f)*d/n-d/2;
     Box(oak*(.87f+.04f*((layer+j*3)%5)),dx,y+h-16,z,w,32,d/n-23,5);
     if(layer==count-1)foreach(int k in new[]{-1,0,1})
      Rod(iron,P(dx+k*(w/2-71),y+h-6,z),P(dx+k*(w/2-71),y+h+3,z),9,6);
    }
   }
  }
 }
}
