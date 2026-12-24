using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Street125 {
 sealed partial class Model {
  internal void Bin(){
   Box(iron,0,22,0,331,44,246,18);
   Box(black,0,234,0,291,395,218,14);
   foreach(int s in ends){
    Box(rust,0,300,116*s,296,551,14,4);
    Box(rust,153*s,300,0,14,551,241,4);
    for(int j=-2;j<=2;j++)Box(iron,57*j,304,126*s,28,345,12,5);
    Box(steel,0,574,119*s,350,28,34,8);
    Box(steel,158*s,573,0,33,26,204,8);
    Rod(iron,P(143*s,421,0),P(179*s,421,0),28,10);
    Rod(steel,P(s*135,64,-100),P(s*135,64,100),13);
   }
   for(int j=0;j<5;j++){
    float x=(j%3-1)*74,z=(j/3)*86-39;
    Join(j==2?blue:cloth,Rim(x,422,z,95,81,13),Rim(x+14,477-9*j,z+11,54,51,14));
   }
  }
  internal void Drain(bool round,bool plate){
   if(round){
    Rod(iron,Y*-11,Y*19,370,32);Rod(black,Y*15,Y*21,328,32);
    Rod(steel,Y*16,Y*24,308,32);Rod(iron,Y*20,Y*26,269,32);
    for(int i=-3;i<=3;i++){
     float w=2*Mathf.Sqrt(252*252-i*i*68*68);
     Box(steel,0,27,i*68,w,8,24,7);
    }
    foreach(int s in ends)Rod(black,P(s*288,21,0),P(s*288,27,0),16);
    return;
   }
   Box(iron,0,0,0,1150,22,590,28);
   Box(black,0,10,0,1080,6,522,20);
   foreach(int s in ends){
    Box(steel,0,16,s*273,1115,12,38,7);
    Box(steel,s*551,16,0,39,12,501,7);
    Box(iron,0,16,s*91,1090,14,28);
    foreach(int k in ends)Rod(zinc,P(s*550,20,k*213),P(s*550,26,k*213),13,6);
   }
   if(plate)Box(iron,0,16,0,1049,15,493,17);
   for(int i=-7;i<=7;i++)Box(plate?steel:iron,i*70,plate?24:17,0,plate?24:35,13,plate?422:502,6);
  }
  internal void Spool(){
   Rod(black,Y*58,Y*714,209,24);
   for(int i=0;i<16;i++)
    Rod(i%4==0?iron:black*.88f,Y*(62+i*40),Y*(97+i*40),225+(i%3)*3,24);
   foreach(int j in new[]{0,704}){
    Rod(oak,Y*j,Y*(j+65),300,32);
    Rod(iron,Y*(j+63),Y*(j+69),87,16);
    Rod(black,Y*(j+64),Y*(j+71),51,16);
    for(int i=0;i<6;i++){
     var p=P(141*Mathf.Cos(i*Mathf.PI/3),j+61,141*Mathf.Sin(i*Mathf.PI/3));
     Rod(steel,p,p+Y*15,21,6);
    }
   }
   for(int i=-2;i<=2;i++)Box(cloth,0,769,i*111+13,2*Mathf.Sqrt(292*292-(i*111+13)*(i*111+13)),4,9);
  }
  internal void Hose(){
   // One closed tube cross-section along a loose spiral with two couplings.
   var path=new System.Collections.Generic.List<V>();
   path.Add(P(-500,2,260));
   path.Add(P(-310,2,251));
   path.Add(P(-110,2,271));
   for(int i=0;i<=64;i++){
    float a=i*Mathf.PI/12,r=270-i*2.15f;
    path.Add(P(133+r*Mathf.Sin(a),2,r*Mathf.Cos(a)));
   }
   V[] prev=null;
   for(int i=0;i<path.Count;i++){
    V p=path[i],d=(path[Mathf.Min(path.Count-1,i+1)]-path[Mathf.Max(0,i-1)]).normalized;
    V w=V.Cross(d,Y);
    var ring=new V[8];
    for(int k=0;k<8;k++){
     float u=k*Mathf.PI/4;
     ring[k]=p+(Y*Mathf.Cos(u)+w*Mathf.Sin(u))*14;
    }
    if(i>0)Join(black,prev,ring,false);
    prev=ring;
   }
   foreach(int i in new[]{0,path.Count-1}){
    V p=path[i],d=(p-path[i==0?1:i-1]).normalized;
    Rod(steel,p-d*15,p+d*31,19,10);
    Rod(oak,p+d*23,p+d*45,22,6);
    Rod(iron,p+d*40,p+d*62,14,10);
    Rod(black,p+d*60,p+d*65,9,10);
   }
  }
  void Sack(float x,float z,float w,float h,float d,Color c,int s){
   V[] a=Rim(x,0,z,w*.82f,d*.77f,d*.19f),b=Rim(x,h*.35f,z,w,d,d*.25f);
   var p=P(x+s*56,h,z-17);
   V[] e=Rim(p.x,h,p.z,44,37,11);
   Join(c,a,b,false);
   for(int i=0;i<8;i++){
    int j=(i+1)%8;V mid=(b[i]+b[j]+p)*.3333f+Y*(11+7*(i%3));
    Face(c,b[i],b[j],mid);Face(c*.89f,b[j],e[j],mid);Face(c,e[j],e[i],mid);Face(c,b[i],mid,e[i]);
   }
   Rod(black,p-Y*7,p+Y*12,32,8,21);
   Rod(c,p+Y*5,p+Y*34+X*(12*s),17,8,36);
  }
  internal void Scatter(string id,V[] points){
   // 24 unrelated cuboids in each of the four original street traces.
   // Preserve the concrete spill and scraps at the actual source coordinates.
   bool spill=id=="s:11-15";
   for(int i=0;i<24;i++){
    var box=new Bounds(points[i*36],V.zero);
    for(int j=1;j<36;j++)box.Encapsulate(points[i*36+j]);
    V p=box.center*1000;
    float x=box.size.x*500,z=box.size.z*500;
    if(!spill&&Mathf.Abs(p.z)<113&&Mathf.Abs(p.x)<373)continue;
    int sign=i%2==0?1:-1;
    var a=Rim(p.x,-7,p.z,x*2,z*2,Mathf.Min(x,z)*.4f);
    var b=Rim(p.x+sign*x*.24f,6+i%6*3,p.z-4,x*1.1f,z*1.34f,Mathf.Min(x,z)*.27f);
    b[1]+=Y*8;b[6]-=Y*6;
    Color c=spill?(i%4==0?rust:steel):(i%3==0?zinc:cloth);
    Join(c,a,b,false);
    for(int j=0;j<8;j++)Face(c,b[j],b[(j+1)%8],P(p.x,21+i%6*3,p.z));
   }
   if(!spill){
    int s=id=="s:16-06"?-1:1;
    Sack(-205,67*s,385,id=="s:24-52"?105:141,233,iron,s);
    Sack(118,-68*s,319,105,207,id=="s:13-31"?black:paint*.6f,-s);
    Sack(321,131*s,196,63,149,cloth*.8f,s);
   }
  }
  internal void Post(bool phone){
   Box(iron,0,27,0,470,54,465,65);
   foreach(int i in ends)foreach(int j in ends)
    Rod(steel,P(166*i,51,163*j),P(166*i,73,163*j),24,6);
   Rod(iron,Y*45,Y*129,159,16,120);
   Rod(paint,Y*124,Y*(phone?409:744),110,16,91);
   if(!phone){
    foreach(int y in new[]{184,584,664,733})Rod(y==584||y==664?zinc:iron,Y*y,Y*(y+36),112,16);
    Rod(iron,Y*765,Y*825,109,16,36);return;
   }
   Box(paint,0,580,-64,402,429,228,39);
   Box(iron,0,592,56,341,333,28,13);
   Box(steel,54,598,73,166,280,15);
   Box(black,54,697,85,110,24,14);
   for(int i=-1;i<=1;i++)for(int j=0;j<4;j++)Box(iron,54+i*39,498+j*41,89,29,30,21,4);
   Box(blue,0,806,0,490,48,462,29);
   foreach(int j in ends){
    Box(blue,217*j,635,-22,27,319,351,7);
    Rod(black,P(-104,582+j*107,67),P(-104,582+j*107,145),48,12,37);
   }
   Rod(black,P(-104,465,142),P(-104,695,142),26,10);
   V a=P(-104,455,141);
   for(int i=1;i<=12;i++){
    float t=i/12f;V b=P(-104+151*t,455-243*4*t*(1-t)-61*t,141-102*t);
    Rod(iron,a,b,10,6);a=b;
   }
  }
 }
}
