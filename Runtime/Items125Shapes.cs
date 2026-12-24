using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Items125 {
 sealed partial class Builder {
  // A folded wool throw. Build a continuous rippled surface with woven
  // stripes, turned edges and short, irregular tassels on the exposed fold.
  void Wool125(){
   Color wool=new Color(.39f,.48f,.44f);
   Soft(0,0,0,756,34,621,wool*.77f);
   Soft(11,26,-8,731,34,622,wool*.91f,2);
   const int W=32,D=26;
   V Top(int i,int j){
    float u=i/(float)W,t=j/(float)D;
    float x=(u-.5f)*689-11+16*t+5*Mathf.Sin(10*t);
    float z=(t-.5f)*603-16+9*Mathf.Sin(15*u+t)+16*u;
    float y=73+7*Mathf.Sin(19*u+2*t)+4*Mathf.Sin(39*u-3*t)+6*Mathf.Cos(15*t+3*u);
    return P(x,y,z);
   }
   V Down(V pt)=>P(pt.x*.976f,43,pt.z*.962f);
   for(int i=0;i<W;i++)for(int j=0;j<D;j++){
    V a=Top(i,j),b=Top(i,j+1),c=Top(i+1,j+1),d=Top(i+1,j);
    int edge=Mathf.Min(i,W-i-1),cross=Mathf.Min(j,D-j-1);
    Color tint=edge==2||cross==2?Ink:edge==4||cross==4?Paper*.75f:
     edge==3||cross==3?Rust:((i/6+j/6)%2==0?wool:wool*.86f);
    Face(a,b,c,d,tint);
    if(i==0)Face(a,Down(a),Down(b),b,wool*.63f);
    if(i==W-1)Face(c,Down(c),Down(d),d,wool*.70f);
    if(j==D-1)Face(b,Down(b),Down(c),c,wool*.80f);
    if(j==0){
     Face(d,Down(d),Down(a),a,wool*.69f);
     V knot=(a+d)*.5f,tip=knot+P(6*Mathf.Sin(3*i),-14-6*Mathf.Cos(i),-27);
     Rod(knot,tip,3,Paper*.78f,5);
     Rod(tip,tip+P(-5,-16-5*Mathf.Cos(2*i),-9),2,Paper*.68f,5);
    }
   }
  }
  void Jacket125(){
   Color shell=new Color(.28f,.34f,.295f);
   Soft(0,0,0,538,99,385,shell);
   // Sleeves cross the body in opposite directions. Stitch the cuffs
   // into the same local space to keep them attached when the bench moves.
   for(int side=-1;side<=1;side+=2){
    V Sleeve(int i,int j){
     float t=i/16f,a=j*Mathf.PI/7;
     float w=(1-.26f*t)*(1+.065f*Mathf.Cos(32*t)+.07f*Mathf.Sin(3*a+9*t));
     return P(side*(-243+383*t),104+23*Mathf.Sin(3*t)+34*w*Mathf.Sin(a),
      side*(111-67*t+24*Mathf.Sin(4*t)+69*w*Mathf.Cos(a)));
    }
    for(int i=0;i<16;i++)for(int j=0;j<14;j++){
     V a=Sleeve(i,j),b=Sleeve(i+1,j),c=Sleeve(i+1,j+1),d=Sleeve(i,j+1);
     Face(a,b,c,d,i>=14?Ink:(j==4?shell*.65f:shell));
     if(i==15)Face(c,b,(Sleeve(16,0)+Sleeve(16,7))*.5f,V.zero,Ink,true);
     if(i==0)Face(a,d,(Sleeve(0,0)+Sleeve(0,7))*.5f,V.zero,shell,true);
    }
   }
   Rod(P(-236,92,0),P(235,102,0),4,Zinc,6);
   Box(210,104,0,22,6,9,Steel);
   for(int i=0;i<12;i++){
    float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
    V Collar(float t)=>P(-177-69*Mathf.Sin(t),97+37*Mathf.Sin(t),86*Mathf.Cos(t));
    Rod(Collar(a),Collar(b),16,Cast,8);
   }
  }
  // Contoured fabric with a slightly pinched seam and irregular shoulders.
  void Soft(float x,float y,float z,float w,float h,float d,Color c,float phase=0){
   const int n=32;
   float[] hs={0,.12f,.42f,.49f,.52f,.81f,.95f,1};
   float[] rs={.79f,.95f,.99f,1,.985f,.947f,.824f,.57f};
   float Curve(float t)=>Mathf.Sign(t)*Mathf.Pow(Mathf.Abs(t),.46f);
   V Pt(int i,int j){
    float a=2*Mathf.PI*(i%n)/n;
    float r=rs[j]*(.985f+.015f*Mathf.Sin(7*a+phase));
    float b=hs[j]+.026f*Mathf.Cos(5*a+phase)*Mathf.Sin(hs[j]*Mathf.PI);
    return P(x+Curve(Mathf.Cos(a))*r*w*.5f,y+h*b,z+Curve(Mathf.Sin(a))*r*d*.5f);
   }
   for(int i=0;i<n;i++){
    for(int j=0;j<7;j++)Face(Pt(i,j),Pt(i,j+1),Pt(i+1,j+1),Pt(i+1,j),j==2?c*.68f:c);
    Face(P(x,y,z),Pt(i,0),Pt(i+1,0),V.zero,c,true);
    Face(P(x,y+h,z),Pt(i+1,7),Pt(i,7),V.zero,c,true);
   }
  }
  void Bag(float w,float d,Color col){
   Soft(0,0,0,w,447,d,col);
   Soft(0,400,0,w*.93f,83,d*.87f,col*.82f,2);
   foreach(int s in new[]{-1,1}){
    float x=s*w*.251f;
    foreach(int t in new[]{-1,1}){
     Rod(P(x,48,t*d*.43f),P(x,223,t*d*.482f),15,Cast);
     Rod(P(x,223,t*d*.482f),P(x,413,t*d*.42f),15,Cast);
     Box(x,308,t*d*.457f,48,48,17,Zinc);
     Box(x,315,t*d*.46f,29,30,20,Cast);
    }
    Rod(P(x,411,0),P(x*.45f,548,0),12,Cast);
    Rod(P(x,420,-d*.4f),P(x,420,d*.4f),15,Cast);
   }
   Rod(P(-w*.124f,546,0),P(w*.124f,546,0),17,Ink);
   Soft(0,98,-d*.462f,w*.31f,191,36,col*.83f);
   Box(0,195,-d*.462f-18,93,42,6,Paper);
  }
  void Case(){
   Box(0,0,0,750,411,510,Cast);Box(0,405,0,754,142,514,Steel);
   foreach(int s in new[]{-1,1}){
    foreach(int t in new[]{-1,1}){
     Box(s*371,6,t*252,36,548,34,Zinc);
     for(int i=0;i<6;i++)Rod(P(s*371,36+97*i,t*267),P(s*371,36+97*i,t*270),6,Ink,6);
    }
    Box(s*193,356,-261,58,101,15,Steel);
    Box(s*193,366,-270,35,55,14,Zinc);
    Box(s*193,392,-278,17,14,9,Ink);
    Box(s*377,174,0,18,57,176,Ink);
    Rod(P(s*386,205,-65),P(s*386,205,65),12,Zinc);
   }
   foreach(float y in new[]{4,392,421,526})Box(0,y,0,767,18,526,Zinc);
   Box(0,192,-256,189,78,5,Paper);
   for(int i=0;i<6;i++)Box(-74+29*i,205,-259,9+i,49,3,Ink);
  }
  void Bale(bool pale){
   var c=pale?Paper:Wood;
   for(int i=0;i<17;i++){
    float q=Mathf.Sin(5*i);
    Box(7*q,12*i,6*Mathf.Cos(i*4),1162+15*q,12.5f,780+18*q,c*(.85f+.11f*q));
   }
   foreach(float x in new[]{-394f,346f}){
    foreach(int s in new[]{-1,1})Box(x,2,s*393,34,205,17,Cast);
    Box(x,201,0,34,11,802,Cast);
    Box(x,210,-85,41,7,67,Zinc);
   }
   Box(-95,204,82,190,2,131,Enamel);
   for(int i=0;i<7;i++)Box(-137+7*i,205,85,2+i%4,2,79,Ink);
  }
  void Can(){
   Box(0,0,0,414,353,247,Teal);
   foreach(int s in new[]{-1,1}){
    Rod(P(s*205,1,0),P(s*205,354,0),15,Teal);
    Rod(P(-170,54,s*120),P(170,303,s*120),13,Steel);
    Rod(P(-170,303,s*120),P(170,54,s*120),13,Steel);
    Rod(P(0,176,s*119),P(0,176,s*136),44,Teal,16);
   }
   Box(0,7,0,437,23,273,Cast);Box(0,332,0,432,30,270,Cast);
   Box(0,359,0,407,27,237,Teal);
   for(int i=-1;i<=1;i++){
    Rod(P(-28,380,58*i),P(-9,456,58*i),15,Teal);
    Rod(P(-9,456,58*i),P(151,456,58*i),15,Teal);
    Rod(P(151,456,58*i),P(184,379,58*i),15,Teal);
   }
   Rod(P(-132,384,0),P(-132,411,0),51,Steel,18);
   Rod(P(-132,408,0),P(-132,443,0),59,Red,12);
   Box(-132,441,0,139,14,25,Cast);
  }
  void Tray(bool tin){
   float w=tin?327:744,d=tin?206:294,h=tin?63:48;
   Box(0,0,0,w,6,d,Cast);
   foreach(int s in new[]{-1,1}){
    Box(0,3,s*(d/2-3),w, h,6,Zinc);
    Box(s*(w/2-3),3,0,6,h,d-10,Zinc);
    Rod(P(-w/2,h+4,s*(d/2-3)),P(w/2,h+4,s*(d/2-3)),5,Steel);
    Rod(P(s*(w/2-3),h+4,-d/2),P(s*(w/2-3),h+4,d/2),5,Steel);
   }
   if(!tin){
    for(int i=0;i<7;i++)Rod(P(35*i-110,5,15*Mathf.Sin(i)),P(35*i-110,7+i%2,15*Mathf.Sin(i)),17+i*2,Rust,10);
    return;
   }
   for(int i=0;i<4;i++){
    float z=-74+i*45;
    Rod(P(-144,19,z),P(-20,19,z+9),13,i%2==0?Red:Blue,12);
    Rod(P(-24,19,z+9),P(129,19,z+18),5,Zinc);
    Rod(P(116,19,z+18),P(136,19,z+19),13,Steel,6);
   }
   Rod(P(-108,45,-59),P(102,45,46),10,Zinc);
   Rod(P(-109,30,-59),P(-109,56,-59),22,Steel,6);
   Rod(P(103,30,46),P(103,56,46),20,Steel,6);
  }
  void Collar(bool clamp){
   float r=clamp?164:154,h=clamp?170:150,w=clamp?63:58;
   Rod(P(-w,h,0),P(w,h,0),r,clamp?Cast:Teal,28);
   foreach(int s in new[]{-1,1}){
    Rod(P(s*(w-15),h,0),P(s*(w-4),h,0),r+4,Steel,28);
    Box(0,h-19,s*r,w*1.35f,34,22,Steel);
    Rod(P(0,h-32,s*r),P(0,h+30,s*r),12,Ink,8);
    Rod(P(0,h+16,s*r),P(0,h+33,s*r),18,Zinc,6);
   }
  }
  void Spool(){
   Disc(0,292,43,Wood,32);Disc(41,229,673,Brass,32);Disc(711,292,42,Wood,32);
   for(int i=0;i<34;i++)Disc(44+i*19.6f,242+3*Mathf.Sin(i*2),17,i%3==0?Paper:Brass,28);
   Disc(751,94,16,Steel);Disc(765,58,4,Ink);
   for(int i=0;i<8;i++){
    V p=At(.7854f*i,751,137);
    Rod(p,p+V.up*11,14,Cast,6);
   }
   Rod(P(-96,689,-220),P(127,75,-219),7,Paper);
  }
  // Backplate seats into the measured plaster surface at local -10 to -11 mm.
  void Board(float w,float h,Color c){
   float bottom=218-h*.5f;
   Box(0,bottom,-17,w,h,18,c);
   foreach(int s in new[]{-1,1}){
    Box(0,218+s*(h*.5f-9),-27,w-4,9,10,Steel);
    Box(s*(w*.5f-9),bottom+13,-27,9,h-26,10,Steel);
    foreach(int t in new[]{-1,1})Rod(P(s*(w*.5f-25),218+t*(h*.5f-25),-25),P(s*(w*.5f-25),218+t*(h*.5f-25),-31),6,Ink,6);
   }
  }
  void Clock(bool red){
   var rim=red?Rust:Cast;
   Rod(P(0,218,-7),P(0,218,-33),210,rim,48);
   Rod(P(0,218,-31),P(0,218,-36),190,Zinc,48);
   Rod(P(0,218,-35),P(0,218,-38),182,Paper,48);
   V Dial(float mark,float r,float z){
    float a=mark*Mathf.PI/30;
    return P(Mathf.Sin(a)*r,218+Mathf.Cos(a)*r,z);
   }
   for(int i=0;i<60;i++){
    bool hour=i%5==0;
    Rod(Dial(i,hour?135:152,-38),Dial(i,166,-38),hour?5:1.75f,hour?Ink:Cast,6);
   }
   float t=red?12:42;
   Rod(Dial(t,-18,-41),Dial(t,96,-41),7,Ink,8);
   Rod(Dial(53,-22,-44),Dial(53,138,-44),4,Cast,8);
   Rod(Dial(25,-35,-47),Dial(25,150,-47),2,Red,6);
   Rod(P(0,218,-37),P(0,218,-51),12,Brass);
  }
  void Hanger(string id){
   Box(0,308,-17,764,69,18,Wood);
   for(int i=-1;i<=1;i++){
    float x=i*244;
    Rod(P(x,339,-24),P(x,339,-69),9,Cast);
    Rod(P(x,339,-68),P(x,354,-68),9,Steel);
    if(id=="a:09-05"){
     var c=i==0?Blue:Paper;
     Soft(x,50,-51,170,286,48,c,3*i);
     foreach(int s in new[]{-1,1}){
      Rod(P(x,342,-44),P(x+s*89,297,-44),8,Wood);
      Rod(P(x+s*79,294,-45),P(x+s*94,90,-55),20,c);
      Rod(P(x+s*35,319,-65),P(x,244,-75),11,Enamel);
     }
     Box(x,66,-75,6,186,5,Steel);
     for(int j=0;j<4;j++)Rod(P(x,88+39*j,-75),P(x,88+39*j,-80),4,Ink,6);
    }else if(id=="b:17-09"){
     var c=i==0?Rust:Cast;
     foreach(int s in new[]{-1,1}){
      Box(x+s*17,55,-48,23,287,8,c);
      for(int j=0;j<6;j++)Rod(P(x+s*17,81+22*j,-51),P(x+s*17,81+22*j,-54),4,Ink,6);
     }
     Box(x,330,-48,46,16,8,c);
     Box(x,125,-56,65,56,11,Zinc);
     Box(x,135,-61,47,37,8,Ink);
     Box(x,158,-65,7,23,7,Steel);
    }else{
     var wheel=id=="b:18-04";
     Rod(P(x,222,-30),P(x,222,-73),111,wheel?Ink:Zinc,28);
     Rod(P(x,222,-70),P(x,222,-77),wheel?69:94,Steel,24);
     Rod(P(x,222,-76),P(x,222,-83),41,Zinc,20);
     Rod(P(x,222,-81),P(x,222,-87),21,Cast,8);
     for(int j=0;j<8;j++){
      float a=Mathf.PI*j/4;
      V p=P(x+Mathf.Sin(a)*55,222+Mathf.Cos(a)*55,-76);
      Rod(p,p-V.forward*4,11,Ink,8);
      if(wheel){
       V n=P(Mathf.Sin(a),Mathf.Cos(a),0);
       Rod(P(x,222,-55)+n*106-V.forward*14,P(x,222,-55)+n*106+V.forward*14,7,Cast,6);
      }
     }
    }
   }
  }
  void Wall(string id){
   switch(id){
    case "2:02-02":case "2:20-07":Clock(id=="2:02-02");return;
    case "b:09-04":
     Board(409,430,Paper);
     for(int i=-1;i<=1;i++){
      float x=i*114;
      Box(x,49,-29,70,335,8,Enamel);
      Rod(P(x,80,-36),P(x,361,-36),6,Zinc);
      Rod(P(x,71,-40),P(x,251+38*i,-40),4,i==0?Blue:Red);
      Rod(P(x,62,-36),P(x,88,-36),13,Red);
      for(int j=0;j<23;j++)Box(x+19,99+11*j,-34,j%5==0?18:9,3,4,Cast);
     }
     return;
    case "a:02-05":
     Board(543,408,Enamel);
     Box(0,41,-32,492,354,16,Paper);
     Box(0,184,-41,190,68,6,Teal);Box(0,123,-42,68,190,6,Teal);
     foreach(int s in new[]{-1,1})Box(-244,186+s*110,-39,25,61,23,Zinc);
     Rod(P(203,218,-39),P(203,218,-64),21,Cast);
     Box(203,206,-65,4,19,4,Ink);
     return;
    case "b:36-06":
     Board(222,426,Wood);
     foreach(int s in new[]{-1,1}){
      Box(0,207+s*148,-48,157,24,71,Wood);
      Rod(P(66*s,76,-65),P(66*s,362,-65),6,Brass);
      Tube(P(0,218,-64),P(0,218+132*s,-64),10,39,Zinc,16);
      Rod(P(0,218+124*s,-64),P(0,218+138*s,-64),42,Brass,16);
     }
     Tube(P(0,88,-64),P(0,175,-64),40,23,Paper);
     Tube(P(0,228,-64),P(0,268,-64),13,23,Brass);
     return;
    case "b:35-05":
     Board(301,107,Enamel);
     Box(0,177,-70,239,10,103,Zinc);
     Box(0,185,-119,237,19,8,Enamel);
     foreach(int s in new[]{-1,1})Box(s*116,185,-70,9,19,95,Enamel);
     Soft(-24,187,-73,142,38,69,Paper);
     return;
    case "b:11-04":
     Board(371,407,Wood);
     Rod(P(0,329,-24),P(0,329,-106),14,Ink);
     for(int j=0;j<5;j++){
      float z=-35-j*14;
      for(int i=0;i<28;i++){
       V Coil(int k){
        float a=k*Mathf.PI/14;
        return P(Mathf.Sin(a)*(107+j*3),202+Mathf.Cos(a)*(134+j*3),z);
       }
       Rod(Coil(i),Coil(i+1),9,j%2==0?Brass:Paper,6);
      }
     }
     Rod(P(110,206,-94),P(122,40,-92),6,Paper);return;
    default:Hanger(id);return;
   }
  }
  void CreateBundle(){
   Rod(P(-726,206,0),P(721,206,0),204,Blue,28);
   for(int i=0;i<8;i++){
    float x=-709+183*i;
    Rod(P(x,206,0),P(x+45,206,0),207,Blue*.86f,28);
   }
   foreach(int s in new[]{-1,1}){
    Rod(P(424*s,206,0),P(481*s,206,0),211,Cast,28);
    Box(453*s,179,-209,69,57,17,Zinc);
    Box(453*s,187,-218,48,38,7,Cast);
    Rod(P(715*s,206,0),P(733*s,206,0),181,Steel,28);
    for(int j=0;j<4;j++){
     Rod(P((732+j*2)*s,206,0),P((735+j*2)*s,206,0),158-32*j,j%2==0?Blue:Cast,26);
    }
   }
  }
  internal void Create(string id){
   switch(id){
    case "a:01-02":case "a:01-04":case "a:01-06":case "a:01-08":case "a:01-12":Hatch125();break;
    case "r:11-02":case "r:08-03":case "r:09-03":case "r:13-03":Roof125(id);break;
    case "s:05-01":Louver125();break;
    case "b:33-01":Trolley125();break;
    case "1:26-12":Fallen();break;
    case "b:21-03":Glassware();break;
    case "b:17-07":Curtain();break;
    case "1:31-05":case "2:37-03":Keys(id=="2:37-03");break;
    case "1:35-07":case "2:29-01":case "1:20-06":Samples(id);break;
    case "1:09-05":Calendar();break;
    case "a:15-05":
     Board(177,181,Wood);
     Rod(P(0,218,-23),P(0,171,-79),11,Brass);
     Rod(P(0,170,-78),P(0,196,-108),11,Brass);
     Rod(P(0,218,-26),P(0,218,-37),32,Cast,16);
     Rod(P(0,188,-100),P(0,205,-113),16,Brass);
     break;
    case "1:33-02":Soft(0,0,0,578,150,509,Brass);break;
    case "1:33-03":Soft(0,0,0,506,158,436,Wood,3);break;
    case "1:33-04":Bag(616,476,Teal);break;
    case "s:29-13":Bag(775,534,Steel);break;
    case "b:23-03":
     for(int i=-1;i<=1;i++){
      float x=251*i;
      Soft(x,0,0,243,539-12*i,525,i==0?Steel:Cast,i);
      for(int s=-1;s<=1;s+=2)Box(x,124+s*19,-248,171,31,8,Ink);
      Box(x,245,-253,103,64,5,Paper);
      Rod(P(x,425,-215),P(x,528,5),11,Ink);
     }
     break;
    case "r:07-27":CreateBundle();break;
    case "b:23-01":Case();break;
    case "b:17-06":Can();break;
    case "b:27-04":case "b:27-08":Tray(id=="b:27-08");break;
    case "b:27-05":case "b:27-06":case "b:27-07":Collar(id=="b:27-07");break;
    case "a:16-03":case "a:16-04":Bale(id=="a:16-03");break;
    case "a:16-06":Spool();break;
    case "1:29-06":
     Rod(P(-180,11,0),P(122,11,0),11,Steel,12);
     Rod(P(-174,11,0),P(-82,11,0),12,Cast);
     Rod(P(117,11,0),P(156,21,24),11,Steel);
     Rod(P(149,20,20),P(178,26,34),18,Zinc,6);
     Rod(P(173,25,31),P(179,27,35),12,Ink,6);break;
    case "a:01-17":
     Soft(-64,0,0,238,53,274,Paper);Soft(-89,42,18,145,43,196,Cast,2);
     for(int i=0;i<5;i++){
      float x=82+22*(i%3),z=-121+i*55;
      Rod(P(x,11,z),P(x+47,11,z+25),7,Steel);
      Rod(P(x-12,11,z-6),P(x+6,11,z+3),13,Zinc,6);
     }
     break;
    case "s:18-08":
     Jacket125();break;
    case "2:33-20":
     Wool125();break;
    default:Wall(id);break;
   }
  }
 }
}
