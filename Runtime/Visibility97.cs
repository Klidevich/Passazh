using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using EFT.Interactive;

// Visibility for runtime additions and additive levels where the client may
// ignore the scene PVS. No sampling rays, distance cut-off or camera readback.
internal sealed class Visibility97 : IDisposable {
 const float Margin=.52f;
 const int Limit=1560;
 internal static bool Bypass;
 internal static int Hidden,Blocked,Updates;
 internal string Summary{get;private set;}
 internal static double LastMs,WorkerMs;
 struct Item {
  public MeshRenderer renderer;
  public ShadowCastingMode shadows;
  public Vector3 c,h;
  public bool hidden,covered,detail;
 }
 struct Node {
  public Vector3 c,h;
  public int end,leaf;
 }
 sealed class Axis : IComparer<Item>{
  public int i;
  public int Compare(Item a,Item b)=>a.c[i].CompareTo(b.c[i]);
 }
 struct Boundary {
  Vector3 n,an;
  float offset;
  public Boundary(Vector3 inward,Vector3 edge){
   n=inward;an=new Vector3(Mathf.Abs(n.x),Mathf.Abs(n.y),Mathf.Abs(n.z));
   offset=Vector3.Dot(n,edge)+.012f;
  }
  // 0 outside, 1 crossing (descend), 2 contained.
  [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
  public int Side(ref Node node){
   float d=n.x*node.c.x+n.y*node.c.y+n.z*node.c.z-offset;
   float radius=an.x*node.h.x+an.y*node.h.y+an.z*node.h.z;
   return d < -radius?0:d>radius?2:1;
  }
 }
 struct Edge {
  public Vector3 v,p;
  public Edge(Vector3 start,Vector3 end,Vector3 centre,Vector3 normal){
   p=start;v=Vector3.Cross(normal,end-start).normalized;
   if(Vector3.Dot(v,centre-p)<0)v=-v;
  }
  public Boundary Plane(Vector3 eye,Vector3 away,float depth){
   // The edge is at depth 0, the eye at -depth. Beyond the edge the
   // inside half-space is v + slope*z > 0. Take the smallest slope over
   // the entire eye neighbourhood, not just the current eye.
   float numerator=Vector3.Dot(v,eye-p)-Margin;
   return new Boundary(v+away*(numerator/(depth+(numerator>0?Margin:-Margin))),p);
  }
  public Boundary Parallel(Vector3 sun,Vector3 away,float depth){
   return new Boundary(v+away*(Vector3.Dot(v,sun)/depth),p);
  }
 }
 struct Face {
  public Vector3 n,c;
  public float area;
  public Edge a,b,d,e;
  public bool quad;
 }
 struct Candidate : IComparable<Candidate>{
  public float score;
  public int index;
  public int CompareTo(Candidate b)=>b.score.CompareTo(score);
 }
 readonly Face[] faces;
 readonly Candidate[] ranking;
 readonly Item[] items;
 readonly Node[] tree;
 readonly int[] parent;
 readonly bool[] complete;
 readonly bool[] hidden,result;
 Task pending;
 Vector3 pendingEye;
 float pendingNear;
 double backgroundMs;
 readonly Axis compare=new Axis();
 int cursor;
 bool valid,failed;
 Vector3 last;
 Camera eyeCamera;
 int Build(int start,int count,int ancestor=-1){
  int ix=cursor++;
  parent[ix]=ancestor;
  Vector3 min=items[start].c-items[start].h,max=items[start].c+items[start].h;
  for(int j=start+1;j<start+count;j++){
   min=Vector3.Min(min,items[j].c-items[j].h);
   max=Vector3.Max(max,items[j].c+items[j].h);
  }
  if(count>1){
   var dim=max-min;compare.i=dim.x>dim.y?(dim.x>dim.z?0:2):(dim.y>dim.z?1:2);
   Array.Sort(items,start,count,compare);
   Build(start,count/2,ix);Build(start+count/2,count-count/2,ix);
  }
  tree[ix]=new Node{c=(min+max)*.5f,h=(max-min)*.5f,end=cursor,leaf=start};
  return ix;
 }
 static void Extract(MeshRenderer r,Mesh mesh,List<Face> faces){
  if(!mesh.isReadable||mesh.subMeshCount!=1||r.isPartOfStaticBatch)return;
  var verts=mesh.vertices;var inds=mesh.triangles;
  var world=r.localToWorldMatrix;
  for(int j=0;j<verts.Length;j++)verts[j]=world.MultiplyPoint3x4(verts[j]);
  var pending=new Dictionary<(Vector3 centre,Vector3 start), (int index,Vector3 end,Vector3 other)>();
  for(int j=0;j+2<inds.Length;j+=3){
   var a=verts[inds[j]];var b=verts[inds[j+1]];var d=verts[inds[j+2]];
   var n=Vector3.Cross(b-a,d-a);float size=n.magnitude;
   if(size<1.6f || size<.69f*Mathf.Max((b-a).magnitude,Mathf.Max((d-a).magnitude,(d-b).magnitude)))continue;
   n/=size;var c=(a+b+d)/3;
   // Pair exact, complementary wall triangles across their common diagonal.
   // A conservative inset in Boundary.Plane exceeds the coplanarity tolerance.
   // Never extrapolate a rectangle from bounds or span a window aperture.
   var ab=(a-b).sqrMagnitude;var ad=(a-d).sqrMagnitude;var bd=(b-d).sqrMagnitude;
   if(ad>ab&&ad>=bd){var v=d;d=b;b=v;}
   else if(bd>ab&&bd>ad){var v=d;d=a;a=v;}
   if(a.x>b.x || (a.x==b.x && (a.y>b.y || (a.y==b.y && a.z>b.z)))){var v=b;b=a;a=v;}
   var centre=(a+b)*.5f;
   var key=(centre,a);
   if(pending.TryGetValue(key,out var old) && old.end.Equals(b) &&
      ((old.other+d)-(a+b)).sqrMagnitude<1e-9f){
    var t=old.other;
    faces[old.index]=new Face{n=n,c=centre,area=size,quad=true,
      a=new Edge(a,d,centre,n),b=new Edge(d,b,centre,n),
      d=new Edge(b,t,centre,n),e=new Edge(t,a,centre,n)};
    pending.Remove(key);
    continue;
   }
   pending[key]=(faces.Count,b,d);
   // An exact opaque triangle, never the bounds of a wall with holes.
   faces.Add(new Face{n=n,c=c,area=size*.5f,a=new Edge(a,b,c,n),b=new Edge(b,d,c,n),d=new Edge(d,a,c,n)});
  }
 }
 public Visibility97(GameObject root,HashSet<MeshRenderer> fixedCasters) {
  Bypass=false;Hidden=Blocked=Updates=0;LastMs=0;
  var entries=new List<Item>();var solids=new List<Face>();var sunFaces=new List<Face>();
  var detailed=root.GetComponent<Props122>()?.Details();
  var skip=new Bounds(new Vector3(14.68f,1.52f,-10.77f),new Vector3(.5f,.95f,1.96f));
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
   if(!r.enabled||r.forceRenderingOff||r.gameObject.layer==22||
      !r.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh||!r.sharedMaterial||
      r.GetComponentInParent<Door>()||r.GetComponentInParent<Animator>()||r.GetComponentInParent<LODGroup>())continue;
   var mat=r.sharedMaterial;
   if(!mat.shader||!mat.shader.name.StartsWith("Passage/",StringComparison.Ordinal))continue;
   if(mat.HasProperty("_Foliage")&&mat.GetFloat("_Foliage")>.01f)continue;
   var b=r.bounds;
   if(mat.shader.name=="Passage/Faceted"&&mat.renderQueue<=2450&&!b.Intersects(skip)&&
     (r.name=="wall"||r.name=="skin"||r.name=="roof"||r.name=="floor"||r.name=="soffit")){
    int start=solids.Count;
    Extract(r,f.sharedMesh,solids);
    if(fixedCasters!=null&&fixedCasters.Contains(r)&&((-36176105 & (1<<r.gameObject.layer))!=0))
     for(int j=start;j<solids.Count;j++)sunFaces.Add(solids[j]);
    // The source walls can also be behind a closer opaque wall. Keep
    // the depth pass independent of whether the camera sees the surface.
   }
   if(b.size.sqrMagnitude>900||r.shadowCastingMode==ShadowCastingMode.ShadowsOnly)continue;
   if(r.shadowCastingMode==ShadowCastingMode.TwoSided){
    // Local09 explicitly specifies Cull Off, also for the shadow pass.
    // Switching to ShadowsOnly therefore keeps the original silhouette.
    // All parts must be rigid, including secondary material slots.
    if(mat.shader.name!="Passage/Local09"&&mat.shader.name!="Passage/Faceted")continue;
    bool rigid=true;
    foreach(var m in r.sharedMaterials)if(!m || m.shader!=mat.shader || (mat.shader.name=="Passage/Local09" && (m.GetFloat("_Tree")>.5f ||
       m.GetFloat("_Foliage")>.01f))){rigid=false;break;}
    if(!rigid || r.GetComponentInParent<Rigidbody>())continue;
   }
   entries.Add(new Item{renderer=r,c=b.center,h=b.extents+Vector3.one*.045f,shadows=r.shadowCastingMode,detail=detailed!=null&&detailed.Contains(r)});
  }
  items=entries.ToArray();faces=solids.ToArray();ranking=new Candidate[faces.Length];
  tree=new Node[items.Length*2];hidden=new bool[items.Length];result=new bool[items.Length];
  parent=new int[tree.Length];complete=new bool[tree.Length];
  if(items.Length>0)Build(0,items.Length);
  Parallel102(sunFaces,root);
  Debug.Log("P97_VISIBLE eligible="+items.Length+" faces="+faces.Length+" quads="+Array.FindAll(faces,f=>f.quad).Length);
  Camera.onPreCull+=Before;
 }
 // Omit an invisible object's depth draw only if its inflated box lies
 // entirely downstream of a fixed two-sided caster. Keep local light volumes.
 void Parallel102(List<Face> casters,GameObject root){
  var sun=FixedSky100.Direction;
  foreach(var f in casters){
   float dot=Vector3.Dot(f.n,sun),d=Mathf.Abs(dot);
   if(d<.12f)continue;
   var away=dot<0?f.n:-f.n;
   Mark102(new Boundary(away,f.c),f.a.Parallel(sun,away,d),f.b.Parallel(sun,away,d),
     f.d.Parallel(sun,away,d),f.quad,f.quad?f.e.Parallel(sun,away,d):default(Boundary));
  }
  int count=0;
  var local=Array.FindAll(root.GetComponentsInChildren<Light>(true),
    l=>l.type!=LightType.Directional&&l.shadows!=LightShadows.None);
  for(int j=0;j<items.Length;j++){
   ref var it=ref items[j];
   if(!result[j]||it.shadows==ShadowCastingMode.Off)continue;
   bool keep=false;var box=new Bounds(it.c,it.h*2);
   foreach(var l in local)if(box.SqrDistance(l.transform.position)<l.range*l.range){keep=true;break;}
   if(!keep){it.covered=true;count++;}
  }
  Summary="eligible="+items.Length+" faces="+casters.Count+" covered="+count+" local="+local.Length;
 }
 void Compute(Vector3 eye,float near){
  // Worker operates strictly on the copied geometry. No engine objects.
  var started=System.Diagnostics.Stopwatch.GetTimestamp();
  Array.Clear(result,0,result.Length);
  Array.Clear(complete,0,cursor);
  int count=0;
  for(int j=0;j<faces.Length;j++){
   ref var f=ref faces[j];Vector3 dir=f.c-eye;
   float d=Mathf.Abs(Vector3.Dot(f.n,dir));
   if(d<near+Margin+.12f)continue;
   float dist=dir.sqrMagnitude;
   // Many very large ground slabs lie below the viewer and can only
   // occlude the basement. Keep wall openings represented in the budget.
   float score=f.area*d/(dist*(float)Math.Sqrt(dist));
   if(Math.Abs(f.n.y)>.9f)score*=.31f;
   if(score>.00016f)ranking[count++]=new Candidate{score=score,index=j};
  }
  Array.Sort(ranking,0,count);
  for(int k=0;k<Math.Min(count,Limit);k++){
   ref var f=ref faces[ranking[k].index];
   float dist=Vector3.Dot(f.n,f.c-eye);
   var away=dist>0?f.n:-f.n;
   var depth=new Boundary(away,f.c);dist=Mathf.Abs(dist);
   var p=f.a.Plane(eye,away,dist);var q=f.b.Plane(eye,away,dist);var s=f.d.Plane(eye,away,dist);
   var extra=f.quad?f.e.Plane(eye,away,dist):default(Boundary);
   Mark102(depth,p,q,s,f.quad,extra);
  }
  backgroundMs=(System.Diagnostics.Stopwatch.GetTimestamp()-started)*1000.0/System.Diagnostics.Stopwatch.Frequency;
 }
 void Mark102(Boundary depth,Boundary p,Boundary q,Boundary s,bool quad,Boundary extra){
   for(int i=0;i<cursor;){
    ref var node=ref tree[i];
    // Occluders form a union for ONE eye position. Once the entire
    // subtree is marked, no later face can change any of its leaves.
    if(complete[i]){i=node.end;continue;}
    int v=depth.Side(ref node);
    if(v==0||(v*=p.Side(ref node))==0||(v*=q.Side(ref node))==0||(v*=s.Side(ref node))==0){i=node.end;continue;}
    if(quad && (v*=extra.Side(ref node))==0){i=node.end;continue;}
    if(v==(quad?32:16)){
     int stop=node.leaf+(node.end-i+1)/2;
     for(int j=node.leaf;j<stop;j++)result[j]=true;
     complete[i]=true;
     for(int up=parent[i];up>=0;up=parent[up]){
      int left=up+1,right=tree[left].end;
      if(!complete[left]||!complete[right])break;
      complete[up]=true;
     }
     i=node.end;
    }else i++;
   }
 }
 void Apply(){
  Hidden=Blocked=0;
  for(int i=0;i<items.Length;i++){
   ref var item=ref items[i];bool hide=hidden[i];
   if(hide){Hidden++;if(item.shadows==ShadowCastingMode.Off||item.covered)Blocked++;}
   // The client's scene setup can turn off an already registered renderer
   // without changing our visibility cache. Reconcile only the new static
   // details when the player enters their cell.
   if(item.detail&&!hide&&item.renderer&&!item.renderer.enabled){
    item.renderer.enabled=true;
    if(!item.hidden&&reconciled.Add(item.renderer))
     item.renderer.GetComponentInParent<Props122>()?.Report?.Invoke("P122 reactivated "+item.renderer.transform.parent.name);
   }
   if(hide==item.hidden||!item.renderer)continue;
   // Do not touch deliberately hidden meshes, colliders or gameplay.
   // Preserve casters which can still project from behind the wall.
   if(item.shadows==ShadowCastingMode.Off||item.covered)item.renderer.enabled=!hide;
   else item.renderer.shadowCastingMode=hide?ShadowCastingMode.ShadowsOnly:item.shadows;
   item.hidden=hide;
  }
 }
 readonly HashSet<MeshRenderer> reconciled=new HashSet<MeshRenderer>();
 void Clear(){
  if(!valid&&Hidden==0)return;
  Array.Clear(hidden,0,hidden.Length);Apply();valid=false;
 }
 float lastNear;
 void Work(){Compute(pendingEye,pendingNear);}
 void Before(Camera cam){
  if(failed||!cam)return;
  try{
   if(Bypass||!PassageClimate.Ready93){Clear();return;}
   var pos=cam.transform.position;
   // Reuse is independent of rotation. A wider near clip, a teleport or
   // another viewpoint must be handled before the renderer list is built.
   if(cam.cameraType!=CameraType.Game||cam.orthographic||cam!=Camera.main){
    if(valid&&(cam.cullingMask&1)!=0&&(cam.orthographic||cam.nearClipPlane>lastNear||(pos-last).sqrMagnitude>.25f))Clear();
    return;
   }
   float near=cam.nearClipPlane;
   if(pending!=null&&pending.IsCompleted){
    pending.GetAwaiter().GetResult();
    pending=null;
    if((pendingEye-pos).sqrMagnitude<.25f&&near<=pendingNear){
     double start=Time.realtimeSinceStartupAsDouble;
     Array.Copy(result,hidden,hidden.Length);
     Apply();last=pendingEye;lastNear=pendingNear;eyeCamera=cam;valid=true;
     WorkerMs=backgroundMs;LastMs=(Time.realtimeSinceStartupAsDouble-start)*1000;
     Updates++;
    }
   }
   if(valid&&(cam!=eyeCamera||near>lastNear||(pos-last).sqrMagnitude>.25f))Clear();
   // Ask in advance, keep the old set only while inside its proven radius.
   // If the player teleports or the worker is late, draw everything instead.
   if(pending==null&&(!valid||(pos-last).sqrMagnitude>.0324f)){
    pendingEye=pos;pendingNear=near;pending=Task.Run(Work);
   }
  }catch(Exception ex){failed=true;Clear();Debug.LogWarning("P97 culling disabled "+ex);}
 }
 public void Dispose(){Camera.onPreCull-=Before;Clear();eyeCamera=null;}
}
