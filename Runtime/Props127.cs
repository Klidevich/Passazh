using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed class Props127 {
 readonly Models126 owner;
 readonly Models126.Builder draw;
 readonly Material iron;
 readonly Transform lib;
 Props127(Models126 m,Material steel,Transform library){
  owner=m;iron=steel;lib=library;draw=new Models126.Builder(owner.printed);
 }
 internal static string Install(GameObject root){
  var models=root.GetComponent<Models126>();
  var lib=root.transform.Find("Локальная библиотека EFT");
  var filters=root.GetComponentsInChildren<MeshFilter>();
  Material iron=null,pane=null;
  foreach(var f in filters){
   if(!f.sharedMesh||!f.TryGetComponent<MeshRenderer>(out var r))continue;
   if(f.sharedMesh.name=="s:10-02|s:10|part")iron=r.sharedMaterial;
   if(!pane&&r.sharedMaterial&&r.sharedMaterial.shader.name=="Passage/Glazing63")pane=r.sharedMaterial;
  }
  if(!models||!iron)return "Props127 no scene materials";
  var scene=new Props127(models,iron,lib);
  int cargo=0,tools=0,forms=0,truck=0,errors=0;
  bool sink=false,book=false;
  foreach(var f in filters){
   if(!f.sharedMesh||!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   var src=f.sharedMesh;
   string key=src.name;
   try{
    if(key=="2:39|2:39|paper08"&&src.vertexCount==2448){
     forms=scene.Floor(f);continue;
    }
    bool crate=key.Length==17&&key.StartsWith("s:10-",StringComparison.Ordinal)&&key.EndsWith("|s:10|part",StringComparison.Ordinal)&&
     int.TryParse(key.Substring(5,2),out var n)&&n>=2&&n<=10;
    if(!crate&&key!="r:04-05|r:04|part"&&key!="r:04-04|r:04|part")continue;
    V p=r.bounds.center;p.y=r.bounds.min.y;
    scene.draw.Begin(f,p,Quaternion.Euler(0,90,0));
    if(crate){scene.draw.Cargo(int.Parse(key.Substring(5,2)));cargo++;}
    else if(key[6]=='5'){scene.draw.Tool();tools++;}
    else{scene.draw.Supply();tools++;}
    f.sharedMesh=scene.draw.Make(models,src);
   }catch(Exception e){Debug.LogWarning("Props127 "+key+" "+e);errors++;}
  }
  if(lib){
   try{sink=scene.Sink(filters);}catch(Exception e){Debug.LogWarning("Props127 sink "+e);errors++;}
   try{book=scene.Book();}catch(Exception e){Debug.LogWarning("Props127 notebook "+e);errors++;}
   try{truck=scene.Truck(pane);}catch(Exception e){Debug.LogWarning("Props127 truck "+e);errors++;}
  }
  return $"Props127 cargo={cargo}/9 tools={tools}/2 forms={forms}/13 sink={sink} book={book} truck={truck} errors={errors}";
 }
 MeshFilter Detail(Transform host,string name,V p,Quaternion q){
  var go=new GameObject(name){layer=host.gameObject.layer};go.transform.SetParent(host,false);
  var f=go.AddComponent<MeshFilter>();go.AddComponent<MeshRenderer>().sharedMaterial=iron;
  draw.Begin(f,p,q);return f;
 }
 void Commit(MeshFilter f,Mesh src){
  f.sharedMesh=draw.Make(owner,src);f.sharedMesh.name=f.name;
  draw.Bind(f.GetComponent<MeshRenderer>());
 }
 int Floor(MeshFilter f){
  // The carton at the bar was culled before its cross tape and label.
  // Its three boxes split two runs of sheets with four raised bars apiece.
  var src=f.sharedMesh;var v=src.vertices;var t=src.triangles;
  if(owner.printed!=null&&src.subMeshCount==1&&draw.LooseSheets(f,v)){
   f.sharedMesh=draw.Make(owner,src);
   f.GetComponent<MeshRenderer>().sharedMaterial=owner.printed.mat;
   return 13;
  }
  var transform=f.transform.localToWorldMatrix;int count=0;
  for(int j=0;j<t.Length;j+=3){
   V p=transform.MultiplyPoint3x4(v[t[j]]);
   if(p.y>4.30f&&p.x<-50.50f&&p.x>-51.14f&&p.z>-8.15f&&p.z<-7.5f)continue;
   t[count++]=t[j];t[count++]=t[j+1];t[count++]=t[j+2];
  }
  if(count==t.Length)return 0;
  var copy=owner.Own(UnityEngine.Object.Instantiate(src));copy.name=src.name;
  copy.SetTriangles(t,0,count,0);f.sharedMesh=copy;
  return 0;
 }
 bool Book(){
  var host=lib.Find("V19_r:04_1631 · notebook");
  if(!host||owner.printed==null)return false;
  var src=host.GetComponentInChildren<MeshFilter>();
  if(!src||!src.sharedMesh)return false;
  var f=Detail(lib,"127 ledger",host.position,host.rotation);
  draw.Ledger();Commit(f,src.sharedMesh);
  host.gameObject.SetActive(false);return true;
 }
 Mesh WithoutTap(MeshFilter plumbing,int vertices,int triangles){
  if(!plumbing)return null;
  var batch=plumbing.sharedMesh;
  if(!batch.isReadable||batch.vertexCount!=vertices||batch.subMeshCount!=1)return null;
  var zone=new Bounds(new V(-53.78f,5.27f,-8.57f),new V(.17f,.37f,.28f));
  var points=batch.vertices;
  var indices=batch.triangles;
  var world=plumbing.transform.localToWorldMatrix;
  bool Tap(int i)=>zone.Contains(world.MultiplyPoint3x4(points[i]));
  int kept=0;
  for(int j=0;j<indices.Length;j+=3){
   if(Tap(indices[j])&&Tap(indices[j+1])&&Tap(indices[j+2]))continue;
   indices[kept++]=indices[j];indices[kept++]=indices[j+1];indices[kept++]=indices[j+2];
  }
  if(indices.Length-kept!=triangles*3)return null;
  var retained=owner.Own(UnityEngine.Object.Instantiate(batch));
  retained.name=batch.name;
  retained.SetTriangles(indices,0,kept,0);
  return retained;
 }
 bool Sink(MeshFilter[] filters){
  var host=lib.Find("P99_2:39-03 · Lab_sink");
  if(!host)return false;
  // The wall spout and its tip were exported in two separate batches.
  var plumbing=filters.FirstOrDefault(x=>x.sharedMesh&&x.sharedMesh.name=="13_zinc_-3_-1_1");
  var tip=filters.FirstOrDefault(x=>x.sharedMesh&&x.sharedMesh.name=="13_iron_-3_-1_1");
  var retained=WithoutTap(plumbing,600,56);
  var ironwork=WithoutTap(tip,1512,28);
  if(!retained||!ironwork)return false;
  var f=host.GetComponentsInChildren<MeshFilter>().FirstOrDefault(v=>v.sharedMesh&&v.sharedMesh.name=="Lab_sink_LOD0");
  if(!f||!f.sharedMesh.isReadable)return false;
  var src=f.sharedMesh;if(src.vertexCount!=1488||src.subMeshCount!=5)return false;
  var v=src.vertices;var copy=owner.Own(UnityEngine.Object.Instantiate(src));copy.name=src.name;
  var pose=host.worldToLocalMatrix*f.transform.localToWorldMatrix;
  float deck=0;
  for(int j=0;j<src.subMeshCount;j++){
   var t=src.GetTriangles(j);int n=0;
   for(int i=0;i<t.Length;i+=3){
    V a=v[t[i]],b=v[t[i+1]],c=v[t[i+2]];
    if(Mathf.Abs(a.z-.877241f)<.00002f&&Mathf.Abs(b.z-.877241f)<.00002f&&Mathf.Abs(c.z-.877241f)<.00002f&&
       Mathf.Abs(V.Cross(b-a,c-a).z)>1.3f){deck=pose.MultiplyPoint3x4(a).y;continue;}
    if(Mathf.Max(a.z,Mathf.Max(b.z,c.z))>.910f)continue;
    t[n++]=t[i];t[n++]=t[i+1];t[n++]=t[i+2];
   }
   copy.SetTriangles(t,0,n,j,false);
  }
  if(deck<=0)return false;
  host.localRotation*=Quaternion.Euler(0,180,0);
  f.sharedMesh=copy;
  V tap=host.TransformPoint(new V(0,deck+.022f,-.18f));
  tip.sharedMesh=ironwork;
  draw.Begin(plumbing,tap,host.rotation);
  draw.Mixer();
  plumbing.sharedMesh=draw.Make(owner,retained,retained.vertexCount);
  plumbing.sharedMesh.name=retained.name;
  return true;
 }
 int Truck(Material glass){
  var host=lib.Find("s:11-08 · Hyundai_HD78_off");
  if(!host||!glass)return 0;
  int applied=0;
  foreach(var r in host.GetComponentsInChildren<MeshRenderer>()){
   var mats=r.sharedMaterials;
   for(int i=0;i<mats.Length;i++){
    var original=mats[i];if(!original)continue;
    if(original.name.Contains("Hyundai_HD78_Glass")){
     var pane=owner.Own(new Material(glass));pane.name="127 truck glazing";
     pane.mainTexture=Texture2D.whiteTexture;
     pane.SetColor("_Color",new Color(.38f,.46f,.48f,.13f));pane.SetFloat("_Glossiness",.38f);
     pane.SetFloat("_Shards126",0);mats[i]=pane;applied++;
     if(mats.Length==1)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
     var source=r.GetComponent<MeshFilter>();
     if(source&&source.sharedMesh&&source.sharedMesh.vertexCount==292&&
       source.sharedMesh.name.StartsWith("Hyundai_HD78_Glass_LOD0",StringComparison.Ordinal)){
      var lamps=Detail(r.transform,"127 reflectors",r.transform.position,r.transform.rotation);
      draw.Reflectors();Commit(lamps,source.sharedMesh);applied+=2;
     }
    }else if(original.name.Contains("Hyundai_HD78_Kabina")||original.name.Contains("Hyundai_HD78_Inside")){
     var copy=owner.Own(new Material(original));
     copy.SetFloat("_Fleet78",0);
     bool cab=original.name.Contains("Kabina");copy.SetFloat("_Mix",cab?.29f:0);
     if(!cab)copy.SetColor("_Tint",new Color(1.12f,1.10f,1.06f));
     mats[i]=copy;applied++;
    }
   }
   r.sharedMaterials=mats;
  }
  return applied;
 }
}
