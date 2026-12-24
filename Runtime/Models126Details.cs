using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Models126 {
 // Geometry inside a mount uses millimetres. Positive z points into the room,
 // except at the garage door where it faces the yard.
 internal sealed partial class Builder {
  readonly Paper form;
  int nextNotice;
  Paper current;
  Matrix4x4 toLocal;
  readonly List<V> positions=new List<V>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<Color> colors=new List<Color>();
  readonly List<int> body=new List<int>(),print=new List<int>();
  static readonly Color Steel=new Color(.69f,.72f,.72f),Edge=new Color(.84f,.84f,.78f),Black=new Color(.18f,.19f,.17f),
    Maroon=new Color(.64f,.30f,.19f),Teal=new Color(.47f,.67f,.66f),Ochre=new Color(.92f,.65f,.26f),
    Wood=new Color(.68f,.53f,.36f),Frame=new Color(.45f,.40f,.31f),Manila=new Color(.86f,.78f,.59f);
  internal Builder(Paper form){this.form=form;}
  internal void Begin(MeshFilter f,V centre,Quaternion angle){
   toLocal=f.transform.worldToLocalMatrix*Matrix4x4.TRS(centre,angle,V.one*.001f);
   positions.Clear();colors.Clear();uv.Clear();body.Clear();print.Clear();
   current=null;
  }
  internal Mesh Make(Models126 owner,Mesh src,int keep=0,int removed=0){
   var m=owner.Own(new Mesh{name=src.name});
   // Keep the remaining triangles of a prior room batch in the same renderer.
   // Preserve the original UVs, winding and vertex colors of that prefix.
   if(keep>0){
    int offset=positions.Count;
    var vv=src.vertices;var t=src.triangles;var c=src.colors;var u=src.uv;
    for(int k=0;k<keep;k++){
     positions.Add(vv[k]);colors.Add(k<c.Length?c[k]:Color.white);uv.Add(k<u.Length?u[k]:Vector2.zero);
    }
    for(int k=0;k<t.Length-removed;k++)body.Add(offset+t[k]);
   }
   m.SetVertices(positions);m.SetColors(colors);m.SetUVs(0,uv);
   if(keep>0&&src.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord1)){
    var second=new Vector2[positions.Count];
    Array.Copy(src.uv2,0,second,positions.Count-keep,keep);
    m.uv2=second;
   }
   m.subMeshCount=print.Count==0?1:2;
   m.SetTriangles(body,0);if(print.Count>0)m.SetTriangles(print,1);
   m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
   return m;
  }
  internal void Bind(MeshRenderer r){
   if(print.Count>0)r.sharedMaterials=new[]{r.sharedMaterial,current.mat};
  }
  void Point(V p,Color c,Vector2 tex){
   positions.Add(toLocal.MultiplyPoint3x4(p));colors.Add(c);uv.Add(tex);
  }
  void Face(V a,V b,V c,V d,Color tint){
   int k=positions.Count;
   float x=(b-a).magnitude*.0014f,y=(d-a).magnitude*.0014f;
   Vector2 start=new Vector2((a.x+a.z*.41f)*.00074f,(a.y+a.z*.7f)*.00074f);
   Point(a,tint,start);Point(b,tint,start+new Vector2(x,0));
   Point(c,tint,start+new Vector2(x,y));Point(d,tint,start+new Vector2(0,y));
   Quad(body,k);
  }
  static void Quad(List<int> t,int k){
   t.Add(k);t.Add(k+1);t.Add(k+2);t.Add(k);t.Add(k+2);t.Add(k+3);
  }
  void Box(Color color,float x,float y,float z,float w,float h,float d,float degrees=0){
   V centre=new V(x,y,z);var rotation=Quaternion.AngleAxis(degrees,V.forward);
   var a=rotation*V.right*(w*.5f);var b=rotation*V.up*(h*.5f);var c=V.forward*(d*.5f);
   var v0=centre-a-b-c;var v1=centre+a-b-c;var v2=centre+a+b-c;var v3=centre-a+b-c;
   var v4=centre-a-b+c;var v5=centre+a-b+c;var v6=centre+a+b+c;var v7=centre-a+b+c;
   Face(v4,v5,v6,v7,color);Face(v1,v0,v3,v2,color);
   Face(v0,v4,v7,v3,color);Face(v5,v1,v2,v6,color);
   Face(v7,v6,v2,v3,color);Face(v0,v1,v5,v4,color);
  }
  void Pin(Color color,float x,float y,float z,float r=5,float d=4){
   V p=new V(x,y,z);V h=V.forward*d;
   V PointAt(int i)=>p+r*new V(Mathf.Cos(i*Mathf.PI/3),Mathf.Sin(i*Mathf.PI/3),0);
   for(int i=0;i<6;i++)Face(PointAt(i),PointAt(i+1),PointAt(i+1)+h,PointAt(i)+h,color);
   Face(PointAt(0)+h,PointAt(1)+h,PointAt(2)+h,PointAt(3)+h,color);
   Face(PointAt(0)+h,PointAt(3)+h,PointAt(4)+h,PointAt(5)+h,color);
  }
  void Sheet(float x,float y,float z,float w,float h,float degrees,int seed){
   int tile=nextNotice;nextNotice=(nextNotice+5)&15;
   var q=Quaternion.AngleAxis(degrees,V.forward);
   var centre=new V(x,y,z);
   float lift=3+seed%9;
   void Corner(float u,float v){
    float h0=(1-v)*(1-v)*lift*(seed%2==0?u:1-u);
    var p=centre+q*new V((u-.5f)*w,(v-.5f)*h,h0);
    // Looking along -Z the viewer's right is -X. PNG row zero is at the top.
    var tex=new Vector2((tile%4+.009f+.982f*(1-u))*.25f,(4-tile/4+.009f+.982f*v)*.2f);
    Point(p,Manila,tex);
   }
   for(int j=0;j<3;j++)for(int i=0;i<2;i++){
    int k=positions.Count;float a=j/3f,b=(j+1)/3f;
    Corner(i*.5f,a);Corner((i+1)*.5f,a);Corner((i+1)*.5f,b);Corner(i*.5f,b);
    Quad(current!=null?print:body,k);
   }
   var p0=centre+q*new V(0,h*.5f-9,0);
   Pin(seed%3==0?Maroon:seed%3==1?Teal:Edge,p0.x,p0.y,z-6,5.5f,11);
  }
  internal void Board(float w,float h,int seed,float back){
   current=form;nextNotice=(seed*11+seed/9)&15;
   float z=back+21;var color=seed%4==0?Teal:seed%4==1?Steel:Wood;
   Box(Frame,0,0,back+9,w,h,22);
   Box(color,0,0,z,w-28,h-28,6);
   foreach(int s in new[]{-1,1}){
    Box(color,s*(w*.5f-7),0,z+3,14,h,16);
    Box(color,0,s*(h*.5f-7),z+3,w-28,14,16);
    foreach(int t in new[]{-1,1})Pin(Black,s*(w*.5f-8),t*(h*.5f-8),z+10,4,3);
   }
   // A thumb-worn edge and paired rivets on a shallow folded-steel lip.
   Box(Steel,0,-h*.5f+18,z+13,w-29,3,18);
   Box(Frame,0,-h*.5f+23,z+23,w-29,10,3);
   if(seed%5==1){
    Sheet(-w*.208f,seed%2==1?-8:10,z+6,w*.405f,h*.77f,2,seed);
    Sheet(w*.223f,34,z+6,w*.329f,h*.59f,-4,seed+1);
   }else{
    int cols=w>640&&seed%3!=0?3:2;
    float cell=(w-62)/cols;
    for(int i=0;i<cols;i++){
     float x=(i-(cols-1)*.5f)*cell;
     float height=Mathf.Min(cell*1.14f,h*.45f);
     Sheet(x,h*.178f+(i*3+seed)%13,z+6,.75f*height,height,(i*2+seed*3)%9-4,i+seed);
     if((seed+i)%3!=0)Sheet(x-3,-.239f*h,z+6,.239f*h,.318f*h,2-(seed+3*i)%6,i+5+seed);
     else{
      Pin(Black,x-12,-36,z+2);
      Pin(Maroon,x+21,-52,z+2);
     }
    }
   }
  }
  internal void Panel(string id,int seed){
   if(id=="b:40-03"){
    // The exported clean-out is a deep box. Keep the existing service volume.
    Box(Frame,0,0,-24,720,425,690);
    Box(Black,0,0,326,703,410,18);
    Box(Teal,0,0,340,667,371,14);
    foreach(int i in new[]{-1,1}){
     Box(Steel,-329,115*i,350,65,58,8);
     Box(Black,-334,115*i,357,12,65,13);
     Pin(Edge,-310,115*i,353);
     Pin(Steel,314,117*i,346);
     Box(Black,262,57*i,366,14,14,39);
    }
    Box(Steel,262,0,392,17,134,15);
    for(int j=0;j<8;j++)Box(Frame,-80,98-27*j,350,227,11,11);
    return;
   }
   if(id=="1:11-01"||id=="2:Г1-01"||id=="b:29-01"){
    foreach(int s in new[]{-1,1}){
     Box(Steel,s*383,0,0,34,425,88);
     Box(Steel,0,203*s,0,732,19,88);
     Pin(Black,s*384,177,43);Pin(Black,s*384,-177,43);
    }
    for(int x=-3;x<=3;x++)Box(Frame,x*99,0,14,12,390,13);
    for(int y=-2;y<=2;y++)Box(Frame,0,y*82,27,734,10,13);
    return;
   }
   if(id=="b:02-01"||id=="b:05-05"||id=="b:19-05"){
    Box(Black,0,0,-6,790,424,78);
    Box(Steel,0,0,31,768,401,12);
    int columns=id=="b:19-05"?7:id=="b:02-01"?5:4;
    for(int j=0;j<columns;j++){
     float x=(j-(columns-1)*.5f)*(640f/columns);
     Pin(Black,x,-83,37,19,5);
     Pin(j%3==0?Maroon:Teal,x,-83,41,12,5);
     Box(Black,x,12,39,20,76,6);
     Box(Edge,x,19*(j%2==0?1:-1),44,23,21,6);
     Box(Manila,x,86,39,62,20,5);
    }
    foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})Pin(Frame,362*i,178*j,37);
    return;
   }
   Board(758,422,seed,-45);
  }
  // The wall is curved. Wrap both jambs at their measured local depths and
  // offset the straight roller rails towards the yard. Keep a human-sized UV
  // scale on all long metal sections. No ground strip or doorway collider.
  internal void Gate(){
   Color painted=new Color(.50f,.696f,.705f),worn=new Color(.55f,.42f,.31f);
   foreach(int s in new[]{-1,1}){
    float z=s<0?-70:-16;
    float x=1894*s;
    Box(Steel,x,1600,z,84,3200,256);
    Box(Black,x-22*s,1600,z,55,3200,237);
    Box(painted,x,1600,z+127,140,3200,18);
    Box(painted,x,1600,z-127,140,3200,18);
    Box(Black,x,1600,(z+245)*.5f,82,3200,205-z);
    Box(painted,x,1600,228,87,3200,30);
    Box(Steel,x-31*s,1600,192,15,3200,47);
    Box(Black,x-24*s,1600,167,10,3200,12);
    Box(worn,x,170,248,99,340,13);
    for(int y=110;y<3180;y+=445){
     Pin(Edge,x,y,242,10,8);
     Pin(Black,x+48*s,y,z+135,10,8);
     Box(worn,x+32*s,y,z-141,33,56,11);
    }
    Box(Black,1948*s,3430,184,30,372,386);
    Box(Teal,1968*s,3433,184,12,329,353);
   }
   Box(Steel,0,3200,-28,3860,81,341);
   Box(Frame,0,3238,169,3860,33,418);
   Box(painted,0,3441,398,3890,389,39);
   Box(Teal,0,3631,196,3920,36,487);
   Box(Steel,0,3614,435,3940,33,13);
   Box(Black,0,3434,0,3880,345,46);
   for(int x=-1800;x<1850;x+=300)Pin(Edge,x,3290,415,8,7);
   // The final few slats and pull rail are visible underneath the hood.
   for(int j=0;j<6;j++){
    float y=3202-j*74;
    Box(j%3==0?Teal:painted,0,y,166,3742,71,26);
    Box(Edge,0,y+23,181,3732,6,6);
    Box(Black,0,y-33,164,3730,9,20);
   }
   Box(Steel,0,2771,170,3750,50,59);
   Box(Black,0,2737,170,3742,21,42);
   foreach(int s in new[]{-1,1}){
    Box(worn,941*s,2773,202,261,40,9);
    foreach(int j in new[]{-1,1})Box(Black,941*s+99*j,2774,223,14,20,43);
    Box(Edge,941*s,2774,247,216,16,13);
    Pin(Black,1390*s,2776,199,13,6);
   }
  }
 }
}
