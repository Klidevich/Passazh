using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A depth-only alternative to an existing Depth101 cell. The occluder is
// always in the very same draw, even when the cascade cuts across the cell.
// The full mesh and its bounds are retained. The visible mesh is never touched.
internal sealed class Sun108 : IDisposable {
 const int Layer=11;
 static readonly bool Build=Environment.GetEnvironmentVariable("PASSAGE_SUN108")=="1";
 internal static bool Bypass {get;set;}
 static readonly Vector3 Sun=FixedSky100.Direction.normalized;
 static readonly Vector3 U=Vector3.Cross(Vector3.up,Sun).normalized;
 static readonly Vector3 V=Vector3.Cross(Sun,U);
 // PassageSurface.shader cuts the olive van in world space.
 static readonly Bounds Cut=new Bounds(new Vector3(14.68f,1.52f,-10.77f),new Vector3(.65f,1.2f,2.1f));
 internal static bool Cover(MeshRenderer r){
  if(!Build || r.gameObject.layer!=Layer || r.sharedMaterial.renderQueue>2450)return false;
  var name=r.name;
  return (name=="wall"||name=="roof"||name=="skin"||name=="floor"||name=="soffit")&&!r.bounds.Intersects(Cut);
 }

 // Membership in the strict interior of four half-spaces. If three vertices
 // pass the SAME face, their convex hull also passes. No inferred rectangles,
 // sampled rays, neighbouring cells or bounding-box occluders.
 readonly struct Side {
  readonly Vector3 n;
  readonly float offset;
  public Side(Vector3 normal,Vector3 start,float inset){
   n=normal.normalized;offset=Vector3.Dot(n,start)+inset;
  }
  public bool Inside(Vector3 p)=>Vector3.Dot(n,p)>offset;
 }
 readonly struct Face {
  readonly Side back,ab,bc,ca;
  public Face(Vector3 a,Vector3 b,Vector3 c,Vector3 n){
   back=new Side(-n,a,.09f);
   ab=new Side(Vector3.Cross(Sun,b-a),a,.045f);
   bc=new Side(Vector3.Cross(Sun,c-b),b,.045f);
   ca=new Side(Vector3.Cross(Sun,a-c),c,.045f);
  }
  public bool Inside(Vector3 p)=>back.Inside(p)&&ab.Inside(p)&&bc.Inside(p)&&ca.Inside(p);
 }
 // Sparse 2 m bins in the plane normal to the sunlight. One bit per real
 // blocker, capped at 64 per cell. Overflow keeps potentially hidden triangles.
 static int Bin(Vector3 p,Vector3 basis)=>Mathf.FloorToInt(.5f*Vector3.Dot(p,basis));
 static ulong[] Masks(List<Vector3> coords,List<int> indices,List<(int first,int end)> covers){
  var faces=new List<Face>();
  var bins=new Dictionary<(int,int),List<int>>();
  foreach(var span in covers){
   for(int i=span.first;i<span.end&&faces.Count<64;i+=3){
    var a=coords[indices[i]];var b=coords[indices[i+1]];var c=coords[indices[i+2]];
    var n=Vector3.Cross(b-a,c-a);
    float projected=Vector3.Dot(Sun,n);
    if(Mathf.Abs(projected)<.7f || projected*projected<.0225f*n.sqrMagnitude)continue;
    if(projected<0){var swap=b;b=c;c=swap;n=-n;}
    int ax=Bin(a,U),bx=Bin(b,U),cx=Bin(c,U);
    int ay=Bin(a,V),by=Bin(b,V),cy=Bin(c,V);
    int x0=Math.Min(ax,Math.Min(bx,cx)),x1=Math.Max(ax,Math.Max(bx,cx));
    int y0=Math.Min(ay,Math.Min(by,cy)),y1=Math.Max(ay,Math.Max(by,cy));
    if(x1-x0>48||y1-y0>48)continue;
    int id=faces.Count;faces.Add(new Face(a,b,c,n));
    for(int x=x0;x<=x1;x++)for(int y=y0;y<=y1;y++){
     if(!bins.TryGetValue((x,y),out var bin))bins[(x,y)]=bin=new List<int>();
     bin.Add(id);
    }
   }
  }
  if(faces.Count==0)return null;
  var mask=new ulong[coords.Count];
  for(int i=0;i<coords.Count;i++){
   var p=coords[i];
   if(!bins.TryGetValue((Bin(p,U),Bin(p,V)),out var bin))continue;
   ulong hit=0;
   foreach(int id in bin)if(faces[id].Inside(p))hit|=1UL<<id;
   mask[i]=hit;
  }
  return mask;
 }

