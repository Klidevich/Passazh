using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;

// Keep visual geometry separate from imported assets, lightmaps and collision.
internal static class Props121 {
 static readonly List<(MeshFilter filter, Mesh original, Mesh visual)> owned=new List<(MeshFilter,Mesh,Mesh)>();
 public static void Release(){
  foreach(var entry in owned){
   if(entry.filter&&entry.filter.sharedMesh==entry.visual)entry.filter.sharedMesh=entry.original;
   if(entry.visual)UnityEngine.Object.Destroy(entry.visual);
  }
  owned.Clear();
 }
 static void Replace(MeshFilter f,Mesh m){
  m.hideFlags=HideFlags.DontSave;
  owned.Add((f,f.sharedMesh,m));
  f.sharedMesh=m;
 }
 public static string Install(GameObject root){
  Release();
  int roof=0,sets=0,chips=0,piles=0,front=0,bridge=0,errors=0,panel=0,towels=0;
  MeshFilter red=null,stock=null;
  var builder=new Fragments();
  var benches=new Bench121();int tabletop=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
   var m=f.sharedMesh;
   if(!m||!m.isReadable||!f.gameObject.activeInHierarchy)continue;
   string key=m.name;
   if(key=="VAZ_2106_closed_LOD0_s:30-01_84_92")red=f;
   if(key=="VAZ_2106_closed_LOD0")stock=f;
   if(key=="Towel_02_LOD0"){
    try{if(FlatTowel(f,m))towels++;}
    catch(Exception e){if(errors++<3)Debug.LogWarning("Props121 towel "+e);}
    continue;
   }
   if(m.subMeshCount!=1)continue;
   bool fragments=key.EndsWith("|rubble",StringComparison.Ordinal);
   bool chips27=(key.StartsWith("27|",StringComparison.Ordinal)||key.StartsWith("28|",StringComparison.Ordinal)||key.StartsWith("37|",StringComparison.Ordinal))
    &&(key.EndsWith("|dust",StringComparison.Ordinal)||key.EndsWith("|cement",StringComparison.Ordinal)||
       key.EndsWith("|lime",StringComparison.Ordinal)||key.EndsWith("|brick",StringComparison.Ordinal)||
       key.EndsWith("|wood",StringComparison.Ordinal)||key.EndsWith("|cast",StringComparison.Ordinal));
   bool set=key=="Brick_broken_set_01_LOD0"||key=="Brick_broken_set_02_LOD0";
   int part=key=="13_iron_-1_0_-1"?0:key=="13_rust_-1_0_-1"?1:key=="13_green_-1_0_-1"?2:key=="13_zinc_-1_0_-1"?3:-1;
   bool item=m.vertexCount==36&&key.EndsWith("|part",StringComparison.Ordinal);
   if(!set&&!chips27&&!fragments&&part<0&&!item)continue;
   var r=f.GetComponent<MeshRenderer>();
   if(!r||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   try{
    if(item){
     Mesh detailed=benches.Create(m,f,r);
     if(detailed){Replace(f,detailed);tabletop++;}
     continue;
    }
    if(part>=0){
     if(builder.Panel(f,m,part))panel++;
     continue;
    }
    if(set){
     if(f.transform.parent&&f.transform.parent.parent&&f.transform.parent.parent.name.StartsWith("Focus78_2:Г2_77 ",StringComparison.Ordinal)){
      Roughen(f,m);sets++;
     }
     continue;
    }
    int changed=builder.Rebuild(f,m,fragments);
    if(fragments)piles+=changed;else chips+=changed;
    if(key.Contains("|s:01|"))front+=changed;
    if(key.Contains("|2:Г2|"))bridge+=changed;
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Props121 "+key+" "+e);}
  }
  if(red&&stock){
   try{roof=Roof(red,stock);}
   catch(Exception e){errors++;Debug.LogWarning("Props121 roof "+e);}
  }
  return $"Props121 roof={roof} chips={chips} rubble={piles} s:01={front} 2:Г2={bridge} brickSets={sets} panel={panel}/4 towels={towels} tabletop={tabletop} meshes={owned.Count} errors={errors}";
 }

 // The donor was propped at 15 degrees. Only flatten copies laid directly on
 // floors. Do not disturb dressing on shelves, counters or other folded items.
 static bool FlatTowel(MeshFilter f,Mesh src){
  var child=f.transform;var pose=child.parent;
  if(!pose||pose.name!="pose"||pose.childCount!=1||!pose.parent||
     !pose.parent.name.EndsWith(" · Towel_02",StringComparison.Ordinal))return false;
  var host=pose.parent;float level=host.position.y;
  float floor=level< -1.3f?-2.6f:level<2f?0:level<6f?4.2f:8.9f;
  if(Mathf.Abs(level-floor)>.007f)return false;
  V up=pose.localRotation*(child.localRotation*V.forward);
  if(Mathf.Abs(up.y-.965926f)>.002f)return false;
  Quaternion rotation=Quaternion.FromToRotation(up,V.up)*pose.localRotation;
  var matrix=Matrix4x4.TRS(V.zero,rotation,pose.localScale)*
             Matrix4x4.TRS(child.localPosition,child.localRotation,child.localScale);
  V min=V.one*float.MaxValue,max=V.one*float.MinValue;
  foreach(V a in src.vertices){
   V b=matrix.MultiplyPoint3x4(a);min=V.Min(min,b);max=V.Max(max,b);
  }
  if(max.y-min.y>.10f||max.y-min.y<.06f)return false;
  pose.localRotation=rotation;
  pose.localPosition=new V(-(min.x+max.x)*.5f,-min.y+(floor-level-.001f)/host.localScale.y,-(min.z+max.z)*.5f);
  return true;
 }

 // The thin headliner and the outer skin have different triangulations. Two
 // short, deep dents moved the skin through the lining. Start both layers from
 // the car's undeformed upper shell, then rake the entire rear roof together.
 static int Roof(MeshFilter target,MeshFilter original){
  var src=target.sharedMesh;
  if(src.vertexCount!=original.sharedMesh.vertexCount)return 0;
  var frame=target.transform.parent.parent;
  var to=frame.worldToLocalMatrix*target.transform.localToWorldMatrix;var from=to.inverse;
  V[] rest=original.sharedMesh.vertices,v=src.vertices,n=src.normals;
  var displacement=new V(.022f,-.076f,.013f);
  int changed=0;
  for(int i=0;i<v.Length;i++){
   V p=to.MultiplyPoint3x4(rest[i]);
   if(p.y<.92f)continue;
   float t=Mathf.Clamp01((p.y-.86f)/.22f);
   float h=Mathf.Clamp01((p.y-.95f)/.38f);
   float x=Mathf.Clamp((.84f-p.x)*.55f,.08f,1f),z=Mathf.Clamp(.66f-.55f*p.z,.12f,1f);
   float b=h*h*(3-2*h);
   V dent=p+displacement*(x*z*b);
   v[i]=V.Lerp(v[i],from.MultiplyPoint3x4(dent),t*t*(3-2*t));
   // Inverse transpose of the rank-one change in the position gradient.
   V grad=new V(x>.08f&&x<1?-.55f*z*b:0,x*z*6*h*(1-h)/.38f,z>.12f&&z<1?-.55f*x*b:0);
   V normal=from.transpose.MultiplyVector(n[i]);
   normal-=grad*(V.Dot(displacement,normal)/(1+V.Dot(displacement,grad)));
   n[i]=to.transpose.MultiplyVector(normal).normalized;
   changed++;
  }
  if(changed>0){
   var copy=UnityEngine.Object.Instantiate(src);copy.name=src.name;
   copy.vertices=v;copy.normals=n;copy.RecalculateTangents();copy.RecalculateBounds();
   Replace(target,copy);
  }
  return changed;
 }

 // The small group at the bridge is already the full-detail brick model.
 // Retain its UV islands and material. Fracture the broad flat edges without
 // introducing cracks at split UV vertices or moving the feet off the floor.
 static void Roughen(MeshFilter f,Mesh m){
  var v=new List<V>(m.vertices);var uv=new List<Vector2>(m.uv);
  var indices=new List<int>();var edges=new Dictionary<(int,int),int>();
  var src=m.triangles;
  int Mid(int a,int b){
   var key=a<b?(a,b):(b,a);
   if(edges.TryGetValue(key,out var j))return j;
   j=v.Count;edges.Add(key,j);v.Add((v[a]+v[b])*.5f);uv.Add((uv[a]+uv[b])*.5f);return j;
  }
  void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
  for(int i=0;i<src.Length;i+=3){
   int a=src[i],b=src[i+1],c=src[i+2];
   int ab=Mid(a,b),ac=Mid(a,c),bc=Mid(b,c);
   Tri(a,ab,ac);Tri(b,bc,ab);Tri(c,ac,bc);Tri(ab,bc,ac);
  }
  var world=f.transform.localToWorldMatrix;var local=world.inverse;
  for(int i=0;i<v.Count;i++){
   V p=world.MultiplyPoint3x4(v[i]);
   float s=Mathf.Clamp01((p.y-4.204f)*65f);
   V d=new V(Mathf.Sin(p.z*147+p.x*69),Mathf.Cos(p.z*176-p.x*75),Mathf.Sin(p.x*128+p.y*86));
   v[i]+=local.MultiplyVector(d*(.0038f*s));
  }
  var result=new Mesh{name=m.name};
  result.SetVertices(v);result.SetUVs(0,uv);result.SetTriangles(indices,0);
  result.RecalculateNormals();result.RecalculateTangents();result.RecalculateBounds();
  Replace(f,result);
 }

 sealed class Fragments {
  readonly List<V> pos=new List<V>();
  readonly List<Color32> colour=new List<Color32>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<int> indices=new List<int>();
  readonly V[] lower=new V[9],rim=new V[9],upper=new V[9];
  // Split timber has two fracture tips and a long grain. A brick keeps a
  // pair of moulded edges even where the opposite corner has sheared off.
  static readonly Vector2[] Splinter={
   new Vector2(1,-.43f),new Vector2(.48f,0),new Vector2(.95f,.31f),new Vector2(-.42f,.54f),
   new Vector2(-1,.36f),new Vector2(-.64f,.04f),new Vector2(-.92f,-.41f),new Vector2(-.25f,-.52f)
  };
  static readonly Vector2[] Brick={
   new Vector2(.22f,-1),new Vector2(.99f,-.24f),new Vector2(.94f,.78f),new Vector2(.74f,.98f),
   new Vector2(-.81f,.99f),new Vector2(-1,.42f),new Vector2(-1,-.78f),new Vector2(-.88f,-1)
  };
  bool wood,masonry;
  uint seed;
  float Unit(){
   unchecked{seed=1664525u*seed+1013904223u;}
   return (seed>>8)*(1f/16777216f);
  }
  void Point(V p,Vector2 t,Color32 tint){pos.Add(p);uv.Add(t);colour.Add(tint);}
  void Tri(int i,int j,int k){indices.Add(i);indices.Add(j);indices.Add(k);}
  static Color32 Tint(Color c,float level){c.r*=level;c.g*=level;c.b*=level;return c;}
  void Side(V a,V b,V c,V d,float u,Color32 tint){
   int i=pos.Count;
   float x=u+(a-d).magnitude*1.52f,h=(b-a).magnitude*1.52f;
   Point(a,new Vector2(u,0),tint);Point(b,new Vector2(u,h),tint);
   Point(c,new Vector2(x,h),tint);Point(d,new Vector2(x,0),tint);
   Tri(i,i+1,i+2);Tri(i,i+2,i+3);
  }
  void Piece(V basePoint,V x,V y,V z,Color color){
   // Authoring retains the footprint, tilt and colour of every fragment.
   // Split long edges into irregular fracture faces, with a second chipped
   // bevel for pieces large enough for it to be visible.
   float extent=Mathf.Max(x.magnitude,z.magnitude);
   bool bevel=extent>=.043f;
   int count=(bevel?7:5)+(int)(Unit()*2f);
   float phase=Unit()*6.283185f,startU=Unit(),startV=Unit();
   var profile=wood ? Splinter : (masonry||phase<1.6f ? Brick : null);
   if(profile!=null){
    count=profile.Length;
    if(x.sqrMagnitude<z.sqrMagnitude)(x,z)=(z,-x);
    if(startU>.5f){x=-x;z=-z;}
    if(wood)y*=.72f;
   }
   V axis=x.normalized,across=z.normalized;
   for(int i=0;i<count;i++){
    float angle=phase+(i+Unit()*.48f)*(6.283185f/count);
    float ca=Mathf.Cos(angle),sa=Mathf.Sin(angle);
    float width=(.77f+.21f*Unit())/Mathf.Pow(ca*ca*ca*ca+sa*sa*sa*sa,.25f);
    V edge=profile==null?(x*ca+z*sa)*width:
     (x*profile[i].x+z*profile[i].y)*(.85f+.15f*Unit());
    lower[i]=basePoint+edge;
    rim[i]=basePoint+edge*(.86f+.17f*Unit())+y*(.44f+.32f*Unit());
    float taper=profile==null ? .55f+.30f*Unit() : .78f+.16f*Unit();
    upper[i]=basePoint+edge*taper+y*(.73f+.26f*Unit());
   }
   int cap=pos.Count;
   Point(basePoint+y*.96f,new Vector2(startU,startV),Tint(color,1.02f));
   for(int i=0;i<count;i++){
    V p=upper[i]-basePoint;
    Point(upper[i],new Vector2(startU+1.52f*V.Dot(axis,p),startV+1.52f*V.Dot(across,p)),Tint(color,.91f+.10f*Unit()));
   }
   int bottom=pos.Count;
   Point(basePoint,Vector2.zero,Tint(color,.76f));
   for(int i=0;i<count;i++){
    V p=lower[i]-basePoint;
    Point(lower[i],new Vector2(V.Dot(axis,p),V.Dot(across,p)),Tint(color,.76f));
   }
   for(int i=0;i<count;i++){
    int j=(i+1)%count;
    Tri(bottom,bottom+1+i,bottom+1+j);
    Tri(cap,cap+1+j,cap+1+i);
    float u=Unit();
    if(bevel)Side(lower[i],rim[i],rim[j],lower[j],u,Tint(color,.73f+.18f*Unit()));
    var side=bevel?rim:lower;
    Side(side[i],upper[i],upper[j],side[j],u,Tint(color,.85f+.16f*Unit()));
   }
  }

  // The three former seven-sided stubs are in separate batches, each shared
  // with other rooms. Replace only this control box and leave the vent intact.
  public bool Panel(MeshFilter f,Mesh src,int part){
   V[] v=src.vertices;Color32[] tint=src.colors32;Vector2[] tex=src.uv;
   if(v.Length!=tint.Length||tex.Length!=v.Length)return false;
   var map=new int[v.Length];
   var world=f.transform.localToWorldMatrix;var local=world.inverse;
   var center=new V(-19.75f,-1.677f,16.961f);
   var select=new Bounds(center,new V(.37f,.2f,.15f));
   pos.Clear();uv.Clear();colour.Clear();indices.Clear();
   int removed=0;
   for(int i=0;i<v.Length;i++){
    if(select.Contains(world.MultiplyPoint3x4(v[i]))){map[i]=-1;removed++;continue;}
    map[i]=pos.Count;Point(v[i],tex[i],tint[i]);
   }
   if(removed!=(part==0?24:84))return false;
   var old=src.triangles;
   for(int i=0;i<old.Length;i+=3){
    int a=map[old[i]],b=map[old[i+1]],c=map[old[i+2]];
    if(a<0&&b<0&&c<0)continue;
    if(a<0||b<0||c<0)return false;
    Tri(a,b,c);
   }
   // Source plate was 249–254 mm ahead of the actual fan shell. Bolt the
   // switch box on short spacers at the shell plane (z ≈ 17.24 m).
   var plate=new V(-19.75f,-1.677f,17.139f);
   void Lathe(float x,float y,float halfX,float halfY,Color paint,params (float depth,float radius,float shade)[] rings){
    const int n=24;
    int start=pos.Count;
    var origin=plate+new V(x,y,0);
    for(int k=0;k<rings.Length;k++){
     var (depth,radius,shade)=rings[k];
     for(int i=0;i<n;i++){
      int corner=i/6;
      float phi=(halfX>0?corner+(i%6)/5f:i/6f)*Mathf.PI*.5f;
      float dx=(corner==0||corner==3?halfX:-halfX)+radius*Mathf.Cos(phi);
      float dy=(corner<2?halfY:-halfY)+radius*Mathf.Sin(phi);
      Point(local.MultiplyPoint3x4(origin+new V(dx,dy,depth)),new Vector2(.53f+(x+dx)*1.8f+depth,.44f+(y+dy)*1.8f+depth),Tint(paint,shade));
      if(k==0)continue;
      int a=start+(k-1)*n+i,b=start+(k-1)*n+(i+1)%n;
      Tri(a,a+n,b+n);Tri(a,b+n,b);
     }
    }
    int head=pos.Count;
    var last=rings[rings.Length-1];
    Point(local.MultiplyPoint3x4(origin+V.forward*last.depth),new Vector2(.53f+x*1.8f+last.depth,.44f+y*1.8f+last.depth),Tint(paint,last.shade));
    for(int i=0;i<n;i++)Tri(head,head-n+(i+1)%n,head-n+i);
   }
   if(part==0){
    var metal=new Color(.74f,.79f,.76f);
    Lathe(0,0,.159f,.073f,metal,(.072f,.016f,.64f),(.019f,.016f,.73f),(.017f,.014f,.43f),(.014f,.014f,.37f),(.012f,.02f,1f),(.005f,.02f,1f),(0,.015f,1.12f),(-.0002f,.012f,1f));
    for(int i=0;i<3;i++){
     float x=(i-1)*.104f;
     Lathe(x,0,0,0,Color.white,(.001f,.033f,.27f),(-.003f,.033f,.39f),(-.004f,.03f,.42f),(-.005f,.03f,.83f),(-.016f,.028f,.98f),(-.017f,.026f,1f),(-.017f,.022f,.39f),(-.012f,.021f,.23f));
    }
    for(int k=0;k<4;k++){
     float x=(k<2?-1:1)*.143f,y=(k%2==0?1:-1)*.06f;
     Lathe(x,y,0,0,metal,(.129f,.015f,.51f),(.097f,.015f,.59f),(.094f,.011f,.57f),(.069f,.011f,.68f));
     Lathe(x,y,0,0,Color.white,(0,.008f,.42f),(-.002f,.008f,.68f),(-.004f,.006f,1f),(-.004f,.003f,.95f),(-.002f,.002f,.21f));
    }
   }else{
    Color paint=part==1?new Color(.97f,.46f,.34f):part==2?new Color(.42f,.80f,.58f):new Color(.63f,.57f,.43f);
    float h=part==1?-.033f:part==2?-.023f:-.018f;
    Lathe((part-2)*.104f,0,0,0,paint,(-.011f,.019f,.65f),(h+.004f,.019f,.81f),(h+.001f,.017f,1.12f),(h,.014f,.99f),(h+.001f,.008f,.94f));
   }
   var result=new Mesh{name=src.name};
   result.SetVertices(pos);result.SetColors(colour);result.SetUVs(0,uv);result.SetTriangles(indices,0);
   result.RecalculateNormals();result.RecalculateTangents();result.RecalculateBounds();
   Replace(f,result);
   return true;
  }
  static bool Near(V a,V b)=>(a-b).sqrMagnitude<.000000004f;
  static bool ReadChip(V[] v,int i,out V p,out V x,out V y,out V z){
   // Match the exact six quads of Faces27.Shape("chip"). A rectangular
   // post, door, board or wall never passes the tapered top test.
   p=v[i];x=y=z=V.zero;
   if(i+23>=v.Length||!Near(v[i],v[i+8])||!Near(v[i+1],v[i+11])||!Near(v[i+4],v[i+9]))return false;
   x=(v[i+1]-p)*.5f;z=(v[i+3]-p)*.5f;
   if(!Near(v[i+2],p+2*(x+z)))return false;
   y=v[i+4]-p-.59f*x;
   p+=x+z;
   return y.y>.001f&&Near(v[i+6],p+.41f*x+y+.41f*z)&&Near(v[i+5],p-x+.705f*y+z);
  }
  static bool ReadPile(V[] v,int i,out V p,out V x,out V y,out V z){
   V a=v[i+6];x=(v[i+10]-a)*.5f;z=(v[i+8]-a)*.5f;
   y=V.up*(v[i].y-a.y);
   p=a+x+z;
   return y.y>.001f&&Near(v[i+7],p+x+z)&&Near(v[i+6],v[i+9])&&Near(v[i],v[i+3]);
  }
  public int Rebuild(MeshFilter f,Mesh src,bool pile){
   var v=src.vertices;var c=src.colors32;var tex=src.uv;var idx=src.triangles;
   if(v.Length!=c.Length||v.Length!=tex.Length)return 0;
   if(pile?v.Length%36!=0||idx.Length!=v.Length:v.Length%4!=0||idx.Length!=v.Length/4*6)return 0;
   pos.Clear();uv.Clear();colour.Clear();indices.Clear();
   int changed=0,skip=pile?36:24;
   seed=17;unchecked{foreach(char a in src.name)seed=seed*31+a;}
   wood=src.name.EndsWith("|wood",StringComparison.Ordinal);
   masonry=src.name.EndsWith("|brick",StringComparison.Ordinal);
   for(int i=0;i<v.Length;){
    V p,x,y,z;
    bool ok=pile?ReadPile(v,i,out p,out x,out y,out z):ReadChip(v,i,out p,out x,out y,out z);
    if(ok&&x.sqrMagnitude>1e-6f&&z.sqrMagnitude>1e-6f){
     if(V.Dot(V.Cross(z,x),y)<0)(x,z)=(z,x);
     Piece(p,x,y,z,c[i]);changed++;i+=skip;
     continue;
    }
    int begin=pile?i:i/4*6,group=pile?36:4;
    int offset=pos.Count-i;
    for(int k=begin;k<begin+(pile?36:6);k++){
     if(idx[k]<i||idx[k]>=i+group)return 0;
     indices.Add(idx[k]+offset);
    }
    for(int k=i;k<i+group;k++)Point(v[k],tex[k],c[k]);
    i+=group;
   }
   if(changed==0)return 0;
   var result=new Mesh{name=src.name,indexFormat=pos.Count>=65535?IndexFormat.UInt32:IndexFormat.UInt16};
   result.SetVertices(pos);result.SetColors(colour);result.SetUVs(0,uv);result.SetTriangles(indices,0);
   result.RecalculateNormals();result.RecalculateTangents();result.RecalculateBounds();
   Replace(f,result);
   return changed;
  }
 }
}
