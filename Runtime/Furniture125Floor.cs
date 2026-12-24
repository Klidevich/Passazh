using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Furniture125 {
 sealed partial class Shapes {
  internal bool Part(string id){
   switch(id){
    case "1:07-02":ChoppingBlock();break;
    case "1:12-05":case "1:12-06":case "a:04-05":case "a:18-04":Stand(id);break;
    case "1:14-07":DressForm();break;
    case "1:17-02":case "1:17-03":case "1:17-04":Tripod(id);break;
    case "1:18-02":Cards();break;
    case "1:23-01":case "2:23-01":case "2:24-01":case "2:28-07":case "b:01-06":Screen(id);break;
    case "2:37-06":case "b:36-01":case "b:36-02":Bench(id);break;
    case "a:08-03":case "a:15-04":Machine(id=="a:08-03");break;
    case "b:39-02":Trough();break;
    case "b:40-04":Ladder();break;
    case "b:35-01":case "b:35-02":ShowerPanel(id=="b:35-01");break;
    default:return false;
   }
   return true;
  }
  void Bolt(float x,float y,float z,float r=6){
   Rod(P(x,y,z),P(x,y,z-4),r,Zinc,6);
  }
  void ChoppingBlock(){
   // End-grain butcher block, draw bands and a raised cast iron cradle.
   for(int i=0;i<4;i++){
    float a=i*Mathf.PI*.5f+.785f;
    V foot=At(a,0,264),neck=At(a,421,213);
    Rod(foot,neck,25,Cast);Rod(foot,foot+V.up*22,33,Ink);
    Rod(At(a,132,248),At(a+Mathf.PI*.5f,132,248),12,Cast);
   }
   Disc(407,286,30,Cast);Disc(435,294,335,Wood,32);
   foreach(int y in new[]{468,695}){
    Disc(y,300,32,Steel,32);
    Box(0,y-3,-296,60,38,12,Cast);
    Bolt(-17,y+16,-302);Bolt(17,y+16,-302);
   }
   for(int i=0;i<18;i++){
    float a=i*.349066f;
    Rod(At(a,438,294),At(a,758,294),1.75f,Rust,5);
   }
   for(int i=-2;i<=2;i++)
    Rod(P(-96+i*33,770,-130+i*12),P(48+i*23,770,109-i*18),1.15f,Cast,5);
  }
  void Stand(string id){
   bool red=id=="a:04-05",jack=id=="a:18-04";
   Color paint=red?Red:jack?Teal:Steel;
   foreach(int x in new[]{-201,201}){
    foreach(int z in new[]{-201,201}){
     Box(x,0,z,68,16,68,Ink);Box(x,16,z,43,360,43,paint);
     Box(x,345,z,54,30,54,Cast);
    }
    Box(x,102,0,26,33,401,Cast);
    Rod(P(x,124,201),P(x,358,-201),11,Steel);
    Box(x,405,201,36,416,42,paint);
   }
   Box(0,366,0,490,40,490,paint);
   Box(0,406,0,483,12,482,Ink);
   Box(0,770,201,486,60,42,paint);
   foreach(int x in new[]{-201,201}){Bolt(x,390,-246,9);Bolt(x,798,180,9);}
   if(red){
    Disc(418,106,22,Cast);Disc(440,101,267,Red);
    Tube(P(0,707,0),P(0,741,0),101,39,Red);
    Disc(741,28,44,Brass);Box(39,771,0,160,14,30,Cast);
    Box(62,796,0,123,9,24,Red);Box(0,517,-97,72,109,17,Paper);
    for(int i=0;i<4;i++)Box(0,530+i*17,-106,50,5,3,Ink);
    Rod(P(-25,758,0),P(-125,707,0),11,Ink);
    Rod(P(-125,707,0),P(-123,471,0),12,Ink);
   }else if(jack){
    Box(0,418,0,301,39,194,Teal);Disc(457,79,157,Cast);
    Disc(614,83,27,Teal);Disc(641,45,103,Steel);
    for(int j=0;j<6;j++)Disc(663+11*j,49,4,Cast,16);
    Disc(744,77,25,Ink);Rod(P(116,450,0),P(116,517,0),27,Cast);
    Rod(P(116,517,0),P(210,685,-138),11,Steel);
    Rod(P(199,665,-121),P(228,718,-166),15,Ink);
   }else{
    Box(0,418,0,479,38,479,Wood);Box(0,478,201,447,292,27,Cast);
    for(int j=0;j<7;j++)Box(-174+j*58,498,178,26,252,31,Steel);
    for(int i=0;i<5;i++)Box(-186+i*93,409,-231,42,43,26,Brass);
   }
  }
  void DressForm(){
   Disc(0,178,23,Cast);Disc(23,126,17,Wood);Disc(40,27,327,Steel);
   Disc(237,40,43,Brass);Rod(P(25,257,0),P(91,257,0),7,Cast);
   int[] y={332,370,415,486,571,639,693,725,742,786};
   int[] w={152,174,158,115,133,173,201,162,63,59};
   int[] d={106,123,121,86,117,131,102,76,58,56};
   V Q(int i,int j){float a=j*Mathf.PI/10;return P(w[i]*Mathf.Cos(a),y[i],d[i]*Mathf.Sin(a));}
   for(int i=0;i<y.Length-1;i++)for(int j=0;j<20;j++){
    V p=Q(i,j),q=Q(i+1,j);
    Face(p,q,Q(i+1,j+1),Q(i,j+1),Paper);
    if(j%5==0)Rod(p,q,2,Wood,6);
    if(i==0)Face(P(0,y[i],0),p,Q(i,j+1),p,Paper,true);
   }
   Disc(782,61,24,Wood);Disc(806,24,24,Brass);
  }
  void Tripod(string id){
   bool camera=id=="1:17-02";
   for(int j=0;j<3;j++){
    float a=j*Mathf.PI*2/3;
    var low=At(a,9,194);var high=At(a,464,24);
    Rod(low,high,9,Steel);Rod(low,low+V.up*16,13,Ink);
    Rod(V.Lerp(low,high,.46f),high,14,Cast);
    Rod(At(a,194,125),P(0,258,0),5,Steel);
   }
   Disc(230,12,432,Steel);Disc(450,39,44,Cast);
   Disc(510,20,19,Brass);
   if(camera){
    Disc(650,34,49,Cast);Box(0,696,0,185,112,97,Ink);
    Box(0,807,0,66,23,63,Cast);Box(-73,703,-49,36,96,39,Cast);
    Rod(P(0,749,-43),P(0,749,-104),42,Steel,18);
    Rod(P(0,749,-103),P(0,749,-127),46,Ink,18);
    Rod(P(0,749,-127),P(0,749,-129),33,Blue,18);
    Rod(P(0,665,0),P(109,590,121),7,Ink);
   }else{
    Disc(633,12,190,Cast);
    for(int j=0;j<12;j++){
     float a=j*Mathf.PI/6,b=(j+1)*Mathf.PI/6;
     V p=At(a,579,146),q=At(b,579,146);
     Color fabric=id=="1:17-03"?Paper:Steel;
     Face(p,q,At(b,671,131),At(a,671,131),fabric);
     Face(At(a,671,131),At(b,671,131),P(0,757,0),p,fabric,true);
     Rod(p,At(a,671,131),3,Cast,6);Rod(At(a,671,131),P(0,757,0),3,Cast,6);
    }
    Disc(757,18,28,Ink);Disc(785,7,45,Brass);
   }
  }
  void Cards(){
   Disc(0,262,25,Cast);Disc(25,203,18,Teal);Disc(43,27,727,Steel);
   for(int j=0;j<3;j++){
    int y=93+j*212;
    Disc(y,253,12,Cast);Hoop(y+59,264,4,Steel,24);
    for(int i=0;i<12;i++){
     float a=2*Mathf.PI*i/12;
     V o=At(a,y+12,238),right=P(-Mathf.Sin(a),0,Mathf.Cos(a))*54;
     V up=P(-16*Mathf.Cos(a),151,-16*Mathf.Sin(a));
     Face(o-right,o-right+up,o+right+up,o+right,Paper);
     V p=o+At(a,0,1.5f);
     Face(p-.89f*right+up*.18f,p-.89f*right+up*.93f,p+.89f*right+up*.93f,p+.89f*right+up*.18f,
          (i+j)%3==0?Teal:(i+j)%3==1?Rust:Blue);
     Rod(At(a+.262f,y,249),At(a+.262f,y+135,261),3,Steel,6);
    }
   }
   Disc(718,63,38,Red);
  }
 }
}
