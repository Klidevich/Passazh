using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Furniture125 {
 sealed partial class Shapes {
  void ShowerPanel(bool head){
   // A narrow wall fitting beside the existing shower cabin. Its rail,
   // controls and outlet stay inside the 94 mm deep original envelope.
   Box(0,0,29,810,437,28,Steel);
   Box(0,14,12,782,409,13,Enamel);
   foreach(int x in new[]{-367,367})foreach(int y in new[]{35,401})Bolt(x,y,5,8);
   foreach(int x in new[]{-239,239}){
    Rod(P(x,54,10),P(x,54,-18),32,Steel,16);
    Rod(P(x,54,-18),P(x,54,-38),21,x<0?Red:Blue,16);
    Rod(P(x,54,-8),P(0,54,-8),10,Zinc);
   }
   Rod(P(0,38,-8),P(0,390,-8),12,Cast);
   foreach(int y in new[]{60,221,361})Rod(P(0,y,-8),P(0,y+19,-8),19,Steel,12);
   Rod(P(0,386,-8),P(88,386,-8),11,Zinc);
   Rod(P(88,386,-8),P(88,354,-8),14,Brass);
   if(head){
    Tube(P(88,354,-8),P(88,327,-8),14,35,Steel,18);
    Rod(P(88,327,-8),P(88,324,-8),31,Ink,18);
    for(int i=0;i<8;i++){
     var a=P(88,323,-8)+At(i*.785398f,0,21);
     Rod(a,a+V.up*3,3,Zinc,6);
    }
   }
  }
  void Screen(string id){
   bool leaf=id=="b:01-06",cash=id=="1:23-01"||id=="2:23-01";
   Color tint=leaf?Wood:cash?Teal:id=="2:24-01"?Zinc:Steel;
   foreach(int x in new[]{-651,651}){
    Box(x,0,0,93,26,320,Cast);
    foreach(int z in new[]{-129,129}){
     Box(x,26,z,36,1673,38,tint);
     Box(x,26,z,48,46,49,Steel);
    }
    Box(x,1675,0,46,40,287,tint);
   }
   // Keep the four shelf levels, including the complete horizontal support faces.
   foreach(int y in new[]{69,588,1107,1626}){
    Box(0,y+73,0,1590,31,320,tint);
    foreach(int z in new[]{-139,139})Box(0,y,z,1581,73,28,Cast);
    foreach(int x in new[]{-651,-541,541,651})Bolt(x,y+47,-153,7);
    Box(0,y+20,-154,135,37,5,Steel);
    Box(-18,y+28,-157,68,12,3,Ink);
   }
   if(leaf){
    // A detached pair of inset panels stored upright on its support.
    foreach(int x in new[]{-301,301}){
     Box(x,60,26,593,1618,58,Wood);
     for(int j=0;j<3;j++){
      float y=207+j*516;
      Box(x,y,-9,451,342,36,Rust);
      Box(x,y+19,-30,417,304,20,Wood);
      foreach(int a in new[]{-1,1})Box(x+a*243,y,-7,29,342,47,Wood);
     }
    }
    foreach(int x in new[]{-94,94}){Box(x,853,-67,32,144,92,Brass);Bolt(x,961,-113);}
   }else{
    Box(0,169,74,1284,429,22,tint);
    Box(0,173,56,1235,402,19,Steel);
    for(int x=-540;x<=540;x+=90){
     if(cash&&Mathf.Abs(x)<165)continue;
     Rod(P(x,680,38),P(x,1633,38),cash?10:6,tint,8);
    }
    Box(0,1359,37,1317,33,41,tint);
    if(cash){
     Box(0,829,42,345,536,17,tint);
     for(int j=0;j<5;j++)Box(0,946+j*54,30,219,18,8,Ink);
     Box(0,689,-24,328,14,242,Steel);
     foreach(int x in new[]{-173,173})Box(x,693,0,18,656,96,Cast);
    }else{
     for(int j=0;j<6;j++)Box(0,750+j*155,38,1313,24,18,tint);
    }
   }
  }
  void Bench(string id){
   bool barrier=id=="2:37-06";
   Color finish=barrier?Red:id=="b:36-02"?Wood:Paper;
   foreach(int x in new[]{-748,748}){
    foreach(int z in new[]{-184,184}){
     Box(x,0,z,45,19,45,Ink);Box(x,19,z,37,407,37,Cast);
     Box(x,375,z,44,37,43,Steel);
    }
    Box(x,389,0,62,32,428,Steel);
    Box(x,143,0,25,30,381,Cast);
    Rod(P(x,168,-183),P(x,389,183),12,Cast);
   }
   Box(0,158,-181,1496,32,28,Cast);
   for(int i=0;i<6;i++){
    int z=-185+i*74;
    Box(0,421,z,1760,45,69,finish*(1-.05f*(i%3)));
    Box(0,466,z,1752,4,63,finish*(1-.05f*(i%3)));
    foreach(int x in new[]{-748,748})
     Rod(P(x,469,z),P(x,471,z),5,Steel,8);
   }
   if(barrier)for(int j=0;j<10;j++)Box(-804+175*j,424,-220,83,40,5,Paper);
  }
  void Ladder(){
   foreach(int sign in new[]{-1,1}){
    foreach(int side in new[]{-1,1}){
     V foot=P(438*sign,0,263*side),top=P(0,850,263*side);
     Box(foot.x,0,foot.z,64,39,62,Ink);
     Rod(foot+V.up*21,top,21,Steel);
     Rod(foot+V.up*23,top-V.forward*side*15,11,Zinc);
     Rod(V.Lerp(foot,top,.25f),V.Lerp(foot,top,.27f),25,Cast);
    }
    for(int j=1;j<=4;j++){
     int y=j*183;
     float x=438*sign*(1-y/850f);
     Box(x,y,0,88,25,521,Steel);
     for(int n=-1;n<=1;n++)Box(x+22*n,y+25,0,11,3,519,Cast);
     Bolt(x,y+16,-281);
    }
    Rod(P(-236,396,sign*276),P(235,407,sign*276),9,Brass);
    Rod(P(0,848,sign*245),P(0,848,sign*294),33,Cast,16);
   }
   Box(0,863,0,213,37,509,Teal);
  }
  void Trough(){
   foreach(int x in new[]{-506,506}){
    foreach(int z in new[]{-281,281}){
     Box(x,0,z,65,21,58,Cast);Rod(P(x,19,z),P(x,610,z),19,Steel);
    }
    Box(x,534,0,59,48,596,Steel);
   }
   // Open twin bowls. The underside and rim have separate faces.
   foreach(int x in new[]{-282,282}){
    V C=P(x,0,0);
    for(int j=0;j<24;j++){
     V a=At(j*Mathf.PI/12,0,1),b=At((j+1)*Mathf.PI/12,0,1);
     V lip(V p,float width,float depth,float y)=>C+P(width*p.x,y,depth*p.z);
     Face(lip(a,99,118,571),lip(a,268,288,773),lip(b,268,288,773),lip(b,99,118,571),Zinc);
     Face(lip(a,268,288,773),lip(a,244,265,787),lip(b,244,265,787),lip(b,268,288,773),Enamel);
     Face(lip(a,244,265,787),lip(a,61,72,599),lip(b,61,72,599),lip(b,244,265,787),Enamel);
    }
    Rod(C+V.up*584,C+V.up*601,95,Steel,24);
    for(int k=-2;k<=2;k++)Box(x+18*k,600,0,8,2,63,Ink);
    Rod(P(x,431,0),P(x,589,0),44,Steel);
    Rod(P(x,431,0),P(x,431,287),34,Cast);
    Rod(P(x,0,287),P(x,431,287),36,Cast);
    Rod(P(x,752,284),P(x,901,284),17,Zinc);
    Rod(P(x,899,284),P(x,899,147),11,Zinc);
    Rod(P(x,899,147),P(x,855,147),13,Steel);
   }
   Box(0,582,299,1190,274,54,Zinc);
   Box(0,854,296,1190,24,66,Steel);
   Box(0,568,0,53,206,541,Zinc);
   Box(0,569,0,1144,18,201,Steel);
  }
  void Machine(bool spin){
   Color body=spin?Teal:Cast;
   for(int i=0;i<4;i++){
    V p=At(.7854f+i*1.5708f,0,235);
    Rod(p,p+V.up*98,31,Cast);Rod(p,p+V.up*21,39,Ink);
   }
   Disc(89,286,29,Steel);Disc(118,269,506,body,32);
   Disc(619,281,37,Steel);Disc(153,277,19,Cast);
   for(int i=0;i<16;i++){
    V p=At(i*Mathf.PI/8,97,278);
    Rod(p,p+V.up*24,8,Zinc,6);
   }
   if(spin){
    Disc(656,259,34,Zinc);Disc(690,215,16,Cast);Disc(706,195,9,Blue,32);
    Hoop(715,191,8,Steel);
    foreach(int x in new[]{-81,81})Rod(P(x,710,0),P(x,760,0),9,Cast);
    Rod(P(-81,760,0),P(81,760,0),10,Cast);
    Box(0,377,-259,213,168,45,Steel);
    Rod(P(-42,468,-279),P(-42,468,-294),48,Ink,20);
    Rod(P(-42,468,-294),P(-42,468,-295),39,Paper,20);
    Rod(P(-42,451,-296),P(-18,491,-296),3,Ink,6);
    foreach(int y in new[]{421,486})Rod(P(60,y,-274),P(60,y,-299),19,y==421?Red:Ink);
    for(int i=0;i<5;i++)Box(0,239+22*i,-269,154,10,19,Ink);
   }else{
    Disc(656,299,39,Ink);Disc(695,205,13,Steel);
    Hoop(708,175,5,Ink);Hoop(708,113,5,Ink);
    Box(0,264,-243,241,247,60,Cast);Box(0,280,-276,204,217,14,Rust);
    for(int j=0;j<5;j++)Box(0,312+j*29,-285,153,13,13,Ink);
    foreach(int y in new[]{304,467})Rod(P(-114,y,-281),P(-114,y+29,-281),13,Steel);
    Rod(P(77,402,-280),P(77,402,-299),12,Steel);
    Rod(P(51,402,-299),P(100,402,-299),9,Brass);
    Rod(P(0,680,233),P(0,770,233),55,Cast,18);
   }
  }
 }
}