 sealed class Cell {
  public MeshFilter filter;
  public Mesh full,trimmed;
  public Bounds box;
  public bool reduced;
  public int saved;
 }
 readonly List<Cell> cells=new List<Cell>();
 int tested,saved,vertices;
 public string Summary=>$"sunTest={Build} saved={saved} active={ActiveSavedTriangles}";
 public int ActiveCells {get;private set;}
 public int ActiveSavedTriangles {get;private set;}
 public void Prepare(MeshFilter filter,List<Vector3> coords,List<int> indices,
                     List<(int first,int end)> covers,List<Mesh> owned){
  if(indices.Count<384)return;
  var mask=Masks(coords,indices,covers);
  if(mask==null)return;
  var keep=new List<int>(indices.Count);
  int span=0;
  for(int i=0;i<indices.Count;i+=3){
   while(span<covers.Count&&i>=covers[span].end)span++;
   bool fixedFace=span<covers.Count&&i>=covers[span].first;
   int a=indices[i],b=indices[i+1],c=indices[i+2];
   if(!fixedFace&&(mask[a]&mask[b]&mask[c])!=0)continue;
   keep.Add(a);keep.Add(b);keep.Add(c);
  }
  tested+=indices.Count/3;
  int removed=(indices.Count-keep.Count)/3;
  if(removed<64||removed*60<indices.Count||keep.Count==0)return;
  var remap=new int[coords.Count];
  var compact=new List<Vector3>(coords.Count);
  for(int i=0;i<keep.Count;i++){
   int old=keep[i];
   if(remap[old]==0){compact.Add(coords[old]);remap[old]=compact.Count;}
   keep[i]=remap[old]-1;
  }
  var full=filter.sharedMesh;
  var mesh=new Mesh{name="Passage108 fixed sun depth"};
  owned.Add(mesh);
  if(compact.Count>65534)mesh.indexFormat=IndexFormat.UInt32;
  mesh.SetVertices(compact);mesh.SetTriangles(keep,0,false);
  mesh.bounds=full.bounds; // Keep exactly the same per-cascade culling volume.
  mesh.UploadMeshData(true);
  cells.Add(new Cell{filter=filter,full=full,trimmed=mesh,box=full.bounds,saved=removed});
  saved+=removed;vertices+=coords.Count-compact.Count;
 }

 Transform root;
 Matrix4x4 initial;
 bool lastSun,hadLocal,reported;
 readonly List<(Vector3 p,float r2)> local=new List<(Vector3,float)>();
 public void Start(GameObject scene){
  Debug.Log($"P108_SUN build={Build} cells={cells.Count} tested={tested} savedTriangles={saved} savedVertices={vertices}");
  if(cells.Count==0)return;
  root=scene.transform;initial=root.localToWorldMatrix;
  Camera.onPreCull+=BeforeCamera;
 }
 static bool Casts(Light l)=>l && l.isActiveAndEnabled && l.shadows!=LightShadows.None &&
                             (l.cullingMask&(1<<Layer))!=0;
 // This Unity build still exposes the native per-layer API. The suggested
 // replacement scans every scene object, which is unsuitable for pre-cull.
#pragma warning disable CS0618
 bool FixedOnly(){
  if(Bypass || !PassageClimate.Ready93 || !root || !root.localToWorldMatrix.Equals(initial) ||
     QualitySettings.shadowCascades!=4 || !Mathf.Approximately(QualitySettings.shadowDistance,110f))return false;
  bool found=false;
  // Unity's per-layer light lists include dynamically spawned weapon lights.
  // Never search the scene hierarchy from a render callback.
  foreach(var light in Light.GetLights(LightType.Directional,Layer)){
   if(!Casts(light))continue;
   if(light.shadowNormalBias!=0 || (light.transform.forward+Sun).sqrMagnitude>1e-10f)return false;
   found=true;
  }
  return found;
 }
 void Gather(LightType type){
  foreach(var light in Light.GetLights(type,Layer)){
   if(!Casts(light))continue;
   float range=light.range+.25f;
   local.Add((light.transform.position,range*range));
  }
 }
#pragma warning restore CS0618
 void Select(bool useSun){
  if(lastSun==useSun && !hadLocal && local.Count==0)return;
  lastSun=useSun;hadLocal=local.Count!=0;
  ActiveCells=0;ActiveSavedTriangles=0;
  foreach(var cell in cells){
   bool reduce=useSun;
   foreach(var light in local)if(cell.box.SqrDistance(light.p)<=light.r2){reduce=false;break;}
   if(!cell.filter)continue;
   if(cell.reduced!=reduce){
    cell.filter.sharedMesh=reduce?cell.trimmed:cell.full;
    cell.reduced=reduce;
   }
   if(reduce){ActiveCells++;ActiveSavedTriangles+=cell.saved;}
  }
 }
 void BeforeCamera(Camera cam){
  try{
   local.Clear();
   bool useSun=FixedOnly();
   if(useSun){Gather(LightType.Point);Gather(LightType.Spot);}
   Select(useSun);
   if(useSun&&!reported){
    reported=true;
    Debug.Log($"P108_SUN active={ActiveCells} savedTriangles={ActiveSavedTriangles} local={local.Count}");
   }
  }catch(Exception e){
   Camera.onPreCull-=BeforeCamera;
   Restore();
   Debug.LogWarning("P108_SUN restored full shadow meshes: "+e.Message);
  }
 }
 void Restore(){
  foreach(var cell in cells)if(cell.filter&&cell.full)cell.filter.sharedMesh=cell.full;
  ActiveCells=ActiveSavedTriangles=0;
 }
 public void Dispose(){
  Camera.onPreCull-=BeforeCamera;
  Restore();cells.Clear();local.Clear();
 }
}
