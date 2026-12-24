using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Run after local model attachment but before modifying or batching the old
// construction meshes. Never edit a borrowed mesh, material or texture in place.
internal sealed partial class Models126 : MonoBehaviour {
 readonly List<UnityEngine.Object> owned=new List<UnityEngine.Object>();
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
 internal T Own<T>(T o) where T:UnityEngine.Object {o.hideFlags=HideFlags.DontSave;owned.Add(o);return o;}
 readonly struct Mount {
  internal readonly string key;
  internal readonly Quaternion rotation;
  internal readonly V point;
  internal readonly bool keep;
  internal Mount(string id,float x,float y,float z,float yaw,bool keep){
   key=id;point=new V(x,y,z);rotation=Quaternion.Euler(0,yaw,0);this.keep=keep;
  }
 }
 static bool Active(MeshFilter f){
  return f && f.sharedMesh && f.sharedMesh.subMeshCount==1 &&
   f.TryGetComponent<MeshRenderer>(out var r)&&r.enabled&&!r.forceRenderingOff&&!r.isPartOfStaticBatch;
 }
 static readonly HashSet<string> wayfinding=new HashSet<string>{
  "s:02-01","s:06-01","s:07-01","1:33-11","1:26-01","2:Г2-05",
  "b:01-03","b:31-01","b:37-05","1:01-02","1:01-03","1:11-02",
  "1:21-01","1:21-02","1:24-05","2:01-01","2:21-01","2:26-01","2:26-02"
 };
 static readonly Dictionary<string,float> panels=new Dictionary<string,float>{
  {"b:02-01",90},{"b:05-05",0},{"b:07-05",0},{"b:19-05",90},{"b:23-06",180},
  {"b:29-01",79.5f},{"b:30-03",31.6f},{"b:40-03",44},
  {"1:05-04",180},{"1:11-01",135},{"1:23-02",0},{"1:25-08",0},
  {"2:01-02",0},{"2:02-01",270},{"2:07-07",0},{"2:14-05",270},
  {"2:20-06",0},{"2:23-05",270},{"2:40-04",161},{"2:Г1-01",0},
  {"a:13-05",0},{"a:15-03",90},{"a:19-03",270}
 };
 static bool Remove(string key,string id){
  if(key=="37 sign Post"||key=="37 sign Mall"||key=="1:26-02|1:26|top")return true;
  if(key.EndsWith("|sign",StringComparison.Ordinal)&&id.IndexOf('-')>0)return true;
  if(!key.EndsWith("|part",StringComparison.Ordinal))return false;
  return wayfinding.Contains(id)||(id.Length==7&&id[1]==':'&&id[2]=='Л'&&id.EndsWith("-02",StringComparison.Ordinal));
 }
 internal sealed class Paper {
  internal Material mat;
 }
 internal Paper printed;
 Paper Notices(Transform library){
  if(!library)return null;
  foreach(Transform host in library){
   if(!host.name.EndsWith(" · newspaper_1",StringComparison.Ordinal))continue;
   foreach(var f in host.GetComponentsInChildren<MeshFilter>()){
    if(!Active(f)||!f.sharedMesh.isReadable)continue;
    var material=f.GetComponent<MeshRenderer>().sharedMaterial;
    if(!material||!material.mainTexture||!material.HasProperty("_Tint"))continue;
    using var stream=typeof(Models126).Assembly.GetManifestResourceStream("Passage.Notices127");
    if(stream==null)return null;
    using var reader=new System.IO.BinaryReader(stream);
    var tex=Own(new Texture2D(2,2,TextureFormat.RGBA32,true,false));
    if(!ImageConversion.LoadImage(tex,reader.ReadBytes((int)stream.Length),true))return null;
    tex.wrapMode=TextureWrapMode.Clamp;tex.anisoLevel=4;
    var m=Own(new Material(material));m.name="127 notices";
    m.mainTexture=tex;m.mainTextureScale=Vector2.one;m.mainTextureOffset=Vector2.zero;
    m.SetColor("_Tint",new Color(.83f,.785f,.697f));m.SetFloat("_Wet",.066f);
    m.SetFloat("_Channel27",0);m.SetFloat("_Depth27",0);m.SetFloat("_Mix",0);
    return new Paper{mat=m};
   }
  }
  return null;
 }
 int Weights(Transform library){
  if(!library)return 0;
  int n=0;
  foreach(Transform host in library){
   if(!host.name.EndsWith(" · Old_Mechanical_Weigh",StringComparison.Ordinal))continue;
   bool changed=false;
   foreach(var r in host.GetComponentsInChildren<MeshRenderer>()){
    var materials=r.sharedMaterials;
    bool local=false;
    for(int k=0;k<materials.Length;k++){
     Material m=materials[k];
     if(!m||m.name!="Old_Mechanical_Weigh_Materials"||!m.HasProperty("_Tint"))continue;
     var copy=Own(new Material(m));copy.name="126 scale enamel";
     bool yard=host.name.StartsWith("V19_s:10_",StringComparison.Ordinal);
     copy.SetColor("_Tint",yard?new Color(.64f,.576f,.508f):new Color(.83f,.80f,.76f));
     copy.SetFloat("_Mix",yard?.46f:.29f);copy.SetFloat("_Wet",.12f);
     copy.SetFloat("_Channel27",.12f);copy.SetFloat("_Finish104",0);
     materials[k]=copy;local=true;
    }
    if(local){r.sharedMaterials=materials;changed=true;}
   }
   if(changed)n++;
  }
  return n;
 }
 static bool SteelFinish(MeshRenderer gate,Transform library){
  if(!library||!gate.sharedMaterial||gate.sharedMaterial.shader.name!="Passage/Faceted")return false;
  foreach(Transform host in library){
   if(!host.name.EndsWith(" · Pump_connector",StringComparison.Ordinal))continue;
   foreach(var f in host.GetComponentsInChildren<MeshRenderer>())foreach(var m in f.sharedMaterials){
    if(!m||m.name!="Factory_painted_metal_VP_Grey"||!m.mainTexture)continue;
    var block=new MaterialPropertyBlock();
    gate.GetPropertyBlock(block);
    block.SetTexture("_MainTex",m.mainTexture);
    block.SetFloat("_Metal",.34f);block.SetFloat("_Patina",.33f);block.SetFloat("_Role28",4);
    block.SetFloat("_Gain",.085f);
    if(m.HasProperty("_SurfaceN")&&m.GetTexture("_SurfaceN")){
     block.SetTexture("_Aggregate28",m.mainTexture);block.SetFloat("_Wear28",.13f);
     block.SetTexture("_StoneN28",m.GetTexture("_SurfaceN"));block.SetFloat("_Depth28",.18f);
    }
    gate.SetPropertyBlock(block);
    return true;
   }
  }
  return false;
 }
 // Build27.Wall27 / Retrofit37.Mount37 append complete boxes, always after
 // each room's unrelated rubbish. Reject unexpected geometry as one group.
 bool Board(Dictionary<string,MeshFilter> lookup,Mount site,int serial,Builder builder){
  bool first=site.key[0]=='2';
  var parts=first?new[]{"board","cast","iron","paper"}:new[]{"wood","cast","paint","paper"};
  int[] count=first?new[]{1,5,20,5}:new[]{1,3,18,3};
  var filters=new MeshFilter[4];var keep=new int[4];
  var inv=Quaternion.Inverse(site.rotation);
  for(int j=0;j<4;j++){
   if(!lookup.TryGetValue(site.key+parts[j],out var f)||!Active(f)||!f.sharedMesh.isReadable)return false;
   var mesh=f.sharedMesh;filters[j]=f;var vertices=mesh.vertices;
   int at=keep[j]=vertices.Length-count[j]*24;if(at<0)return false;
   float min=10,max=-10;
   for(int k=at;k<vertices.Length;k++){
    var p=inv*(f.transform.TransformPoint(vertices[k])-site.point);
    if(Mathf.Abs(p.x)>.37f||p.y<1.135f||p.y>1.87f||p.z<-.004f||p.z>.068f)return false;
    min=Mathf.Min(min,p.x);max=Mathf.Max(max,p.x);
   }
   if(j==0&&Mathf.Abs(max-min-(first?.66f:.706f))>.002f)return false;
   var indices=mesh.triangles;
   int cut=indices.Length-count[j]*36;
   if(cut<0||at>0&&cut==0)return false;
   for(int k=0;k<indices.Length;k++)if((indices[k]<at)!=(k<cut))return false;
  }
  var next=new Mesh[4];
  V pos=site.point+V.up*(first?1.448f:1.61f);
  for(int j=0;j<4;j++){
   var f=filters[j];
   bool add=j==0&&site.keep;
   var src=f.sharedMesh;
   if(keep[j]==0&&!add)continue;
   if(add){
    builder.Begin(f,pos,site.rotation);
    builder.Board(first?660:706,first?550:500,serial,0);
    next[j]=builder.Make(this,src,keep[j],count[j]*36);
   }else{
    // Trim only the appended indices; compact unused vertices as well so
    // post-processing and culling do not resurrect boxes or their bounds.
    next[j]=Trim(src,keep[j],count[j]*36);
   }
  }
  for(int j=0;j<4;j++){
   var f=filters[j];var r=f.GetComponent<MeshRenderer>();
   if(!next[j]){r.enabled=false;continue;}
   f.sharedMesh=next[j];
   if(j==0&&site.keep)builder.Bind(r);
  }
  return true;
 }
 Mesh Trim(Mesh src,int n,int removed){
  var m=Own(new Mesh{name=src.name});
  AppendSource(m,src,n,removed);m.RecalculateBounds();return m;
 }
 static void AppendSource(Mesh m,Mesh src,int n,int removed){
  if(n==0)return;
  m.SetVertices(src.vertices,0,n);
  if(src.normals.Length>=n)m.SetNormals(src.normals,0,n);
  if(src.tangents.Length>=n)m.SetTangents(src.tangents,0,n);
  if(src.colors.Length>=n)m.SetColors(src.colors,0,n);
  if(src.uv.Length>=n)m.SetUVs(0,src.uv,0,n);
  if(src.uv2.Length>=n)m.SetUVs(1,src.uv2,0,n);
  var t=src.triangles;m.SetTriangles(t,0,t.Length-removed,0,false);
 }
 static bool Overlap(V p,Quaternion rotation){
  foreach(var m in mounts){
   if(!m.keep||V.Dot(rotation*V.forward,m.rotation*V.forward)<.95f)continue;
   V delta=Quaternion.Inverse(m.rotation)*(p-m.point);
   if(Mathf.Abs(delta.x)<.749f && delta.y>1.01f&&delta.y<2.1f&&Mathf.Abs(delta.z)<.105f)return true;
  }
  return false;
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Models126>(out var old))return "Models126 present="+old.owned.Count;
  var owner=root.AddComponent<Models126>();
  var lib=root.transform.Find("Локальная библиотека EFT");
  int scales=owner.Weights(lib);
  var form=owner.Notices(lib);
  owner.printed=form;
  var builder=new Builder(form);
  var lookup=new Dictionary<string,MeshFilter>();
  int hidden=0,gates=0,boards=0,duplicates=0,used=0,clash=0,errors=0;
  int seed=0;bool steel=false;
  var skipped=new List<string>();
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   if(!Active(f))continue;
   var src=f.sharedMesh;string key=src.name;
   if(key.StartsWith("27|",StringComparison.Ordinal)||key.StartsWith("37|",StringComparison.Ordinal)){
    lookup[key]=f;continue;
   }
   int at=key.IndexOf('|');if(at<1&&!key.StartsWith("37 sign ",StringComparison.Ordinal))continue;
   var id=at>0?key.Substring(0,at):key;
   var r=f.GetComponent<MeshRenderer>();
   try{
    if(Remove(key,id)){
     r.enabled=false;hidden++;
     if(key.EndsWith("|part",StringComparison.Ordinal)||key=="1:26-02|1:26|top"){
      foreach(var hit in f.GetComponents<Collider>())if(!hit.isTrigger)hit.enabled=false;
     }
     continue;
    }
    if(key=="Д099|1:29|door"&&src.vertexCount==2772){
     builder.Begin(f,new V(22.018f,0,-14.839f),Quaternion.Euler(0,119f,0));
     builder.Gate();
     f.sharedMesh=builder.Make(owner,src);
     builder.Bind(r);gates++;steel=SteelFinish(r,lib);
    }else if(src.vertexCount==396 && key.EndsWith("|part",StringComparison.Ordinal)&&panels.TryGetValue(id,out var yaw)){
     var rotation=Quaternion.Euler(0,yaw,0);
     var centre=r.bounds.center;
     if(Overlap(centre,rotation)){
      r.enabled=false;clash++;foreach(var hit in f.GetComponents<Collider>())if(!hit.isTrigger)hit.enabled=false;
      continue;
     }
     builder.Begin(f,centre,rotation);
     builder.Panel(id,seed++);
     f.sharedMesh=builder.Make(owner,src);
     builder.Bind(r);used++;
    }
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Models126 "+key+" "+e);}
  }
  foreach(var site in mounts){
   try{
    if(!owner.Board(lookup,site,seed++,builder)){skipped.Add(site.key);continue;}
    if(site.keep)boards++;else duplicates++;
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Models126 "+site.key+" "+e);}
  }
  return $"Models126 gate={gates}/1 steel={steel} scales={scales}/3 prints={(form!=null?16:0)}/16 boards={boards}/84 duplicates={duplicates}/13 panels={used}+{clash}/{panels.Count} signs={hidden} errors={errors} skipped={string.Join(",",skipped)}";
 }
}
