using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Static cargo on the unloading apron, s:11. Reuse the four original
// cargo renderers. No changes to the ten Pallet load colliders or the truck.
internal sealed class YardCargo123 : MonoBehaviour {
 const string Old="84|Тара • повреждения|";
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);}
 Mesh New(string name){
  var m=new Mesh{name=name,hideFlags=HideFlags.DontSave};
  owned.Add(m);return m;
 }
 static bool Visible(MeshFilter f,int vertices){
  return f&&f.sharedMesh&&f.sharedMesh.vertexCount==vertices&&f.sharedMesh.subMeshCount==1&&
   f.TryGetComponent<MeshRenderer>(out var r)&&r.enabled&&!r.forceRenderingOff&&!r.isPartOfStaticBatch&&r.sharedMaterial;
 }
 // Only ten cartons and their thirty separate tape and label pieces.
 // All other original fragments in these shared district meshes survive.
 Mesh Trim(MeshFilter f,int expected){
  var src=f.sharedMesh;
  if(!src.isReadable)return null;
  var p=src.vertices;var t=src.triangles;
  var keep=new List<int>(t.Length);
  var mat=f.transform.localToWorldMatrix;
  for(int j=0;j<t.Length;j+=3){
   V c=mat.MultiplyPoint3x4((p[t[j]]+p[t[j+1]]+p[t[j+2]])/3f);
   if(c.x>9.30f&&c.x<13.65f&&c.z>26.21f&&c.z<27.31f&&c.y<.64f)continue;
   keep.Add(t[j]);keep.Add(t[j+1]);keep.Add(t[j+2]);
  }
  if(t.Length-keep.Count!=expected)return null;
  var result=Instantiate(src);owned.Add(result);result.name=src.name;
  result.hideFlags=HideFlags.DontSave;
  result.SetTriangles(keep,0);
  return result;
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<YardCargo123>(out var active))return "YardCargo123 present="+active.owned.Count;
  MeshFilter ply=null,paper=null,board=null,cast=null,label=null,zinc=null,wood=null;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   if(!f.sharedMesh)continue;
   switch(f.sharedMesh.name){
    case "s:11|s:11|ply":ply=f;break;
    case "s:11|s:11|paper08":paper=f;break;
    case Old+"board":board=f;break;
    case Old+"cast":cast=f;break;
    case Old+"paper":label=f;break;
    case Old+"zinc":zinc=f;break;
    case "14_wood_0_1_0":wood=f;break;
   }
  }
  if(!Visible(ply,828)||!Visible(paper,8100))return "YardCargo123 left source changed";
  if(!Visible(board,264)||!Visible(cast,960)||!Visible(label,480)||!Visible(zinc,480)||!Visible(wood,288))
   return "YardCargo123 pallet source changed";
  var owner=root.AddComponent<YardCargo123>();
  var trimmed=owner.Trim(ply,360);
  var clean=owner.Trim(paper,1080);
  if(!trimmed||!clean)return "YardCargo123 unexpected left geometry";
  var yard=new Yard();yard.Build();
  var left=yard.loose.Finish(owner.New("123|s:11|road cargo"),cast);
  var right=yard.loaded.Finish(owner.New("123|s:11|pallet cargo"),board);
  var print=yard.print.Finish(owner.New("123|s:11|shipping print"),label);
  var deck=yard.deck.Finish(owner.New("123|s:11|deck boards"),zinc);
  // Commit only after all six new meshes pass the checks and are complete.
  ply.sharedMesh=trimmed;paper.sharedMesh=clean;
  cast.GetComponent<MeshRenderer>().sharedMaterial=board.GetComponent<MeshRenderer>().sharedMaterial;
  zinc.GetComponent<MeshRenderer>().sharedMaterial=wood.GetComponent<MeshRenderer>().sharedMaterial;
  cast.sharedMesh=left;board.sharedMesh=right;label.sharedMesh=print;zinc.sharedMesh=deck;
  int tris=yard.loose.Count+yard.loaded.Count+yard.print.Count+yard.deck.Count;
  return $"YardCargo123 loose={yard.nLeft} pallet={yard.nRight} decks={yard.planks} open={yard.open} grips={yard.holes} slips={yard.labels} triangles={tris}";
 }

 sealed class Surface {
  readonly List<V> points=new List<V>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<int> idx=new List<int>();
  readonly List<Color32> colors=new List<Color32>();
  public Matrix4x4 frame;
  public int Count=>idx.Count/3;
  void Emit(V p,V n,Color c){
   var t=Mathf.Abs(n.y)>.65f?new Vector2(p.x,p.z):
    Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);
   points.Add(frame.MultiplyPoint3x4(p));uv.Add(t*.0016f);colors.Add(c);
  }
  public void Face(V a,V b,V c,V d,Color tint,bool tri=false){
   int i=points.Count;V normal=V.Cross(b-a,c-a);
   if(normal.sqrMagnitude<.00001f)return;
   normal.Normalize();
   Emit(a,normal,tint);Emit(b,normal,tint);Emit(c,normal,tint);
   idx.Add(i);idx.Add(i+1);idx.Add(i+2);
   if(tri)return;
   Emit(d,normal,tint);idx.Add(i);idx.Add(i+2);idx.Add(i+3);
  }
  public Mesh Finish(Mesh m,MeshFilter target){
   var mat=target.transform.worldToLocalMatrix;
   for(int i=0;i<points.Count;i++)points[i]=mat.MultiplyPoint3x4(points[i]);
   if(points.Count>65534)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   m.SetVertices(points);m.SetUVs(0,uv);m.SetColors(colors);m.SetTriangles(idx,0);
   m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
   return m;
  }
 }

 sealed class Yard {
  public readonly Surface loose=new Surface(),loaded=new Surface(),print=new Surface(),deck=new Surface();
  public int nLeft,nRight,holes,labels,open,planks;
  const int Label=1,Handle=2,Tape=4,Straps=8,Open=16,Support=32,Lid=64;
  static V P(float x,float y,float z)=>new V(x,y,z);
  static Color C(int r,int g,int b)=>new Color32((byte)r,(byte)g,(byte)b,255);
  static readonly Color Ink=C(48,43,35),Rust=C(138,53,34),Blue=C(32,81,92),Cream=C(238,222,184),
   Kraft=C(174,132,80),Cut=C(212,171,109);
  static readonly Color[] tones={C(195,153,95),C(144,105,66),C(211,185,134),
   C(178,132,77),C(140,113,80),C(200,165,108)};
  Surface body;
  float w,h,d;
  Color stock,stamp,seal;
  int seed,flags;
  bool Has(int k)=>(flags&k)!=0;
  static Matrix4x4 Pose(float x,float y,float z,float yaw)=>Matrix4x4.TRS(P(x,y,z),Quaternion.Euler(0,yaw,0),V.one*.001f);

  public void Build(){
   // Stage84 removed the top boards with the old loads. The twelve skids
   // of 14_wood_0_1_0 remain at 2..92 mm. Match their original yaw and span.
   Deck(7.5712f,28.1824f);Deck(7.0413f,29.0305f);
   Deck(6.4054f,30.0482f);Deck(5.8754f,30.8962f);
   // X, Z, bottom, yaw, outer width/height/depth (mm), finish, flags.
// Recessed lids and flush seams on supports. Upper cartons fit the footprint below.
   Pack(9.700f,26.842f,0,-12,501,305,375,0,Support|Straps);
   Pack(9.714f,26.842f,305,-15,417,261,301,4,Handle|Label);
   Pack(10.290f,26.902f,0,18,441,342,350,2,Label|Tape);
   Pack(10.880f,26.631f,0,33,421,232,330,1,Lid|Straps);
   Pack(11.470f,26.664f,0,7,511,319,382,3,Support|Handle|Label);
   Pack(11.458f,26.677f,319,2,372,206,270,0,Tape|Label);
   Pack(12.060f,26.734f,0,9,465,337,358,5,Handle|Tape);
   Pack(12.650f,26.734f,0,35,428,261,332,4,Lid|Label);
   Pack(13.240f,26.685f,0,13,510,329,386,0,Support|Label|Straps);
   Pack(13.225f,26.680f,329,7,389,216,276,2,Open|Handle);

   Pack(7.573f,28.157f,136,59,565,271,463,5,Open|Label);
   Pack(7.075f,29.047f,136,60,650,351,593,1,Support|Straps|Label);
   Pack(7.093f,29.054f,487,63,562,289,503,0,Support|Tape);
   Pack(7.115f,29.051f,776,57,457,247,391,4,Open|Handle|Label);
   Pack(6.418f,30.062f,136,61,622,264,545,3,Support|Label);
   Pack(6.432f,30.075f,400,58,545,221,454,5,Support|Handle|Label);
   Pack(6.442f,30.086f,621,64,454,238,356,0,Tape|Label);
   Pack(5.868f,30.863f,136,58,622,141,527,2,Support|Lid|Label);
   Pack(5.861f,30.851f,277,61,543,124,449,3,Support|Lid);
   Pack(5.852f,30.853f,401,54,471,144,332,4,Straps|Label);

  }
  void Deck(float x,float z){
   deck.frame=Pose(x,.092f,z,238);
   for(int i=-2;i<=2;i++){
    float a=183*i-84,b=a+168;
    Color c=C(137+7*i,105+5*i,73+4*i);
    var up=V.up*44;
    V p=P(a,0,-580),q=P(b,0,-580),s=P(b,0,580),r=P(a,0,580);
    deck.Face(p,q,s,r,c*.72f);deck.Face(p+up,r+up,s+up,q+up,c);
    deck.Face(p,p+up,q+up,q,c);deck.Face(q,q+up,s+up,s,c);
    deck.Face(s,s+up,r+up,r,c*.83f);deck.Face(r,r+up,p+up,p,c*.85f);
    planks++;
   }
  }
  void Pack(float x,float z,float bottom,float yaw,float width,float height,float depth,int tone,int options){
   body=x>9?loose:loaded;
   if(body==loose)nLeft++;else nRight++;
   print.frame=body.frame=Pose(x,bottom*.001f,z,yaw);
   w=width*.5f;h=height;d=depth*.5f;
   stock=tones[tone];flags=options;
   stamp=seed%3==0?Rust:seed%3==1?Blue:Ink;
   seal=seed%4==0?C(195,147,73):seed%4==1?C(171,116,54):seed%4==2?C(206,179,128):C(141,105,64);
   for(int side=0;side<4;side++)Panel(side);
   Base();
   if(Has(Open)){open++;Flaps();}else Closure();
   if(Has(Label))Slip(0);
   if(seed%4==1||seed%5==2)Slip(1);
   Mark();
   seed++;
  }
  float Half(int side)=>(side&1)==0?w:d;
  V Side(int side,float x,float y,float off=0){
   switch(side&3){
    case 0:return P(x,y,d+off);
    case 1:return P(w+off,y,-x);
    case 2:return P(-x,y,-d-off);
    default:return P(-w-off,y,x);
   }
  }
  void Patch(int side,float left,float right,float lo,float hi,float depth,Color c){
   print.Face(Side(side,left,lo,depth),Side(side,right,lo,depth),
    Side(side,right,hi,depth),Side(side,left,hi,depth),c);
  }
  void Sheet(int side,float left,float right,float lo,float hi,Color c){
   body.Face(Side(side,left,lo),Side(side,right,lo),Side(side,right,hi),Side(side,left,hi),c);
  }
  // The straight middle of each panel carries flat printing. Crumple the
  // two margins and bend the bevel near one corner without moving the base.
  void Panel(int side){
   float a=Half(side),flat=a-38;
   float belt=h*(.26f+.08f*((side+seed)%3));
   bool crushed=(side+seed)%4==0;
   float dent=crushed?13:4;
   float middle=h*(.47f+.06f*((seed+side)%5));
   if(Has(Handle)&&((side&1)!=0||side==0&&!Has(Label))){
    Grip(side,flat,h*.69f);
   }else{
    Sheet(side,-flat,flat,0,belt,stock*.94f);
    Sheet(side,-flat,flat,belt,h,stock);
   }
   for(int sign=-1;sign<=1;sign+=2){
    V low=Side(side,flat*sign,0),high=Side(side,flat*sign,h);
    V a0=Side(side,(a-8)*sign,0);
    V a1=Side(side,(a-8)*sign,h);
    V kink=Side(side,(a-12)*sign,middle,-dent);
    V crest=Side(side,flat*sign,middle+sign*17);
    // Each crimp and its matching corner share the same longitudinal edge.
    void Triangle(V p,V q,V r,Color color){
     if(sign>0)body.Face(p,q,r,p,color,true);
     else body.Face(p,r,q,p,color,true);
    }
    Triangle(low,a0,kink,stock*.82f);
    Triangle(low,kink,crest,stock*.95f);
    Triangle(crest,kink,a1,stock*.90f);
    Triangle(crest,a1,high,stock*1.04f);
    if(sign<0)continue;
    int next=(side+1)%4;
    float b=Half(next);
    V b0=Side(next,8-b,0),b1=Side(next,8-b,h);
    float ym=h*(.47f+.06f*((seed+next)%5));
    float nd=(seed+next)%4==0?13:4;
    V bent=Side(next,12-b,ym,-nd);
    body.Face(a0,b0,bent,kink,stock*.76f);
    body.Face(kink,bent,b1,a1,stock*.87f);
   }
   if(Has(Lid)){
    float lip=Mathf.Min(43,h*.23f);
    Patch(side,8-a,a-8,h-lip-5,h-lip,1,Ink*.82f);
    Patch(side,8-a,a-8,h-lip,h,2,stock*1.08f);
   }
   if(Has(Straps)&&(side&1)==0){
    Color polypropylene=seed%2==0?Blue:Ink;
    for(int t=-1;t<=1;t+=2){
     float x=t*w*.62f;
     Patch(side,x-7,x+7,0,h,4,polypropylene);
     Patch(side,x-2,x+1,0,h,5,polypropylene*1.65f);
     if(side==0)Patch(side,x-10,x+10,h*.26f,h*.26f+13,6,C(126,120,99));
    }
   }
   if(Has(Tape)&&(side&1)==1){
    Patch(side,-23,23,h*.67f,h,2,seal);
    Patch(side,-4,3,h*.75f,h,3,seal*1.12f);
   }
  }
  void Grip(int side,float span,float y){
   // Cut through the face, reveal the thickness of the corrugated wall
   // and the folded tab within the cavity. No black decal over a solid side.
   float a=Mathf.Min(57,span*.54f),b=16;
   Sheet(side,-span,span,0,y-b,stock);
   Sheet(side,-span,span,y+b,h,stock);
   Sheet(side,-span,-a,y-b,y+b,stock);
   Sheet(side,a,span,y-b,y+b,stock);
   // Two semicircles joined by horizontal edges.
   V Point(int i,float off){
    int k=i%10;
    float angle=(k%5-2)*Mathf.PI*.25f;
    float dir=k<5?1:-1;
    return Side(side,dir*(a-b+b*Mathf.Cos(angle)),y+dir*b*Mathf.Sin(angle),off);
   }
   for(int i=0;i<10;i++){
    V p=Point(i,0),q=Point(i+1,0),u=Point(i,-5),v=Point(i+1,-5);
    body.Face(p,q,v,u,i%2==0?Cut:Kraft);
    body.Face(u,v,Point(i+1,-16),Point(i,-16),Ink*.80f);
    body.Face(Side(side,0,y,-16),Point(i,-16),Point(i+1,-16),u,Ink*.43f,true);
    if(i==4||i==9)continue;
    float dir=i<5?1:-1;
    V corner=Side(side,dir*a,y+dir*(i%5<2?-b:b));
    body.Face(corner,q,p,corner,stock,true);
   }
   holes++;
  }
  void Cap(float y,Color color,bool top){
   for(int i=0;i<4;i++){
    float a=Half(i),b=Half(i+1);
    V centre=P(0,y,0),left=Side(i,8-a,y),right=Side(i,a-8,y),next=Side(i+1,8-b,y);
    body.Face(centre,top?left:right,top?right:left,centre,color,true);
    body.Face(centre,top?right:next,top?next:right,centre,color,true);
   }
  }
  void Base(){
   Cap(0,stock*.71f,false);
   if(!Has(Open))return;
   Cap(5,stock*.56f,true);
   for(int side=0;side<4;side++){
    float a=Half(side)-8;
    var c=stock*(side%2==0?.66f:.59f);
    if(Has(Handle)&&((side&1)!=0||side==0&&!Has(Label))){
     float y=h*.69f;
     body.Face(Side(side,a,5,-4),Side(side,-a,5,-4),Side(side,-a,y-16,-4),Side(side,a,y-16,-4),c);
     body.Face(Side(side,a,y+16,-4),Side(side,-a,y+16,-4),Side(side,-a,h,-4),Side(side,a,h,-4),c);
    }else body.Face(Side(side,a,5,-4),Side(side,-a,5,-4),Side(side,-a,h,-4),Side(side,a,h,-4),c);
    body.Face(Side(side,-a,h),Side(side,a,h),Side(side,a,h,-4),Side(side,-a,h,-4),Cut);
   }
  }
  void Closure(){
   // Top panels meet on a folded seam. The upper faces of load-bearing
   // cartons are flat, and the banding stops at their top plane.
   Cap(h,stock,true);
   if(Has(Support))return;
   void Band(float left,float right,float near,float far,float lift,Color c){
    print.Face(P(left,h+lift,near),P(left,h+lift,far),P(right,h+lift,far),P(right,h+lift,near),c);
   }
   Band(8-w,w-8,-2,2,1.3f,Ink);
   if(Has(Tape)){
    Band(8-w,w-8,-23,23,1.7f,seal);
    Band(8-w,w-8,-1.4f,1.4f,2.4f,seal*.79f);
    Band(w*.27f,w*.27f+28,-46,47,2.9f,seal*1.09f);
   }
   if(Has(Straps)){
    for(int i=-1;i<=1;i+=2){
     float x=i*w*.62f;
     Band(x-7,x+7,-d,d,2,seed%2==0?Blue:Ink);
    }
   }
  }
  void Flaps(){
   // Partial front and back folds let the two short side flaps show.
   // Split each fold into panels to put a crease in the torn corner.
   for(int side=0;side<4;side++){
    bool longEdge=side%2==0;
    float a=Half(side)-10;
    float reach=longEdge?d*(side==0?.79f:.62f):w*.54f;
    float lift=longEdge?(side==0?32+seed%5*10:91+seed%3*13):-35;
    float edge=longEdge?0:-6;
    V Point(int i,int k,float down){
     float t=i/6f;
     float shift=k==0?0:(i==0||i==6?7:i==2?-3:0);
     return Side(side,(t*2-1)*a,h+edge+k*lift+shift-down,-k*reach+(i==2&&k==1?9:0));
    }
    for(int i=0;i<6;i++){
     V a0=Point(i,0,0),a1=Point(i,1,0),b0=Point(i+1,0,0),b1=Point(i+1,1,0);
     V u=Point(i,1,4),v=Point(i+1,1,4);
     body.Face(a0,b0,b1,a1,stock*(i==2?1.06f:1f));
     body.Face(Point(i,0,4),u,v,Point(i+1,0,4),stock*.70f);
     body.Face(a1,b1,v,u,i%2==0?Cut:Kraft);
     if(i==0)body.Face(a0,a1,u,Point(i,0,4),Cut);
     if(i==5)body.Face(b1,b0,Point(i+1,0,4),v,Cut);
    }
   }
  }
  void Slip(int side){
   float width=Has(Straps)?99:Has(Handle)?89:112+seed%4*10;
   float height=Mathf.Min(83,h*.47f);
   float centre=Has(Straps)||side==1?0:(seed%2==0?.25f:-.22f)*Half(side);
   float y=Has(Handle)?h*.30f:Has(Lid)?h*.39f:h*(.38f+.047f*(seed%4));
   float slant=((seed*7+side*11)%15-7)*Mathf.Deg2Rad;
   float co=Mathf.Cos(slant),si=Mathf.Sin(slant);
   V At(float x,float v,float off)=>Side(side,centre+co*x-si*v,y+si*x+co*v,off);
   void Rect(float x,float v,float a,float b,float off,Color c){
    print.Face(At(x,v,off),At(x+a,v,off),At(x+a,v+b,off),At(x,v+b,off),c);
   }
   float x0=width*-.5f,y0=height*-.5f;
   Color paper=seed%3==0?Cream:C(207,200,177);
   // Nicked corner, colour-coded inventory band, unequal barcode bars and
   // short rows of form lines. All print sits on the same flat face.
   Rect(x0,y0,width-8,height,2.1f,paper);
   Rect(-x0-8,y0,8,height-9,2.1f,paper);
   print.Face(At(-x0-8,-y0-9,2.1f),At(-x0,-y0-9,2.1f),At(-x0-8,-y0,2.1f),V.zero,paper,true);
   Rect(x0+5,-y0-15,width-18,9,3.6f,stamp);
   float scan=x0+6;
   for(int i=0;i<13;i++){
    float bar=1+(i*7+seed*3+i*i)%4;
    Rect(scan,y0+6,bar,height*.27f,3.8f,Ink);
    scan+=bar+1.6f+(i%3);
   }
   for(int i=0;i<3;i++)Rect(x0+6,-y0-23-i*5,width*(.31f+.03f*((i+seed)%5)),2,3.6f,Ink);
   Rect(-x0-22,y0+7,15,12,3.7f,stamp);
   labels++;
  }
  void Mark(){
   if(Has(Straps)||h<170)return;
   // Stencilled shipping marks are printed directly onto exposed board.
   float x=Has(Label)?(seed%2==0?-1:1)*w*.54f:-w*.56f;
   float y=h*.18f;
   if(seed%3!=1){
    Patch(0,x-26,x+26,y,y+4,2,stamp);
    for(int i=-1;i<=1;i+=2){
     float centre=x+13*i;
     Patch(0,centre-3,centre+3,y+8,y+40,2,stamp);
     print.Face(Side(0,centre-11,y+40,2),Side(0,centre+11,y+40,2),
      Side(0,centre,y+57,2),V.zero,stamp,true);
    }
   }else{
    Patch(0,x-18,x+18,y,y+4,2,stamp);
    Patch(0,x-2,x+2,y+4,y+25,2,stamp);
    print.Face(Side(0,x-9,y+22,2),Side(0,x+9,y+22,2),Side(0,x+19,y+54,2),Side(0,x-19,y+54,2),stamp);
   }
  }
 }
}
