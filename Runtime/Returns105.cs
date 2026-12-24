using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Rendering;

// Each reveal is batched per opening, on the same material as the old frame.
// Combine only static trim. Never parent it to a door leaf or a breakable pane.
internal static class Returns105 {
 static readonly List<Mesh> owned=new List<Mesh>();
 static string[][] Rows(string name){
  using(var s=typeof(Returns105).Assembly.GetManifestResourceStream("Passage."+name))
  using(var r=new StreamReader(s))return r.ReadToEnd().Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Select(l=>l.TrimEnd('\r').Split('\t')).ToArray();
 }
 static float F(string s)=>float.Parse(s,CultureInfo.InvariantCulture);
 // Old shelves have full-height collision. Preserve their existing ballistic
 // component, layer and physics material, but fit the volume to the counter.
 static bool Counter106(MeshFilter part,string[] row){
  var col=part.GetComponent<MeshCollider>();
  if(!col||!col.enabled||col.isTrigger||!part.GetComponent<MeshRenderer>().forceRenderingOff)return false;
  var origin=new Vector3(F(row[1]),F(row[2]),F(row[3]));
  var rot=Quaternion.Euler(0,F(row[4]),0);
  float x=F(row[5])*.5f,z=F(row[6])*.5f,h=F(row[7]);
  var vertices=new Vector3[8];
  for(int i=0;i<8;i++){
   var local=new Vector3((i&1)==0?-x:x,(i&4)==0?0:h,(i&2)==0?-z:z);
   vertices[i]=part.transform.InverseTransformPoint(origin+rot*local);
  }
  var shape=new Mesh{name="Counter106 "+row[0],vertices=vertices,
   triangles=new[]{0,1,3,0,3,2,4,7,5,4,6,7,0,4,5,0,5,1,2,3,7,2,7,6,0,2,6,0,6,4,1,5,7,1,7,3}};
  shape.RecalculateBounds();
  owned.Add(shape);col.sharedMesh=shape;return true;
 }
 public static void Release(){
  foreach(var m in owned)if(m)UnityEngine.Object.Destroy(m);
  owned.Clear();
 }
 public static string Create(GameObject root){
  var moves=Rows("Supports105").ToDictionary(r=>r[0],r=>new Vector3(F(r[1]),0,F(r[2])));
  var counters=Rows("Counters106").ToDictionary(r=>r[0]);
  int shifted=0,frames=0,tops=0;
  var parents=new Dictionary<string,MeshRenderer>();
  Material board=null;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){
   var m=f.sharedMesh;if(!m)continue;
   var k=m.name.Split('|');if(k.Length!=3)continue;
   if(k[2]=="part"&&moves.TryGetValue(k[0],out var delta)){
    f.transform.position+=delta;shifted++;
   }
   if(k[2]=="part"&&counters.TryGetValue(k[0],out var dims)&&Counter106(f,dims))tops++;
   if(k[2]=="ply"&&!board)board=f.GetComponent<MeshRenderer>()?.sharedMaterial;
   if(k[2]=="door"||k[2]=="window")parents[k[0]]=f.GetComponent<MeshRenderer>();
  }
  foreach(var group in Rows("Trim105").GroupBy(r=>r[0])){
   if(!parents.TryGetValue(group.Key,out var old)||!old||!old.sharedMaterial)continue;
   var origin=old.bounds.center;
   foreach(var layer in group.GroupBy(r=>r[1])){
    var vs=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
    foreach(var r in layer){
     var v=new Vector3(F(r[2]),F(r[3]),F(r[4]))-origin;
     var rot=Quaternion.Euler(0,F(r[5]),0);
     var a=F(r[6])*.5f;var b=F(r[7])*.5f;var c=F(r[8])*.5f;
     // Small bevel on each fold catches grazing light without a second decal.
     var fillet=Mathf.Min(.0045f,Mathf.Min(a,c)*.29f);
     var ring=new[]{new Vector3(-a+fillet,0,-c),new Vector3(a-fillet,0,-c),
      new Vector3(a,0,-c+fillet),new Vector3(a,0,c-fillet),
      new Vector3(a-fillet,0,c),new Vector3(-a+fillet,0,c),
      new Vector3(-a,0,c-fillet),new Vector3(-a,0,-c+fillet)};
     var up=Vector3.up*b;
     void Add(Vector3 local,float x,float y){vs.Add(v+rot*local);uv.Add(new Vector2(x,y)+new Vector2(v.x+v.z,v.y));}
     float len=0;
     for(int i=0;i<8;i++){
      var p=ring[i];var q=ring[(i+1)%8];
      float next=len+(q-p).magnitude;
      int k=vs.Count;
      Add(p-up,len,0);Add(p+up,len,b*2);Add(q+up,next,b*2);Add(q-up,next,0);
      ix.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});len=next;
     }
     foreach(int s in new[]{-1,1}){
      int k=vs.Count;
      for(int i=0;i<8;i++){var pt=ring[s<0?i:7-i];Add(pt+s*up,pt.x,pt.z);}
      for(int i=1;i<7;i++)ix.AddRange(new[]{k,k+i,k+i+1});
     }
    }
    var mesh=new Mesh{name="Return105|"+group.Key+"|"+layer.Key};
    mesh.SetVertices(vs);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
    owned.Add(mesh);
    var go=new GameObject(mesh.name){layer=old.gameObject.layer};
    go.transform.SetParent(root.transform,false);go.transform.SetPositionAndRotation(origin,Quaternion.identity);
    go.AddComponent<MeshFilter>().sharedMesh=mesh;
    var rr=go.AddComponent<MeshRenderer>();rr.sharedMaterial=layer.Key=="board"&&board?board:old.sharedMaterial;
    rr.shadowCastingMode=ShadowCastingMode.On;rr.lightProbeUsage=LightProbeUsage.BlendProbes;
   }
   frames++;
  }
  return "Passage105 returns="+frames+" supports="+shifted+" counters="+tops+" meshes="+owned.Count;
 }
}
