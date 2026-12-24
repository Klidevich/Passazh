using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Models126 {
 internal sealed partial class Builder {
  // Thin hardware is modelled in millimetres, in the same frame as the mount.
  void Rod(Color tint,V a,V b,float r,float end,int n=10){
   V axis=(b-a).normalized;
   V x=V.Cross(axis,Mathf.Abs(axis.y)>.9f?V.right:V.up).normalized,y=V.Cross(axis,x);
   V Side(int i)=>Mathf.Cos(i*2*Mathf.PI/n)*x+Mathf.Sin(i*2*Mathf.PI/n)*y;
   for(int i=0;i<n;i++){
    V s=Side(i),t=Side(i+1);
    Face(a+r*s,a+r*t,b+end*t,b+end*s,tint);
   }
   for(int i=1;i<n-1;i+=2){
    V s=Side(i),t=Side(i+1),u=Side(i+2);
    Face(a+r*Side(0),a+r*u,a+r*t,a+r*s,tint);
    Face(b+end*Side(0),b+end*s,b+end*t,b+end*u,tint);
   }
  }
  internal void Cargo(int serial){
   Color enamel=serial%5==1?new Color(.43f,.55f,.61f):serial%5==2?new Color(.69f,.43f,.30f):new Color(.36f,.61f,.56f);
   var frame=Color.Lerp(enamel,Black,.28f);
   Box(enamel,0,690,0,2480,1310,5870);
   foreach(int s in new[]{-1,1}){
    Box(frame,0,690,s*2940,2520,1340,30);
    foreach(int y in new[]{58,1344}){
     Box(frame,s*1256,y,0,86,110,6050);
     Box(frame,0,y,s*2996,2470,110,83);
    }
    for(int k=-10;k<=10;k++)Box(enamel,1260*s,697,k*272,58,1180,124);
    for(int k=-3;k<=3;k++)Box(enamel,k*304,700,s*2970,154,1180,40);
    foreach(int z in new[]{-2965,2965}){
     Box(frame,s*1233,700,z,120,1398,144);
     foreach(int y in new[]{67,1333}){
      Box(Steel,s*1234,y,z,128,134,148);
      Box(Black,s*1234,y,z+Mathf.Sign(z)*75,66,42,6);
      Box(Black,s*1300,y,z,6,44,74);
     }
    }
    Box(Black,586*s,700,2994,1171,1190,8);
    Box(enamel,586*s,700,3009,1146,1166,30);
    foreach(int x in new[]{179,871}){
     Rod(Steel,new V(s*x,77,3051),new V(s*x,1320,3051),17,17);
     foreach(int y in new[]{147,628,1242})Box(frame,s*x,y,3054,98,62,47);
     Box(Edge,s*(x-70),472,3068,201,23,24);
     Box(Black,s*(x-111),470,3074,34,94,28);
    }
    foreach(int y in new[]{216,704,1154}){
     Box(Steel,s*1109,y,3032,220,63,18);
     Rod(Black,new V(s*1180,y-54,3050),new V(s*1180,y+54,3050),23,23);
    }
    Box(Manila,526*s,975,3028,327,208,10);
    for(int k=0;k<4;k++)Box(Black,526*s,1030-37*k,3036,k==2?201:241,13,9);
    Box(Black,532*s,1224,3030,492,94,9);
    for(int k=-2;k<=2;k++)Box(Ochre,532*s+92*k,1224,3038,45,91,9,-28);
    foreach(int z in new[]{-870,870})Box(Black,1298*s,65,z,9,65,278);
   }
   for(int i=-10;i<=10;i++)Box(enamel,0,1353,i*270,2400,23,118);
  }
  internal void Tool(){
   Color red=new Color(.83f,.20f,.106f);
   // Handles follow curved forged shanks. A transverse pin joins the two halves.
   foreach(int side in new[]{-1,1}){
    V P(float x,float z)=>new V(side*x,10,z);
    Rod(Steel,P(0,35),P(16,-5),7,6);
    Rod(red,P(16,3),P(18,-7),11,9);
    Rod(red,P(18,-7),P(29,-65),9,10);
    Rod(red,P(29,-65),P(32,-101),10,8);
    for(int i=0;i<8;i++)Rod(Black,P(25+i*.7f,-48-6*i),P(25.15f+i*.7f,-49.2f-6*i),10,10);
    Rod(Black,P(32,-101),P(32,-104),8,6);
    Rod(Steel,P(6,33),P(11,54),10,8);
    Rod(Steel,P(11,54),P(7,82),8,5);
    Box(Edge,5*side,10,76,6,8,19);
    for(int i=0;i<5;i++)Box(Black,2*side,10,69+3*i,1,7,1);
   }
   Rod(Steel,new V(0,2,34),new V(0,18,34),15,15,20);
   Rod(Black,new V(0,18,34),new V(0,19,34),9,9,16);
   Rod(Edge,new V(0,19,34),new V(0,21,34),7,6,16);
  }
  internal void Supply(){
   Box(Frame,0,69,0,292,130,202);
   Box(Black,0,70,102,288,126,6);
   Box(Steel,0,133,0,300,6,211);
   for(int j=-5;j<=5;j++)Box(Black,0,136,j*12,154,3,7);
   foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1}){
    Rod(Black,new V(127*i,0,j*80),new V(127*i,6,j*80),12,12);
    Rod(Steel,new V(127*i,136,j*80),new V(127*i,139,j*80),5,5,6);
   }
   Box(Edge,64,78,106,82,47,5);
   Box(Maroon,111,42,110,21,32,14);
   for(int i=0;i<3;i++)Box(Black,64,88-9*i,110,58,4,4);
   for(int i=0;i<5;i++)Pin(Steel,-114+25*i,76,102,10,15);
  }
  internal void Reflectors(){
   // The original lamp covers and windshield share one mesh and material.
   // Stay in the two lower pockets in raw Z-up Hyundai_HD78_Glass_LOD0 space.
   foreach(int side in new[]{-1,1}){
    var normal=new V(1,.24f*side,-.11f).normalized;
    toLocal=Matrix4x4.TRS(new V(4.151f,.692f*side,.809f),Quaternion.LookRotation(normal,V.forward),V.one*.001f);
    Rod(Black,new V(0,0,-13),V.zero,76,80,32);
    for(int k=0;k<32;k++){
     V At(int i,float radius,float depth)=>new V(radius*Mathf.Cos(i*Mathf.PI/16),radius*Mathf.Sin(i*Mathf.PI/16),depth);
     var tint=k%2==0?Steel:Edge;
     Face(At(k,15,2),At(k,71,13),At(k+1,71,13),At(k+1,15,2),tint);
     Face(At(k,71,13),At(k,78,10),At(k+1,78,10),At(k+1,71,13),Steel);
    }
    Rod(Manila,V.zero,V.forward*14,15,13,16);
    toLocal=Matrix4x4.TRS(new V(4.113f,.809f*side,.830f),Quaternion.LookRotation(new V(1,.47f*side,-.12f),V.forward),V.one*.001f);
    Box(Maroon,0,0,0,53,172,11);
    for(int k=-5;k<=5;k++)Box(Ochre,0,14*k,7,48,9,7);
   }
  }
  internal bool LooseSheets(MeshFilter f,V[] v){
   // Preserve the measured heading, dimensions and stacking order. The
   // gap at boxes 20..22 belongs to the absent carton, never to a sheet.
   Begin(f,V.zero,Quaternion.identity);
   toLocal=Matrix4x4.identity;
   for(int page=0;page<13;page++){
    int start=36*(page*5+(page<4?0:3));
    V origin=v[start],diagonal=V.zero,along=V.zero;
    for(int k=1;k<36;k++){
     var a=v[start+k]-origin;a.y=0;
     if(a.sqrMagnitude>diagonal.sqrMagnitude)diagonal=a;
     if(a.sqrMagnitude>.001f&&(along==V.zero||a.sqrMagnitude<along.sqrMagnitude))along=a;
    }
    V up=diagonal-along;
    if(along.magnitude<.10f||up.magnitude<.14f||Mathf.Abs(V.Dot(along.normalized,up.normalized))>.002f)return false;
    if(V.Cross(up,along).y<0){origin+=along;along=-along;}
    origin.y=v[start].y;
    for(int k=1;k<36;k++)origin.y=Mathf.Min(origin.y,v[start+k].y);
    int tile=(page*3+page/4)&3;
    void Corner(float u,float w){
     float curl=Mathf.Max(0,(page%2==0?u:1-u)-.70f)*Mathf.Max(0,w-.65f);
     V point=origin+along*u+up*w+V.up*(.00036f+.034f*curl);
     Point(point,Edge,new Vector2((tile+.012f+.976f*u)*.25f,(.012f+.976f*w)*.2f));
    }
    for(int row=0;row<4;row++)for(int col=0;col<4;col++){
     int k=positions.Count;
     float a=col*.25f,b=row*.25f;
     Corner(a,b);Corner(a,b+.25f);Corner(a+.25f,b+.25f);Corner(a+.25f,b);
     Quad(body,k);
    }
   }
   return true;
  }
  internal void Ledger(){
   current=form;
   Box(Maroon,0,2,0,254,4,210);
   foreach(int s in new[]{-1,1}){
    for(int i=0;i<5;i++)Box(i%2==0?Manila:Edge,62*s,5+2*i,0,122,2,204-i);
    int tile=s>0?1:0;
    for(int i=0;i<10;i++){
     int k=positions.Count;
     void Page(float u,float v){
      float rise=10*Mathf.Sin(u*Mathf.PI)*(1-.5f*u);
      var p=new V((1+122*u)*s,14+rise,(v-.5f)*199);
      Point(p,Edge,new Vector2((tile+.012f+.976f*(s>0?u:1-u))*.25f,(.012f+.976f*v)*.2f));
     }
     float a=i*.1f,b=(i+1)*.1f;
     if(s>0){Page(a,0);Page(a,1);Page(b,1);Page(b,0);}
     else{Page(b,0);Page(b,1);Page(a,1);Page(a,0);}
     Quad(print,k);
    }
   }
   Box(Maroon,0,15,-18,4,2,230);
  }
  internal void Mixer(){
   var chrome=new Color(.80f,.82f,.79f);
   void Tube(V a,V b,float radius)=>Rod(chrome,a,b,radius,radius,14);
   Rod(Steel,new V(0,-16,0),new V(0,12,0),37,33,20);
   Rod(chrome,new V(0,12,0),new V(0,99,0),29,23,20);
   Tube(new V(0,69,0),new V(58,69,0),16);
   Tube(new V(58,57,0),new V(58,147,0),6);
   Tube(new V(0,97,0),new V(0,168,0),11);
   V p=new V(0,168,0);
   for(int k=1;k<=12;k++){
    float a=k*Mathf.PI/12;
    V q=new V(0,168+90*Mathf.Sin(a),90-90*Mathf.Cos(a));
    Tube(p,q,11);p=q;
   }
   Tube(p,new V(0,142,180),14);
   Rod(Black,new V(0,142,180),new V(0,139,180),11,11);
  }
 }
}
