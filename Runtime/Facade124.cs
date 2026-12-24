using System;
using System.Collections.Generic;
using UnityEngine;

// Applied after the cracks, recesses and exposed reinforcement. Only the
// selected render meshes get private replacements. Keep the existing
// materials, property blocks, renderer bounds, shadows and interaction.
internal sealed class Facade124 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}

 struct P {
  public Vector3 v;
  public Vector2 uv,light;
  public P(Vector3 v,Vector2 uv,Vector2 light=default){this.v=v;this.uv=uv;this.light=light;}
 }
 sealed class Surface {
  readonly List<Vector3> pos=new List<Vector3>(),norm=new List<Vector3>();
  readonly List<Vector2> uv=new List<Vector2>(),light=new List<Vector2>();
  readonly List<Color> tint=new List<Color>();
  public readonly List<int> indices=new List<int>();
  readonly bool mapped;
  public Surface(Mesh src,bool keep){
   mapped=src.uv2.Length==src.vertexCount;
   if(!keep)return;
   src.GetVertices(pos);src.GetNormals(norm);src.GetUVs(0,uv);src.GetColors(tint);
   if(mapped)src.GetUVs(1,light);
  }
  void Add(P p,Vector3 n,Color c){
   pos.Add(p.v);norm.Add(n);uv.Add(p.uv);tint.Add(c);
   if(mapped)light.Add(p.light);
  }
  public void Quad(P a,P b,P c,P d,Color colour,bool reverse=false){
   if(reverse){P swap=b;b=d;d=swap;}
   int i=pos.Count;
   var n=Vector3.Cross(c.v-a.v,d.v-b.v).normalized;
   Add(a,n,colour);Add(b,n,colour);Add(c,n,colour);Add(d,n,colour);
   indices.Add(i);indices.Add(i+1);indices.Add(i+2);
   indices.Add(i);indices.Add(i+2);indices.Add(i+3);
  }
  public Mesh Finish(Mesh src){
   var m=new Mesh{name=src.name,hideFlags=HideFlags.DontSave};
   if(pos.Count>65534)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
   m.SetVertices(pos);m.SetNormals(norm);m.SetUVs(0,uv);m.SetColors(tint);
   if(mapped)m.SetUVs(1,light);
   m.SetTriangles(indices,0,false);m.RecalculateTangents();m.bounds=src.bounds;
   return m;
  }
 }

 // The authored 24-vertex boards have six independently wound UV islands.
 // On their back and upper edge, length used to run along V and saturate
 // after 320 mm. Refer every long edge to the actual saw direction instead.
 static int Boards(Mesh src,Surface mesh,int window){
  var vertices=src.vertices;var colours=src.colors;
  if(vertices.Length%24!=0||src.uv2.Length!=0)return 0;
  for(int i=0;i<vertices.Length;i+=24){
   Vector3 origin=vertices[i+12],xAxis=vertices[i+13]-origin;
   Vector3 yAxis=vertices[i+15]-origin,inward=vertices[i+8]-origin;
   float length=xAxis.magnitude,height=yAxis.magnitude,depth=inward.magnitude;
   if(length<1.3f||length>2.01f||Mathf.Abs(height-.32f)>.001f||Mathf.Abs(depth-.076f)>.001f||
      Vector3.Dot(Vector3.Cross(xAxis,yAxis),inward)>=0)return 0;
   xAxis/=length;yAxis/=height;inward/=depth;
   int seed=window+11*(i/24);
   bool left=(seed&1)==0;
   float split=.085f+.149f*Mathf.Repeat(seed*.38197f,1f);
   float reach=.19f+.18f*Mathf.Repeat(seed*.618f,1f);
   float[] xs={0,.013f,.10f,reach,length-reach,length-.10f,length-.013f,length};
   P[,] front=new P[xs.Length,9],back=new P[xs.Length,9];
   Color timber=colours[i+12];
   for(int a=0;a<xs.Length;a++){
    float x=xs[a];
    float cut=1f-Mathf.SmoothStep(0f,1f,(left?x:length-x)/reach);
    float centre=split+.004f*Mathf.Sin(13f*x+seed)*cut;
    float[] ys={0,.012f,centre-.046f,centre-.011f,centre,centre+.011f,centre+.046f,height-.012f,height};
    for(int b=0;b<ys.Length;b++){
     float y=ys[b];
     bool end=a==0||a==xs.Length-1;
     bool rim=b==0||b==8;
     // A short V-shaped split starts at one sawn end. All relief goes
     // into the timber. Keep the original rear contact and length.
     float setback=Mathf.Max(end?.005f:0f,rim?.006f:0f);
     if(b==4)setback+=.014f*cut;
     Vector3 basePoint=origin+xAxis*x+yAxis*y;
     var tex=new Vector2(x,y)*.77f;
     front[a,b]=new P(basePoint+inward*setback,tex);
     back[a,b]=new P(basePoint+inward*depth,tex);
    }
   }
   int last=xs.Length-1;
   for(int a=0;a<last;a++)for(int b=0;b<8;b++){
    mesh.Quad(front[a,b],front[a+1,b],front[a+1,b+1],front[a,b+1],timber);
    mesh.Quad(back[a,b],back[a+1,b],back[a+1,b+1],back[a,b+1],timber,true);
   }
   // Use the centre of the same strip on the narrow edges and end grain.
   // Don't put the bright outer wear line down the middle of these faces.
   P Edge(P p,bool end){
    float distance=Vector3.Dot(p.v-origin,inward);
    return new P(p.v,new Vector2(end?p.uv.y:p.uv.x,.091f+.77f*distance));
   }
   for(int b=0;b<=8;b+=8)for(int a=0;a<last;a++){
    mesh.Quad(Edge(front[a,b],false),Edge(front[a+1,b],false),
     Edge(back[a+1,b],false),Edge(back[a,b],false),timber,b==0);
   }
   for(int a=0;a<=last;a+=last)for(int b=0;b<8;b++){
    mesh.Quad(Edge(front[a,b],true),Edge(front[a,b+1],true),
     Edge(back[a,b+1],true),Edge(back[a,b],true),timber,a==last);
   }
  }
  return vertices.Length/24;
 }

 // The original atlas already provides a bed and a single vertical joint.
 // Give the joint a shallow concave section rather than painting a second
 // seam. Leave the entire perimeter on the original brick, including any
 // surfaces modified by Rebar123. Do not rebuild clipped or folded quads.
 static int Courses(Mesh src,Surface mesh,Transform tr){
  var vertices=src.vertices;var uv=src.uv;var light=src.uv2;var colours=src.colors;
  var ids=src.GetTriangles(0);
  int count=0;
  var patch=new P[5,5];
  // The west opening is shaded by a deeper reveal. The steep return on
  // its lower edge hid the lime line from the parking viewpoint.
  float jointDepth=src.name=="48|arch-1|brick"?.0016f:.004f;
  float[] u={0,.0095f,.018f,.183f,.1902f};
  float[] v={0,.0095f,.018f,.059f,.0662f};
  var world=tr.localToWorldMatrix;
  var inv=tr.worldToLocalMatrix;
  for(int j=0;j<ids.Length;j+=3){
   int a=ids[j],b=ids[j+1],c=ids[j+2];
   bool valid=j+5<ids.Length&&ids[j+3]==a&&ids[j+4]==c;
   int d=valid?ids[j+5]:a;
   var size=uv[c];
   valid=valid&&Mathf.Abs(size.x-.1902f)<.0004f&&Mathf.Abs(size.y-.0662f)<.0004f&&
     uv[a]==Vector2.zero&&uv[b]==new Vector2(size.x,0f)&&uv[d]==new Vector2(0f,size.y);
   var p=world.MultiplyPoint3x4(vertices[a]);
   var right=world.MultiplyVector(vertices[b]-vertices[a]);
   var up=world.MultiplyVector(vertices[d]-vertices[a]);
   var n=Vector3.Cross(right,up).normalized;
   if(!valid||p.z> -31f||n.z>-.72f||Mathf.Abs(right.magnitude-.247f)>.006f||
      Mathf.Abs(up.magnitude-.086f)>.005f||
      Mathf.Abs(Vector3.Dot(n,world.MultiplyVector(vertices[c]-vertices[a])))>.0025f){
    mesh.indices.Add(a);mesh.indices.Add(b);mesh.indices.Add(c);
    continue;
   }
   // Match the existing mortar band's UV extent. Keep the clay face
   // flat, recess the joint 4 mm, ease the opposite arris over 9 mm.
   u[4]=size.x;v[4]=size.y;
   for(int x=0;x<5;x++)for(int y=0;y<5;y++){
    float s=u[x]/size.x,t=v[y]/size.y;
    Vector3 pos=Vector3.Lerp(Vector3.Lerp(vertices[a],vertices[b],s),Vector3.Lerp(vertices[d],vertices[c],s),t);
    if(x>0&&x<4&&y>0&&y<4){
     float sink=x==1||y==1?jointDepth:.0006f;
     pos-=inv.MultiplyVector(n*sink);
    }
    Vector2 lm=light.Length==vertices.Length?
      Vector2.Lerp(Vector2.Lerp(light[a],light[b],s),Vector2.Lerp(light[d],light[c],s),t):Vector2.zero;
    patch[x,y]=new P(pos,new Vector2(u[x],v[y]),lm);
   }
   for(int x=0;x<4;x++)for(int y=0;y<4;y++)
    mesh.Quad(patch[x,y],patch[x+1,y],patch[x+1,y+1],patch[x,y+1],colours[a]);
   count++;j+=3;
  }
  return count;
 }
 internal static string Install(GameObject root){
  if(root.GetComponent<Facade124>())return "P124 facade installed";
  var owner=root.AddComponent<Facade124>();
  int boards=0,west=0,centre=0,skipped=0,extra=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   var src=f.sharedMesh;
   if(!src)continue;
   int window;
   switch(src.name){
    case "48|glass-33|board":window=33;break;
    case "48|glass-55|board":window=55;break;
    case "48|glass-58|board":window=58;break;
    case "48|glass-115|board":window=115;break;
    case "48|arch-0|brick":case "48|arch-1|brick":window=0;break;
    default:continue;
   }
   if(!src.isReadable||src.subMeshCount!=1||src.colors.Length!=src.vertexCount||
      src.uv.Length!=src.vertexCount||src.normals.Length!=src.vertexCount||
      !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.isPartOfStaticBatch||
      !r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Faceted"||f.GetComponent<Collider>()){
    skipped++;continue;
   }
   var geo=new Surface(src,window==0);
   int count=window!=0?Boards(src,geo,window):Courses(src,geo,f.transform);
   if(count==0){skipped++;continue;}
   var copy=geo.Finish(src);owner.owned.Add(copy);
   extra+=(geo.indices.Count-(int)src.GetIndexCount(0))/3;
   f.sharedMesh=copy;
   if(window!=0)boards+=count;
   else if(src.name=="48|arch-1|brick"){
    west+=count;
    var mpb=new MaterialPropertyBlock();
    r.GetPropertyBlock(mpb);mpb.SetFloat("_Role28",-1.25f);r.SetPropertyBlock(mpb);
   }
   else centre+=count;
  }
  return $"P124 facade boards={boards} arch0={centre} arch1={west} extraTris={extra} skipped={skipped}";
 }
}
