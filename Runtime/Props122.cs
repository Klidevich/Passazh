using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Install before Returns105 so each small prop inherits the audited support
// shift once. Keep the original part name, renderer, material and collision.
internal sealed class Props122 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 readonly List<MeshRenderer> details=new List<MeshRenderer>();
 internal static void Track(MeshRenderer r){
  var owner=r.GetComponentInParent<Props122>();
  if(owner)owner.details.Add(r);
 }
 internal HashSet<MeshRenderer> Details(){
  var all=new HashSet<MeshRenderer>(details);
  if(TryGetComponent<Props124>(out var more))all.UnionWith(more.details);
  return all;
 }
 internal Action<string> Report;
 internal void Check(string phase,bool restore=false){
  int lost=0;
  foreach(var r in details){
   if(!r||r.enabled)continue;
   lost++;
   if(restore)r.enabled=true;
  }
  Report?.Invoke($"P122 detail state {phase} lost={lost}/{details.Count} restore={restore}");
  if(TryGetComponent<Props124>(out var more)){
   int missing=0;
   foreach(var r in more.details){
    if(!r||r.enabled)continue;
    missing++;
    if(restore)r.enabled=true;
   }
   Report?.Invoke($"P124 detail state {phase} lost={missing}/{more.details.Count} restore={restore}");
  }
 }
 void OnDestroy(){
  foreach(var mesh in owned)if(mesh)Destroy(mesh);
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Props122>(out var previous))return $"Props122 already installed meshes={previous.owned.Count}";
  var owner=root.AddComponent<Props122>();
  var draw=new Builder();
  int appliances=0,desk=0,bowls=0,radiators=0,triangles=0,errors=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=f.sharedMesh;
   if(!src||src.subMeshCount!=1)continue;
   int count=src.vertexCount;
   if(count!=720&&count!=300&&count!=708&&count!=756)continue;
   string key=src.name;
   if(!key.EndsWith("|part",StringComparison.Ordinal)||
      !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   try{
    string id=key.Substring(0,key.IndexOf('|'));
    var b=r.bounds;
    draw.Clear();
    float yaw;
    if(count==720){
     if(!draw.Appliance(id,out yaw))continue;
    }else if(count==300){
     if(!draw.Desk(id,out yaw))continue;
    }else if(count==708){
     if(!draw.Vessel(id,out yaw))continue;
    }else{
     if(!draw.Heater(id,b,out yaw))continue;
    }
    var centre=b.center;
    centre.y=b.min.y;
    var matrix=f.transform.worldToLocalMatrix*Matrix4x4.TRS(centre,Quaternion.Euler(0,yaw,0),V.one*.001f);
    var mesh=new Mesh{name=key,hideFlags=HideFlags.DontSave};
    owner.owned.Add(mesh);
    triangles+=draw.Fill(mesh,matrix);
    f.sharedMesh=mesh;
    owner.details.Add(r);
    if(count==720)appliances++;
    else if(count==300)desk++;
    else if(count==708)bowls++;
    else radiators++;
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Props122 "+key+" "+e);}
  }
  return $"Props122 appliances={appliances} desk={desk} bowls={bowls} radiators={radiators} triangles={triangles} errors={errors}";
 }

 // Millimetres in the item's local frame. Colour multiplies the original
 // aged paint/iron textures, including their roughness and normal detail.
 sealed class Builder {
  readonly List<V> vertices=new List<V>();
  readonly List<int> indices=new List<int>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<Color32> colors=new List<Color32>();
  static readonly Color Ink=new Color(.13f,.14f,.145f), Rubber=new Color(.24f,.235f,.225f),
   Zinc=new Color(.69f,.70f,.68f), Alloy=new Color(.48f,.50f,.47f), Ivory=new Color(.98f,.91f,.74f),
   Enamel=new Color(.91f,.94f,.87f), Green=new Color(.22f,.44f,.38f), Blue=new Color(.22f,.42f,.57f),
   Rust=new Color(.51f,.28f,.18f), Red=new Color(.73f,.22f,.12f), Brass=new Color(.78f,.59f,.32f);
  static V P(float x,float y,float z)=>new V(x,y,z);
  internal void Clear(){vertices.Clear();indices.Clear();uv.Clear();colors.Clear();}
  internal int Fill(Mesh m,Matrix4x4 mat){
   for(int i=0;i<vertices.Count;i++)vertices[i]=mat.MultiplyPoint3x4(vertices[i]);
   m.SetVertices(vertices);m.SetUVs(0,uv);m.SetColors(colors);m.SetTriangles(indices,0);
   m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
   return indices.Count/3;
  }
  void Put(V p,Color c,V n){
   var t=Mathf.Abs(n.y)>.65f?new Vector2(p.x,p.z):
         Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);
   uv.Add(t*.0017f+new Vector2(.31f,.54f));vertices.Add(p);colors.Add(c);
  }
  void Face(V a,V b,V c,V d,Color tint,bool tri=false){
   int i=vertices.Count;
   V n=V.Cross(b-a,c-a);
   if(n.sqrMagnitude<.00001f)return;
   n.Normalize();
   Put(a,tint,n);Put(b,tint,n);Put(c,tint,n);
   indices.Add(i);indices.Add(i+1);indices.Add(i+2);
   if(tri)return;
   Put(d,tint,n);indices.Add(i);indices.Add(i+2);indices.Add(i+3);
  }
  // Mitred corners and a narrow rolled edge on large housings. Y is the base.
  void Case(float x,float y,float z,float w,float h,float d,Color tint,float bevel=0){
   float a=w*.5f,b=d*.5f;
   float t=Mathf.Min(bevel,Mathf.Min(a,b)*.65f);
   float lift=Mathf.Min(h*.25f,t*.45f);
   int n=t>0?8:4;
   V Corner(int i,float v,float inset){
    i%=n;
    if(t==0)return P(x+(i==0||i==3?a:-a),v,z+(i<2?b:-b));
    float dx=(i&3)==0||(i&3)==3?a-inset:a-t;
    float dz=(i&3)==1||(i&3)==2?b-inset:b-t;
    return P(x+(i<2||i>=6?dx:-dx),v,z+(i<4?dz:-dz));
   }
   V low=P(x,y,z),high=P(x,y+h,z);
   for(int i=0;i<n;i++){
    V p=Corner(i,y,0),q=Corner(i+1,y,0);
    V u=Corner(i,y+h-lift,0),v=Corner(i+1,y+h-lift,0);
    V s=Corner(i,y+h,lift),r=Corner(i+1,y+h,lift);
    Face(p,u,v,q,tint);
    if(lift>0)Face(u,s,r,v,tint*1.07f);
    Face(low,p,q,low,tint,true);Face(high,r,s,high,tint,true);
   }
  }
  // Sweep a conical or cylindrical section along an arbitrary segment.
  void Tube(V a,V b,float r,float end,Color c,int n=12,bool caps=true){
   V axis=(b-a).normalized;
   V x=V.Cross(axis,Mathf.Abs(axis.z)<.84f?V.forward:V.right).normalized;
   V z=V.Cross(x,axis);
   V last=x;
   for(int j=1;j<=n;j++){
    float theta=2*Mathf.PI*j/n;
    V next=j==n?x:x*Mathf.Cos(theta)+z*Mathf.Sin(theta);
    V p=a+last*r,q=a+next*r,u=b+last*end,v=b+next*end;
    Face(p,u,v,q,c);
    if(caps){Face(a,p,q,a,c,true);Face(b,v,u,b,c,true);}
    last=next;
   }
  }
  void Rod(V a,V b,float r,Color c,int n=10)=>Tube(a,b,r,r,c,n);
  void Ring(float x,float y,float z,float r,float height,Color c,int n=20)=>
   Rod(P(x,y,z),P(x,y+height,z),r,c,n);
  void Taper(float x,float y,float z,float r,float h,float top,Color c,int n=20)=>
   Tube(P(x,y,z),P(x,y+h,z),r,top,c,n,false);
  void Lead(V a,V b,V c,V d,float r,Color tint){
   V prior=a;
   for(int j=1;j<=13;j++){
    float s=j/13f,t=1-s;
    var point=t*t*t*a+3*t*t*s*b+3*t*s*s*c+s*s*s*d;
    Tube(prior,point,r,r,tint,6,false);prior=point;
   }
  }
  void Keys(float x,float y,float z,int cols,int rows,float pitch,Color body){
   Case(x,y,z,cols*pitch+2,2,rows*pitch+2,Ink,2);
   for(int a=0;a<cols;a++)for(int b=0;b<rows;b++){
    float u=x+(a-(cols-1)*.5f)*pitch,v=z+(b-(rows-1)*.5f)*pitch;
    Color c=a==cols-1&&b==0?Red:a==cols-1&&cols>3?Alloy:body;
    Case(u,y+1,v,pitch-2,5,pitch-2,c);
   }
  }
  void Display(float x,float y,float z,float w,float d){
   Case(x,y,z,w,4,d,Rubber,4);
   Case(x,y+3,z,w-8,2,d-7,Ink,2);
   Case(x,y+5,z+2,w-17,1,d-17,Green);
  }
  void Phone(Color shell,bool compact=false){
   float width=compact?186:226;
   Case(0,0,0,width-10,9,147,Ink,7);
   Case(0,7,0,width,31,155,shell,11);
   Case(0,36,0,width-5,6,150,shell*.88f,8);
   float left=compact?-60:-73;
   float right=compact?24:29;
   Keys(right,42,-19,3,4,19,Ivory);
   Display(right,42,45,87,33);
   // Receiver resting across the cradle, flared ear and mouth pieces.
   foreach(int s in new[]{-1,1}){
    float z=57*s;
    Case(left,41,z,55,10,43,Rubber,8);
    Ring(left,50,z,27,6,Ink);
    Taper(left,56,z,27,23,20,shell);
    Ring(left,78,z,20,2,shell);
    Case(left,62,z*.71f,33,16,27,shell,6);
   }
   Case(left,66,0,32,14,92,shell,8);
   float x=-width*.5f;
   Lead(P(left,55,-76),P(left,45,-109),P(x-20,6,-107),P(x-17,4,-56),2.6f,Ink);
   Lead(P(x-17,4,-56),P(x-20,4,46),P(x-11,23,39),P(x+1,23,39),2.6f,Ink);
   for(int j=0;j<4;j++)Case(right+52,42,17-j*10,12,2,3,Ink);
  }
  void Register(){
   Case(0,0,0,364,9,314,Ink,8);
   Case(0,8,0,378,68,322,Zinc,6);
   Case(0,15,-162,356,50,5,Rubber,3);
   Case(0,18,-165,347,44,5,Enamel,4);
   Rod(P(120,39,-168),P(120,39,-172),10,Ink);
   Case(0,75,0,356,7,303,Rubber,4);
   Case(0,81,3,348,57,293,Ivory,9);
   Keys(43,138,-42,8,5,25,Zinc);
   Case(-123,138,13,79,31,216,Alloy,6);
   Case(-123,168,22,76,6,183,Ivory,6);
   Case(-123,174,13,64,2,9,Ink,2);
   // Receipt emerging from a slot with a slight forward curl.
   Face(P(-148,175,15),P(-98,175,15),P(-98,199,22),P(-148,199,22),Enamel);
   Face(P(-148,199,22),P(-98,199,22),P(-98,230,9),P(-148,230,9),Ivory);
   Case(41,137,87,218,54,78,Alloy,6);
   Case(41,146,47,197,35,5,Ink,4);
   Case(41,150,44,175,23,3,Green,2);
   for(int i=-2;i<=2;i++)Case(i*24+40,191,85,14,3,19,i==2?Red:Rubber);
   for(int i=0;i<8;i++)Case(174,100,36+i*9,2,19,3,Rubber);
  }
  void Counter(){
   Case(0,0,0,249,11,166,Ink,8);
   Case(0,9,4,254,31,169,Alloy,7);
   Case(0,38,-42,159,4,82,Ink,3);
   foreach(int i in new[]{-1,1}){
    Case(i*103,39,9,46,87,158,Ivory,8);
    Case(i*65,91,67,6,52,30,Zinc);
    Case(i*55,41,-56,6,31,26,Alloy);
   }
   Case(0,39,51,170,57,79,Ink,6);
   for(int i=0;i<3;i++)Rod(P(-80,56+i*16,6),P(80,56+i*16,6),7,Alloy);
   Case(0,88,0,171,36,41,Zinc,5);
   Display(0,124,1,100,32);
   for(int j=0;j<3;j++)Case(101,126,8-j*20,22,4,13,j==0?Green:Rubber,2);
  }
  void Mixer(bool small){
   int channels=small?5:9;
   float w=channels*33+41,depth=small?194:275;
   Case(0,0,0,w,9,depth,Ink,3);
   Case(0,8,0,w,36,depth,Alloy,4);
   Case(0,44,0,w-17,3,depth-5,Rubber);
   for(int i=0;i<channels;i++){
    float x=(i-(channels-1)*.5f)*33;
    Case(x,47,-31,5,2,72,Ink);
    Case(x,48,-53+(i*19)%45,22,10,10,i+1==channels?Red:Ivory,2);
    Case(x,47,-80,24,1,9,Zinc);
    for(int j=0;j<(small?2:4);j++){
     float z=26+j*28;
     Ring(x,47,z,9,11,j==0?Blue:j==1?Red:Ink,10);
     Case(x,58,z+3,1.8f,1,7,Ivory);
    }
    Rod(P(x,25,depth*.5f),P(x,25,depth*.5f+6),7,Zinc,8);
   }
  }
  void Instrument(bool solder){
   if(solder){
    Case(-38,0,0,132,9,148,Ink,5);
    Case(-38,9,0,141,82,150,Blue,9);
    Case(-38,20,-75,124,56,4,Rubber,3);
    Rod(P(-55,47,-76),P(-55,47,-92),19,Zinc,16);
    Case(-55,48,-93,4,15,2,Ink);
    Case(3,27,-80,17,27,9,Red,3);
    for(int i=0;i<7;i++)Case(-38,91,9*i-22,83,1,4,Ink);
    Case(87,0,0,64,12,150,Alloy,7);
    Case(87,11,28,21,30,27,Ink,3);
    Rod(P(87,23,57),P(87,58,-4),17,Zinc);
    Rod(P(87,58,-4),P(87,99,-76),12,Rubber);
    Lead(P(87,99,-76),P(79,98,-118),P(-14,4,-109),P(-15,36,-76),3,Ink);
   }else{
    Case(0,0,0,110,23,172,Red,9);
    Case(0,20,0,98,9,165,Rubber,5);
    Display(0,29,53,85,37);
    Ring(0,29,-5,31,3,Alloy);
    Ring(0,31,-5,24,12,Ink);
    Case(0,43,9,4,1,16,Ivory);
    foreach(int i in new[]{-1,1}){
     Color col=i<0?Red:Ink;
     Ring(22*i,29,-60,8,6,col);
     Lead(P(22*i,34,-60),P(22*i,81,-103),P(113*i,4,-99),P(89*i,6,-51),2,col);
     Rod(P(89*i,6,-51),P(83*i,6,46),6,col);
     Rod(P(83*i,6,46),P(81*i,6,76),2,Zinc);
    }
   }
  }
  internal bool Appliance(string id,out float yaw){
   yaw=0;
   switch(id){
    case "1:15-03":yaw=180;Instrument(true);break;
    case "1:16-06":case "1:18-04":yaw=270;Register();break;
    case "1:23-04":yaw=90;Counter();break;
    case "2:05-02":Phone(Ivory);break;
    case "2:08-03":yaw=270;Phone(Alloy);break;
    case "2:27-02":yaw=190;Phone(Ivory);break;
    case "a:15-02":Phone(Green);break;
    case "b:33-04":yaw=22;Phone(Zinc,true);break;
    case "2:09-04":yaw=270;Mixer(false);break;
    case "2:36-02":yaw=109;Mixer(true);break;
    case "b:06-03":yaw=180;Instrument(false);break;
    case "2:15-02":case "2:29-05":
     yaw=id=="2:15-02"?270:209;
     Case(0,0,0,122,17,158,Alloy,7);
     Display(0,17,53,112,39);Keys(0,17,-20,5,5,20,Ink);break;
    case "2:25-03":
     Case(0,0,0,81,25,146,Rubber,6);
     Case(0,25,14,68,4,55,Alloy,4);
     for(int i=-1;i<=1;i+=2){Ring(i*15,29,13,11,2,Ink);Ring(i*15,31,13,5,1,Zinc,10);}
     for(int i=-2;i<=2;i++){
      Case(i*13,25,-49,11,6,22,i==-2?Red:Alloy,2);
      Case(0,25,56+i*5,50,1,2,Ink);
     }
     break;
    case "2:27-03":
     yaw=190;
     Case(0,0,0,280,8,179,Ink,8);
     Case(0,8,0,289,67,185,Ivory,8);
     Case(0,75,54,278,32,68,Alloy,4);
     Case(0,107,48,212,2,10,Ink);
     Case(0,34,-94,230,9,4,Ink);
     Case(0,76,47,178,73,3,Enamel);
     Keys(86,75,-34,3,4,19,Zinc);Display(-42,75,-16,112,36);break;
    default:return false;
   }
   return true;
  }
  void Lamp(bool tall){
   float k=tall?1.55f:1;
   var colour=tall?Ivory:Green;
   Ring(0,0,0,73*k,7,Rubber);
   Taper(0,7,0,72*k,12,52*k,colour);
   Ring(0,18,0,52*k,3,colour);
   Ring(0,20,0,17,26,Brass);
   Ring(0,45,0,7,172*k,Alloy);
   float y=45+172*k;
   Ring(0,y-18,0,15,34,Brass);
   // An open shade with an inner lining and a separate bulb.
   Taper(0,y-27,0,96*k,132*k,54*k,colour,24);
   Taper(0,y-27+132*k,0,51*k,-132*k,93*k,Ivory,24);
   Taper(0,y-29,0,97*k,6,97*k,Brass,24);
   Taper(0,y-29+132*k,0,55*k,5,55*k,Brass,24);
   Ring(0,y+16,0,16,19,Ink);
   Taper(0,y+35,0,13,22,28,Enamel);
   Taper(0,y+57,0,28,15,22,Enamel);
   Taper(0,y+72,0,22,8,2,Enamel);
   for(int i=0;i<3;i++){
    float a=i*2.0943951f;
    Rod(P(0,y,0),P(92*k*Mathf.Cos(a),y-23,92*k*Mathf.Sin(a)),2,Alloy,6);
   }
   Ring(34,21,0,7,6,Ink,10);
  }
  internal bool Desk(string id,out float yaw){
   yaw=0;
   switch(id){
    case "1:33-16":Lamp(true);break;
    case "2:35-04":yaw=101;Lamp(false);break;
    case "b:16-06":yaw=180;Lamp(false);break;
    case "2:07-02":case "a:13-04":
     yaw=id=="2:07-02"?180:270;
     Ring(0,0,0,54,10,Ink);
     Ring(0,9,0,55,173,id=="2:07-02"?Green:Blue);
     Taper(0,182,0,55,21,45,Zinc);
     Ring(0,202,0,45,6,Rubber);Ring(0,207,0,48,53,Zinc);
     Ring(0,259,0,44,3,Alloy);
     Lead(P(48,154,0),P(111,157,0),P(106,25,0),P(48,34,0),8,Rubber);break;
    case "2:20-05":case "b:16-05":
     Ring(0,0,0,31,9,Ink);Ring(0,9,0,30,7,Brass);
     Taper(0,16,0,29,12,11,Alloy);
     Ring(0,28,0,10,11,Rubber);Taper(0,39,0,10,35,23,Rust);
     Taper(0,74,0,23,10,19,Rust);Ring(0,84,0,19,2,Rust);break;
    case "b:06-04":
     yaw=180;
     Ring(0,0,0,62,7,Rubber);Ring(0,7,0,52,5,Alloy);
     Ring(0,12,0,12,34,Brass,6);
     Rod(P(0,96,24),P(0,96,-24),61,Ink,24);
     Rod(P(0,96,-24),P(0,96,-28),57,Zinc,24);
     Rod(P(0,96,-28),P(0,96,-29),52,Ivory,24);
     for(int i=-7;i<=7;i++){
      float a=i*.305f;
      V v=P(Mathf.Sin(a),Mathf.Cos(a),0),c=P(0,96,-29);
      Rod(c+v*39,c+v*46,1.3f,Ink,6);
     }
     Rod(P(0,96,-30),P(27,121,-30),2,Red,6);Rod(P(0,96,-30),P(0,96,-33),6,Ink);
     break;
    default:return false;
   }
   return true;
  }
  internal bool Vessel(string id,out float yaw){
   yaw=0;
   switch(id){
    case "2:05-05":case "r:07-05":
     // Low rim, recessed centre and rests for two cigarettes.
     Ring(0,0,0,51,6,Ink,24);
     Taper(0,6,0,51,22,60,Alloy,24);
     Taper(0,28,0,60,2,54,Zinc,24);
     Taper(0,30,0,54,-22,46,Alloy,24);
     Ring(0,6,0,47,2,Rubber,24);
     foreach(int i in new[]{-1,1}){
      foreach(int j in new[]{-1,1})Case(i*56,27,j*7,10,6,5,Zinc,2);
      Rod(P(27*i,10,9*i),P(-3*i,10,3*i),3,Ivory,8);
     }
     break;
    case "2:33-15":case "2:33-21":
     float k=id=="2:33-15"?1:.465f;
     Ring(0,0,0,132*k,9*k,Blue,28);
     Ring(0,9*k,0,142*k,5*k,Enamel,28);
     Taper(0,12*k,0,142*k,23*k,168*k,Enamel,28);
     Taper(0,35*k,0,168*k,136*k,213*k,Enamel,28);
     Taper(0,171*k,0,213*k,4*k,219*k,Blue,28);
     Taper(0,175*k,0,219*k,5*k,211*k,Blue,28);
     Taper(0,180*k,0,211*k,-9*k,209*k,Blue,28);
     Taper(0,171*k,0,209*k,-136*k,164*k,Ivory,28);
     Taper(0,35*k,0,164*k,-21*k,140*k,Ivory,28);
     break;
    default:return false;
   }
   return true;
  }
  internal bool Heater(string id,Bounds b,out float yaw){
   // Two sockets have already been turned with the curved wall by WalkFix93.
   yaw=0;
   switch(id){
    case "1:26-04":yaw=113;break;
    case "1:26-05":yaw=146;break;
    case "1:26-06":yaw=172;break;
    case "1:26-07":yaw=208.93f;break;
    case "1:26-08":yaw=215.14f;break;
    case "1:26-09":yaw=238;break;
    default:return false;
   }
   if(Mathf.Abs(b.size.y-.6111f)>.003f||Mathf.Abs(b.min.y-.195f)>.004f)return false;
   float floor=1-b.min.y*1000;
   foreach(int s in new[]{-1,1}){
    float x=396*s;
    Case(x,floor,0,80,11,186,Alloy,6);
    Case(x,floor+10,0,39,-floor+18,66,Alloy,6);
    Case(x,10,0,61,29,134,Zinc,7);
    for(int j=-1;j<=1;j+=2)Ring(x,floor+11,76*j,7,5,Rust,6);
   }
   foreach(float y in new[]{57f,554f}){
    Rod(P(-558,y,0),P(558,y,0),34,Alloy,12);
    foreach(int s in new[]{-1,1}){
     Rod(P(s*550,y,0),P(s*570,y,0),41,Zinc,12);
     Rod(P(s*570,y,0),P(s*584,y,0),31,Alloy,6);
    }
   }
   for(int i=-6;i<=6;i++){
    float x=i*88;
    Color paint=Enamel*(.76f+.042f*((i+6)*7%5));
    // Thirteen cast sections linked by two horizontal headers, with a
    // real opening between the front and back columns of every section.
    foreach(int s in new[]{-1,1}){
     float z=63*s;
     Rod(P(x,57,0),P(x,57,z),36,paint,10);
     Rod(P(x,554,0),P(x,554,z),36,paint,10);
     Taper(x,54,z,36,64,25,paint,10);
     Taper(x,118,z,25,376,25,paint,10);
     Taper(x,494,z,25,62,36,paint,10);
     Taper(x,556,z,36,35,27,paint,10);
     Ring(x,591,z,27,4,paint,10);
     Taper(x,18,z,26,36,36,paint,10);
     Ring(x,14,z,26,4,paint,10);
    }
    Case(x,31,0,54,46,130,paint,8);
    Case(x,530,0,54,46,130,paint,8);
   }
   Rod(P(-584,554,0),P(-597,554,0),17,Brass,8);
   Rod(P(-590,554,0),P(-590,587,0),9,Brass,8);
   Ring(-590,587,0,12,9,Alloy,6);
   return true;
  }
 }
}
