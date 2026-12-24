using System;
using System.Collections.Generic;
using UnityEngine;

// Two perpendicular elevations in the delivery yard and two small remnants
// of the same exposed masonry on the south curve. The exterior finish and
// the interior wall are separate surfaces, 103 mm apart. Only the render mesh
// of the finish is recessed. Keep the original colliders and window cuts.
internal sealed class YardBrick123 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}

 // Work on a common lattice across room boundaries. U runs along the wall,
 // V upwards. Sample the footprint of the individual brick faces, including
 // the short courses of 47 under the larger missing plaster patches of 48.
 sealed class Bed {
  public readonly int along,normal;
  public readonly float plane;
  public readonly bool curved;
  readonly float start;
  public readonly Dictionary<string,MeshFilter> pieces=new Dictionary<string,MeshFilter>();
  const int N=16,H=150;
  readonly int width;
  readonly float[,] cut;
  public int surfaces,bricks;
  public Bed(bool loading,bool curved=false){
   this.curved=curved;
   along=loading?0:2; normal=2-along;
   plane=curved?42f:loading?18f:-7f; start=curved?-34f:loading?-8f:17f;
   width=(curved?16:loading?11:21)*N;
   cut=new float[width+1,H+1];
  }
  public float Offset(Vector3 w)=>curved?new Vector2(w.x+15f,w.z-5f).magnitude-plane:w[normal]-plane;
  public Vector3 Shift(Vector3 w,float dz){
   if(curved)return w+new Vector3(w.x+15f,0f,w.z-5f).normalized*dz;
   w[normal]+=dz;return w;
  }
  public Vector2 Grid(Vector3 w)=>new Vector2((w[along]-start)*N,w.y*N);
  public void Spall(float cx,float cy,float rx,float ry){
   for(int x=0;x<=width;x++)for(int y=0;y<=H;y++){
    float u=(start+(float)x/N-cx)/rx,v=((float)y/N-cy)/ry;
    float r=Mathf.Sqrt(u*u+v*v);
    if(r>1.21f)continue;
    float chip=.053f*Mathf.Sin(3.2f*x+1.62f*y)+.06f*Mathf.Sin(1.7f*x-2.4f*y);
    cut[x,y]=Mathf.Max(cut[x,y],Mathf.SmoothStep(0f,1f,(1.08f+chip-r)*4.5f));
   }
  }
  public void Stamp(MeshFilter f,bool primary){
   var m=f.sharedMesh;
   var p=m.vertices;var t=m.GetTriangles(0);
   var mat=f.transform.localToWorldMatrix;
   for(int i=0;i<p.Length;i++)p[i]=mat.MultiplyPoint3x4(p[i]);
   for(int j=0;j<t.Length;j+=3){
    Vector3 a=p[t[j]],b=p[t[j+1]],c=p[t[j+2]];
    if(Mathf.Min(Offset(a),Mathf.Min(Offset(b),Offset(c)))<(primary?.075f:.018f))continue;
    Vector2 l=Vector2.Min(Grid(a),Vector2.Min(Grid(b),Grid(c)));
    Vector2 h=Vector2.Max(Grid(a),Vector2.Max(Grid(b),Grid(c)));
    if(h.x-l.x<.34f||h.y-l.y<.2f)continue;
    bricks++;
    // Close the narrow joints under the mortar. Vary only the chipped
    // perimeter of the render, without adding detail to the painted wall.
    for(int y=Mathf.Max(0,Mathf.FloorToInt(l.y)-1);y<=Mathf.Min(H,Mathf.CeilToInt(h.y)+1);y++)
    for(int x=Mathf.Max(0,Mathf.FloorToInt(l.x)-1);x<=Mathf.Min(width,Mathf.CeilToInt(h.x)+1);x++){
     float outside=Mathf.Max(Mathf.Max(l.x-x,x-h.x),Mathf.Max(l.y-y,y-h.y));
     float chip=.27f*Mathf.Sin(3.2f*x+1.62f*y)+.19f*Mathf.Sin(1.7f*x-2.4f*y);
     cut[x,y]=Mathf.Max(cut[x,y],Mathf.SmoothStep(0f,1f,(1.17f+chip-outside)*.89f));
    }
   }
  }
  public float Depth(Vector2 uv){
   if(uv.x<0||uv.x>width||uv.y<0||uv.y>H)return 0;
   int x=Mathf.Clamp(Mathf.FloorToInt(uv.x),0,width-1);
   int y=Mathf.Clamp(Mathf.FloorToInt(uv.y),0,H-1);
   return Mathf.Lerp(Mathf.Lerp(cut[x,y],cut[x+1,y],uv.x-x),
                     Mathf.Lerp(cut[x,y+1],cut[x+1,y+1],uv.x-x),uv.y-y);
  }
  public bool Active(int x,int y){
   return x>=0&&x<width&&y>=0&&y<H&&
     (cut[x,y]>0||cut[x+1,y]>0||cut[x,y+1]>0||cut[x+1,y+1]>0);
  }
 }

 // Clip each existing skin triangle to the lattice. This retains doorways,
 // cutouts and the interpolated texture coordinates of the authored mesh.
 struct Vertex {
  public Vector3 world;
  public Vector2 grid,uv,light;
  public Color tint;
  public static Vertex Between(Vertex a,Vertex b,float t){
   return new Vertex{world=Vector3.Lerp(a.world,b.world,t),grid=Vector2.Lerp(a.grid,b.grid,t),
    uv=Vector2.Lerp(a.uv,b.uv,t),light=Vector2.Lerp(a.light,b.light,t),tint=Color.Lerp(a.tint,b.tint,t)};
  }
 }
 static int Clip(Vertex[] src,int count,Vertex[] dst,int axis,float edge,bool upper){
  if(count==0)return 0;
  int n=0;
  var a=src[count-1];
  float da=a.grid[axis]-edge;
  for(int i=0;i<count;i++){
   var b=src[i];float db=b.grid[axis]-edge;
   if((da<0f&&db>0f)||(da>0f&&db<0f)){
    var v=Vertex.Between(a,b,da/(da-db));
    v.grid[axis]=edge;dst[n++]=v;
   }
   if(upper?db<=0f:db>=0f)dst[n++]=b;
   a=b;da=db;
  }
  return n;
 }
 Mesh Recess(MeshFilter f,Bed bed){
  var src=f.sharedMesh;var pos=src.vertices;var tex=src.uv;var light=src.uv2;var tint=src.colors;
  if(tex.Length!=pos.Length)return null;
  var faces=src.GetTriangles(0);
  var tr=f.transform.localToWorldMatrix;var inv=f.transform.worldToLocalMatrix;
  var vertices=new List<Vector3>();var uv=new List<Vector2>();var uv2=new List<Vector2>();
  var colours=new List<Color>();var indices=new List<int>();
  int recessed=0;
  void Emit(Vertex[] pts,int n,bool outer){
   if(n<3)return;
   int first=vertices.Count;
   for(int k=0;k<n;k++){
    var q=pts[k];
    float loss=outer?bed.Depth(q.grid):0f;
    if(loss>0){
     // Keep a continuous mortar backing even between the separated bricks.
     q.world=bed.Shift(q.world,-.038f*loss);
     float shade=1f-.22f*loss;
     q.tint.r*=shade;q.tint.g*=shade;q.tint.b*=shade;
     recessed++;
    }
    vertices.Add(inv.MultiplyPoint3x4(q.world));uv.Add(q.uv);colours.Add(q.tint);
    if(light.Length==pos.Length)uv2.Add(q.light);
   }
   for(int k=2;k<n;k++){
    if(Vector3.Cross(vertices[first+k-1]-vertices[first],vertices[first+k]-vertices[first]).sqrMagnitude<1e-16f)continue;
    indices.Add(first);indices.Add(first+k-1);indices.Add(first+k);
   }
  }
  var tri=new Vertex[3];var tmp=new Vertex[12];var row=new Vertex[12];var part=new Vertex[12];
  for(int j=0;j<faces.Length;j+=3){
   bool outer=true;float low=10000,high=-10000;
   for(int k=0;k<3;k++){
    int i=faces[j+k];
    var w=tr.MultiplyPoint3x4(pos[i]);
    var g=bed.Grid(w);
    tri[k]=new Vertex{world=w,grid=g,uv=tex[i],light=light.Length==pos.Length?light[i]:Vector2.zero,
                     tint=tint.Length==pos.Length?tint[i]:Color.white};
    if(Mathf.Abs(bed.Offset(w))>(bed.curved?.04f:.003f))outer=false;
    low=Mathf.Min(low,g.y);high=Mathf.Max(high,g.y);
   }
   if(bed.curved&&(low>6.6f*16||tri[0].world.z> -31||tri[1].world.z> -31||tri[2].world.z> -31))outer=false;
   if(!outer){Emit(tri,3,false);continue;}
   for(int y=Mathf.FloorToInt(low);y<Mathf.CeilToInt(high);y++){
    int n=Clip(tri,3,tmp,1,y,false);
    n=Clip(tmp,n,row,1,y+1,true);
    if(n<3)continue;
    float left=row[0].grid.x,right=left;
    for(int k=1;k<n;k++){left=Mathf.Min(left,row[k].grid.x);right=Mathf.Max(right,row[k].grid.x);}
    int end=Mathf.CeilToInt(right);
    for(int x=Mathf.FloorToInt(left);x<end;){
     int last=x+1;
     if(!bed.Active(x,y))while(last<end&&!bed.Active(last,y))last++;
     int m=Clip(row,n,tmp,0,x,false);
     m=Clip(tmp,m,part,0,last,true);
     Emit(part,m,true);x=last;
    }
   }
  }
  if(recessed==0||indices.Count==0)return null;
  var mesh=new Mesh{name=src.name};
  owned.Add(mesh);
  if(vertices.Count>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
  mesh.SetVertices(vertices);mesh.SetColors(colours);mesh.SetUVs(0,uv);
  if(uv2.Count>0)mesh.SetUVs(1,uv2);
  mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
  return mesh;
 }

 int Fit(Bed bed){
  int changed=0;
  foreach(var pair in bed.pieces){
   string key=pair.Key;
   var f=pair.Value;
   bool brick=key.EndsWith("|brick",StringComparison.Ordinal);
   bool primary=key.StartsWith("48|",StringComparison.Ordinal);
   bool crack=key.EndsWith("|rubber",StringComparison.Ordinal)||key.EndsWith("|iron",StringComparison.Ordinal);
   var src=f.sharedMesh;var p=src.vertices;
   var tr=f.transform.localToWorldMatrix;var inv=f.transform.worldToLocalMatrix;
   for(int i=0;i<p.Length;i++){
    var w=tr.MultiplyPoint3x4(p[i]);
    float original=bed.Offset(w),z=original;
    float cut=bed.Depth(bed.Grid(w));
    // 48 has 124-148 mm deep individual units. Sink the back into
    // the joint bed, leave the clay 6-24 mm behind intact plaster.
    // 47 is the shallower underlying course visible through lost pieces.
    if(brick)z=primary?z*.20f-.042f:z*.31f-.043f;
    else if(crack)z=.0008f+.054f*z-.024f*cut;
    else z=.15f*z-.013f-.012f*cut;
    w=bed.Shift(w,z-original);
    p[i]=inv.MultiplyPoint3x4(w);
   }
   var copy=Instantiate(src);owned.Add(copy);
   copy.name=src.name;copy.vertices=p;
   copy.RecalculateNormals();copy.RecalculateTangents();copy.RecalculateBounds();
   f.sharedMesh=copy;
   if(brick){
    var r=f.GetComponent<MeshRenderer>();var b=new MaterialPropertyBlock();
    r.GetPropertyBlock(b);
    b.SetFloat("_Role28",-1f);b.SetFloat("_Wear28",.4f);
    r.SetPropertyBlock(b);
   }
   changed++;
  }
  return changed;
 }
 static bool Side(string key){
  switch(key){
   case "48|trucks-0":case "48|trucks-1":case "48|trucks-2":
   case "63|edge-trucks-0":case "63|edge-trucks-2":case "73|failure-dock":
   case "47|break-1:07":case "47|break-1:08":case "47|break-1:09":
   case "47|break-2:07":case "47|break-2:08":case "47|break-2:09":return true;
   default:return false;
  }
 }
 internal static string Install(GameObject root){
  if(root.GetComponent<YardBrick123>())return "P123 yard already fitted";
  var owner=root.AddComponent<YardBrick123>();
  var front=new Bed(true);var side=new Bed(false);var curve=new Bed(true,true);
  curve.Spall(-32.62f,5.15f,.51f,.82f);
  curve.Spall(-25.45f,5.16f,.245f,.73f);
  var skins=new Dictionary<MeshFilter,Bed>();
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   var m=f.sharedMesh;if(!m)continue;
   string key=m.name;int split=key.LastIndexOf('|');
   if(split<0)continue;
   string kind=key.Substring(split+1);
   bool skin=kind=="skin";
   string group=key.Substring(0,split);
   Bed bed;
   if(skin){
    switch(group){
     case "1:12|1:12":case "2:12|2:12":bed=front;break;
     case "1:33|1:33":case "1:34|1:34":case "2:35|2:35":case "2:36|2:36":bed=curve;break;
     case "1:07|1:07":case "2:07|2:07":case "1:08|1:08":
     case "2:08|2:08":case "1:09|1:09":case "2:09|2:09":bed=side;break;
     default:continue;
    }
   }else{
    if(kind!="brick"&&kind!="cement"&&kind!="rubber"&&
       !(kind=="iron"&&group.StartsWith("47|break-",StringComparison.Ordinal)))continue;
    if(group=="48|loading"||group=="73|failure-pier")bed=front;
    else if(group=="48|arch-3"||group=="48|arch-5")bed=curve;
    else if(Side(group))bed=side;
    else continue;
   }
   if(!m.isReadable||m.subMeshCount!=1||!f.TryGetComponent<MeshRenderer>(out var r)||
      !r.enabled||r.isPartOfStaticBatch||!r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Faceted")continue;
   if(skin)skins.Add(f,bed);
   else if(!f.GetComponent<Collider>()){
    bed.pieces[key]=f;
    if(kind=="brick")bed.Stamp(f,group.StartsWith("48|",StringComparison.Ordinal));
   }
  }
  int triangles=0;
  foreach(var item in skins){
   var mesh=owner.Recess(item.Key,item.Value);
   if(!mesh)continue;
   item.Key.sharedMesh=mesh;
   item.Value.surfaces++;triangles+=(int)mesh.GetIndexCount(0)/3;
  }
  int a=front.surfaces>0?owner.Fit(front):0;
  int b=side.surfaces>0?owner.Fit(side):0;
  int c=curve.surfaces>0?owner.Fit(curve):0;
  return $"P123 yard front={front.surfaces}/{a} side={side.surfaces}/{b} curve={curve.surfaces}/{c} stamps={front.bricks}/{side.bricks}/{curve.bricks} skinTris={triangles}";
 }
}
