using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

// Run once after LocalLibrary.Attach, before static shadow and visibility batching.
// Source meshes, materials, game data and physical colliders remain untouched.
internal sealed class Wash121 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){
  foreach(var mesh in owned)if(mesh)Destroy(mesh);
 }
 static bool Visible(MeshFilter f){
  return f && f.sharedMesh && f.sharedMesh.isReadable && f.gameObject.activeInHierarchy &&
    f.TryGetComponent<MeshRenderer>(out var r) && r.enabled && !r.forceRenderingOff && !r.isPartOfStaticBatch;
 }
 static Bounds BoundsOf(Vector3[] points,int start,int count,Matrix4x4 matrix){
  var b=new Bounds(matrix.MultiplyPoint3x4(points[start]),Vector3.zero);
  for(int i=start+1;i<start+count;i++)b.Encapsulate(matrix.MultiplyPoint3x4(points[i]));
  return b;
 }
 // Only use the renderable part of an already placed static carton.
 // Its pose converts the source model's native axes to the shelf axes.
 sealed class Carton {
  internal Mesh mesh;
  internal Material material;
  internal Matrix4x4 pose;
  internal Bounds bounds;
  internal static Carton Read(Transform host,bool upright){
   if(!host)return null;
   var f=host.GetComponentInChildren<MeshFilter>();
   if(!Visible(f)||f.sharedMesh.subMeshCount!=1)return null;
   var mat=f.GetComponent<MeshRenderer>().sharedMaterial;
   if(!mat)return null;
   var pts=f.sharedMesh.vertices;
   var pose=host.worldToLocalMatrix*f.transform.localToWorldMatrix;
   if(upright)pose=Matrix4x4.Rotate(Quaternion.Euler(90f,0,0))*pose;
   var b=BoundsOf(pts,0,pts.Length,pose);
   return b.size.x<.01f||b.size.y<.01f||b.size.z<.01f?null:
    new Carton{mesh=f.sharedMesh,material=mat,pose=pose,bounds=b};
  }
  internal CombineInstance Fit(Vector3 foot,Quaternion rotation,Vector3 size){
   Vector3 s=bounds.size;
   var scale=new Vector3(size.x/s.x,size.y/s.y,size.z/s.z);
   Vector3 basePoint=bounds.center-Vector3.up*bounds.extents.y;
   return new CombineInstance{mesh=mesh,transform=Matrix4x4.TRS(foot,rotation,scale)*
    Matrix4x4.Translate(-basePoint)*pose};
  }
 }
 sealed class Batch {
  internal readonly Dictionary<Carton,List<CombineInstance>> groups=new Dictionary<Carton,List<CombineInstance>>();
  internal void Add(Carton c,Vector3 foot,Quaternion rotation,Vector3 size){
   if(!groups.TryGetValue(c,out var list))groups.Add(c,list=new List<CombineInstance>());
   list.Add(c.Fit(foot,rotation,size));
  }
 }
 void Place(Batch batch,MeshFilter original){
  foreach(var pair in batch.groups){
   var m=new Mesh{name="Wash121 "+original.sharedMesh.name+" "+pair.Key.mesh.name};
   owned.Add(m);
   if(pair.Key.mesh.vertexCount*pair.Value.Count>65534)m.indexFormat=IndexFormat.UInt32;
   m.CombineMeshes(pair.Value.ToArray(),true,true);
   var go=new GameObject(m.name){layer=original.gameObject.layer};
   go.transform.SetParent(original.transform,false);
   go.AddComponent<MeshFilter>().sharedMesh=m;
   var r=go.AddComponent<MeshRenderer>();
   r.sharedMaterial=pair.Key.material;
   r.shadowCastingMode=ShadowCastingMode.On;
   r.receiveShadows=true;
  }
 }
 // The 5-deck frame has nine boxes in the iron mesh. The packed shelf
 // inserts and label strips are separate meshes, 36 vertices per item.
 int FillRack(MeshFilter f,MeshFilter strips,MeshFilter iron,Carton edge,Carton taped){
  if(!Visible(iron)||!Visible(strips)||iron.sharedMesh.vertexCount!=324)return 0;
  var points=f.sharedMesh.vertices;
  if(points.Length==0||points.Length%36!=0||points.Length!=strips.sharedMesh.vertexCount)return 0;
  float frameHeight=iron.GetComponent<MeshRenderer>().bounds.size.y;
  if(Mathf.Abs(frameHeight-1.64f)>.002f&&Mathf.Abs(frameHeight-1.73f)>.002f)return 0;
  var batch=new Batch();
  for(int j=0;j<points.Length;j+=36){
   var b=BoundsOf(points,j,36,Matrix4x4.identity);
   if(b.size.y<.208f||b.size.y>.225f)return 0;
   // Find the long edge even for racks baked into the scene at an angle.
   Vector3 axis=Vector3.zero;
   for(int k=j;k<j+36;k++){
    var v=points[k]-points[j];
    if(Mathf.Abs(v.y)>.001f||v.sqrMagnitude<=axis.sqrMagnitude)continue;
    int count=0;
    for(int h=j;h<j+36;h++){
     var side=points[h]-points[j];
     if(Mathf.Abs(Vector3.Dot(side,v))<.00001f)count++;
    }
    if(count>=12)axis=v;
   }
   if(axis.sqrMagnitude<.0025f)return 0;
   var direction=Quaternion.LookRotation(Vector3.Cross(axis,Vector3.up),Vector3.up);
   if(j%72!=0)direction*=Quaternion.Euler(0,180,0);
   var size=BoundsOf(points,j,36,Matrix4x4.Rotate(Quaternion.Inverse(direction))).size;
   if(size.x>.34f||size.z>.24f)return 0;
   bool broad=size.z>.145f && j%108!=36;
   size.x*=broad?.84f:.985f;
   size.z*=.96f;
   size.y*=j%108==0?.93f:.99f;
   batch.Add(broad?taped:edge,b.center-Vector3.up*b.extents.y,direction,size);
  }
  Place(batch,f);
  f.GetComponent<MeshRenderer>().enabled=false;
  strips.GetComponent<MeshRenderer>().enabled=false;
  return points.Length/36;
 }
 sealed class Label {
  internal Vector3 center;
  internal MeshFilter source;
  internal int block;
  internal bool used;
 }
 static List<Label> Labels(List<MeshFilter> paper){
  var labels=new List<Label>();
  foreach(var f in paper){
   var m=f.sharedMesh;
   if(m.subMeshCount!=1||m.vertexCount%24!=0||m.GetTopology(0)!=MeshTopology.Triangles)continue;
   // Some batches mix closed labels with partly open paper props.
   // Validate the label's own triangles, leaving other islands untouched.
   var count=new int[m.vertexCount/24];
   var mixed=new bool[count.Length];
   var triangles=m.triangles;
   for(int i=0;i<triangles.Length;i+=3){
    int a=triangles[i]/24,b=triangles[i+1]/24,c=triangles[i+2]/24;
    if(a==b&&a==c)count[a]+=3;
    else mixed[a]=mixed[b]=mixed[c]=true;
   }
   var pts=m.vertices;
   for(int j=0;j<pts.Length;j+=24){
    if(mixed[j/24]||count[j/24]!=36)continue;
    var b=BoundsOf(pts,j,24,f.transform.localToWorldMatrix);
    if(Mathf.Abs(b.size.y-.049f)<.001f&&Mathf.Max(b.size.x,b.size.z)<.105f)
     labels.Add(new Label{center=b.center,source=f,block=j/24});
   }
  }
  return labels;
 }
 // The old labels share a mesh with unrelated papers. Remove only the
 // matched 24-vertex islands; do not hide the rest of the batch.
 void RemoveBlocks(MeshFilter f,HashSet<int> blocks){
  var src=f.sharedMesh;
  if(blocks.Count*24==src.vertexCount){f.GetComponent<MeshRenderer>().enabled=false;return;}
  var m=Instantiate(src);
  owned.Add(m);
  m.name=src.name;
  var triangles=src.triangles;
  var kept=new List<int>(triangles.Length);
  for(int i=0;i<triangles.Length;i+=3){
   if(blocks.Contains(triangles[i]/24))continue;
   kept.Add(triangles[i]);kept.Add(triangles[i+1]);kept.Add(triangles[i+2]);
  }
  m.SetTriangles(kept,0);
  f.sharedMesh=m;
 }
 // Shelf posts and the actual deck have different heights. Some old
 // 1.64 m shelves were replaced by 0.93 m tables, others were removed.
 // Sample the rendered faces; the old ballistic volumes can be stale.
 sealed class Support {
  internal MeshFilter filter;
  internal Bounds bounds;
  internal bool table;
  Vector3[] vertices;
  int[] indices;
  internal float Height(Vector3 p){
   if(vertices==null){
    var m=filter.sharedMesh;
    vertices=m.vertices;indices=m.triangles;
    var world=filter.transform.localToWorldMatrix;
    for(int i=0;i<vertices.Length;i++)vertices[i]=world.MultiplyPoint3x4(vertices[i]);
   }
   float best=float.NegativeInfinity;
   for(int i=0;i<indices.Length;i+=3){
    var a=vertices[indices[i]];
    var u=vertices[indices[i+1]]-a;
    var v=vertices[indices[i+2]]-a;
    var d=p-a;
    float det=u.x*v.z-u.z*v.x;
    if(Mathf.Abs(det)<.000001f||Mathf.Abs(u.y)>.006f||Mathf.Abs(v.y)>.006f)continue;
    float s=(d.x*v.z-d.z*v.x)/det;
    float t=(u.x*d.z-u.z*d.x)/det;
    if(s<-.0001f||t<-.0001f||s+t>1.0001f)continue;
    var y=a.y+s*u.y+t*v.y;
    if(y>best&&y<=p.y+.02f&&y>=p.y-(table?.76f:.08f))best=y;
   }
   return best;
  }
  internal float Seat(Vector3 p,Vector3 x,Vector3 z){
   if(Mathf.Abs(p.x-bounds.center.x)>bounds.extents.x ||
      Mathf.Abs(p.z-bounds.center.z)>bounds.extents.z ||
      p.y>bounds.max.y+(table?.76f:.08f)||p.y<bounds.min.y-.02f)return float.NegativeInfinity;
   var y=Height(p);
   if(float.IsNegativeInfinity(y))return y;
   for(int i=0;i<4;i++){
    var at=Height(p+((i&1)==0?x:-x)+((i&2)==0?z:-z));
    if(Mathf.Abs(at-y)>.006f)return float.NegativeInfinity;
   }
   return y;
  }
 }
 sealed class Seats {
  internal int lowered,missing,occupied;
  readonly List<Support> supports=new List<Support>();
  readonly List<Bounds> blocked=new List<Bounds>();
  internal Seats(GameObject root,Transform library){
   foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
    if(!f.sharedMesh)continue;
    var key=f.sharedMesh.name;
    var host=f.transform.parent;
    if(host&&host.name=="pose")host=host.parent;
    var local=host&&host.parent==library;
    bool part=key.EndsWith("|part",StringComparison.Ordinal);
    if(!part&&!local&&!key.StartsWith("37|",StringComparison.Ordinal))continue;
    if(!Visible(f))continue;
    var b=f.GetComponent<MeshRenderer>().bounds;
    var size=b.size;
    if(size.x>2.2f||size.z>2.2f||size.y>2.2f)continue;
    bool table=local&&host.name.EndsWith(" · Table_office_01",StringComparison.Ordinal);
    if(size.y>.7f && Mathf.Max(size.x,size.z)>.7f && Mathf.Min(size.x,size.z)>.18f &&
       f.sharedMesh.subMeshCount>0&&f.sharedMesh.GetTopology(0)==MeshTopology.Triangles)
     supports.Add(new Support{filter=f,bounds=b,table=table});
    else if(size.y>.015f&&size.y<.7f && (local||part))blocked.Add(b);
   }
  }
  internal bool Seat(ref Vector3 foot,Vector3 x,Vector3 z,float height){
   float y=float.NegativeInfinity;
   foreach(var s in supports)y=Mathf.Max(y,s.Seat(foot,x*.67f,z*.67f));
   if(float.IsNegativeInfinity(y)){missing++;return false;}
   var basePoint=new Vector3(foot.x,y,foot.z);
   var extents=new Vector3(Mathf.Abs(x.x)+Mathf.Abs(z.x),height*.5f,Mathf.Abs(x.z)+Mathf.Abs(z.z));
   var box=new Bounds(basePoint+Vector3.up*extents.y,extents*2f);
   box.Expand(-.005f);
   foreach(var obstacle in blocked)if(obstacle.Intersects(box)){occupied++;return false;}
   blocked.Add(box);
   if(foot.y-y>.1f)lowered++;
   foot=basePoint;
   return true;
  }
 }
 int Top(MeshFilter f,List<Label> labels,Carton flat,Seats seats){
  var mesh=f.sharedMesh;
  if(mesh.subMeshCount!=1||mesh.vertexCount%24!=0||mesh.GetIndexCount(0)!=mesh.vertexCount/24*36)return 0;
  var pts=mesh.vertices;
  var batch=new Batch();
  var removed=new HashSet<int>();
  int placed=0;
  for(int j=0;j<pts.Length;j+=24){
   var b=BoundsOf(pts,j,24,Matrix4x4.identity);
   if(b.size.y<.06f||b.size.y>.2f||Mathf.Max(b.size.x,b.size.z)>.5f)continue;
   var world=f.transform.TransformPoint(b.center);
   var label=labels.Find(x=>!x.used && Mathf.Abs(x.center.y-world.y)<.001f &&
      Mathf.Abs((x.center-world).magnitude-.1762f)<.003f);
   if(label==null)continue;
   var front=f.transform.InverseTransformPoint(label.center)-b.center;
   front.y=0f;
   var rot=Quaternion.LookRotation(-front,Vector3.up);
   var size=BoundsOf(pts,j,24,Matrix4x4.Rotate(Quaternion.Inverse(rot))).size;
   // Label points across the deeper dimension. Face the short end out.
   size.x=Mathf.Min(size.x,.29f);
   size.z=Mathf.Min(size.z,.34f);
   size.y=Mathf.Min(size.y,.121f);
   var foot=f.transform.TransformPoint(b.center-Vector3.up*b.extents.y);
   removed.Add(j/24);label.used=true;
   var x=f.transform.TransformVector(rot*Vector3.right*(size.x*.5f));
   var z=f.transform.TransformVector(rot*Vector3.forward*(size.z*.5f));
   if(!seats.Seat(ref foot,x,z,size.y))continue;
   batch.Add(flat,f.transform.InverseTransformPoint(foot),rot*Quaternion.Euler(0,90,0),new Vector3(size.z,size.y,size.x));
   placed++;
  }
  if(removed.Count>0){Place(batch,f);RemoveBlocks(f,removed);}
  return placed;
 }
 // The two broad triangles on the underside of the worktop sit inside
 // the closed cabinet. With two-sided drawing they cap the entire bowl
 // 17 cm above its bottom. Suppress only that hidden internal face on
 // these two scene instances. Preserve the rim, bowl, drain and all UVs.
 bool UncoverBowl(Transform host){
  var f=host.GetComponentsInChildren<MeshFilter>().FirstOrDefault(m=>
    Visible(m)&&m.sharedMesh.name=="Lab_sink_LOD0");
  if(!f)return false;
  var src=f.sharedMesh;
  if(src.vertexCount!=1488||src.subMeshCount!=5)return false;
  var v=src.vertices;
  for(int s=0;s<src.subMeshCount;s++){
   if(src.GetTopology(s)!=MeshTopology.Triangles)continue;
   var tris=src.GetTriangles(s);
   int n=0;
   for(int i=0;i<tris.Length;i+=3){
    var a=v[tris[i]];var b=v[tris[i+1]];var c=v[tris[i+2]];
    if(Mathf.Abs(a.z-.877241f)<.00002f && Mathf.Abs(b.z-.877241f)<.00002f &&
       Mathf.Abs(c.z-.877241f)<.00002f && Mathf.Abs(Vector3.Cross(b-a,c-a).z)>1.3f)continue;
    tris[n++]=tris[i];tris[n++]=tris[i+1];tris[n++]=tris[i+2];
   }
   if(n!=tris.Length-6)continue;
   Array.Resize(ref tris,n);
   var copy=Instantiate(src);
   owned.Add(copy);
   copy.name=src.name;
   copy.SetTriangles(tris,s,false);
   f.sharedMesh=copy;
   return true;
  }
  return false;
 }
 internal static string Install(GameObject root){
  if(root.GetComponent<Wash121>())return "P121 wash already installed";
  var owner=root.AddComponent<Wash121>();
  var library=root.transform.Find("Локальная библиотека EFT");
  if(!library)return "P121 wash no local library";
  int sinks=0,racks=0,cartons=0,upper=0,bowls=0;
  foreach(string id in new[]{"P105_2:03-02","P99_2:03-01"}){
   var host=library.Find(id+" · Lab_sink");
   if(!host||!host.gameObject.activeInHierarchy)continue;
   // Lab_sink_LOD0 has its tap on the negative local Z side after pose
   // normalization. Both placements face into the wall. Keep the footprint.
   host.localRotation*=Quaternion.Euler(0,180,0);
   if(owner.UncoverBowl(host))bowls++;
   sinks++;
  }
  var closed=library.Find("Env48_1141 · Box_closed_02");
  var flat=Carton.Read(closed,false);
  var edge=Carton.Read(closed,true);
  var taped=Carton.Read(library.Find("V19_s:02_0014 · cardboard_box"),false);
  if(flat==null||edge==null||taped==null)return $"P121 wash sinks={sinks} missing carton references";
  var pieces=new Dictionary<string,MeshFilter>(StringComparer.Ordinal);
  var board=new List<MeshFilter>();var paper=new List<MeshFilter>();
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
   var m=f.sharedMesh;if(!m)continue;
   var n=m.name;
   if(n.StartsWith("13_board_",StringComparison.Ordinal)){if(Visible(f))board.Add(f);}
   else if(n.StartsWith("13_paper_",StringComparison.Ordinal)){if(Visible(f))paper.Add(f);}
   else if(n.EndsWith("|ply",StringComparison.Ordinal)||n.EndsWith("|mail",StringComparison.Ordinal)||n.EndsWith("|part",StringComparison.Ordinal))pieces[n]=f;
  }
  foreach(var pair in pieces){
   if(!pair.Key.EndsWith("|ply",StringComparison.Ordinal)||!Visible(pair.Value))continue;
   var key=pair.Key.Substring(0,pair.Key.Length-3);
   if(!pieces.TryGetValue(key+"mail",out var mail)||!pieces.TryGetValue(key+"part",out var iron))continue;
   int count=owner.FillRack(pair.Value,mail,iron,edge,taped);
   if(count>0){racks++;cartons+=count;}
  }
  var labels=Labels(paper);
  var seats=new Seats(root,library);
  foreach(var f in board)upper+=owner.Top(f,labels,flat,seats);
  foreach(var group in labels.Where(x=>x.used).GroupBy(x=>x.source))
   owner.RemoveBlocks(group.Key,new HashSet<int>(group.Select(x=>x.block)));
  return $"P121 wash sinks={sinks} racks={racks} cartons={cartons} upper={upper} labels={labels.Count(l=>l.used)} lowered={seats.lowered} noDeck={seats.missing} occupied={seats.occupied} openBowls={bowls}";
 }
}
