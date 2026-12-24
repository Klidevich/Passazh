using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Run after Returns105, Wash121, Props122 and Equipment122. All substitutions
// use the original renderer and surface material. Leave the physical mesh alone.
internal sealed partial class Props124 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 internal readonly HashSet<MeshRenderer> details=new HashSet<MeshRenderer>();
 void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);}
 Mesh Own(string key){
  var m=new Mesh{name=key,hideFlags=HideFlags.DontSave};
  owned.Add(m);return m;
 }
 static readonly Dictionary<string,float> racks=new Dictionary<string,float>{
  {"2:37-02",221.5f},
  {"a:03-04",0f},
  {"r:03-05",270f},
  {"b:08-03",180f},
  {"2:41-03",0f},
  {"1:13-03",0f},
  {"a:11-05",270f},
  {"b:29-02",358f},
  {"a:11-03",0f},
  {"s:10-14",0f},
  {"2:03-03",90f},
  {"2:16-03",90f},
  {"s:19-10",59f},
  {"b:34-07",15.6f},
  {"b:14-01",90f},
  {"2:35-05",101f},
  {"s:17-03",270f},
  {"2:22-05",90f},
  {"1:17-01",90f},
  {"s:12-28",90f},
  {"2:37-01",313f},
  {"s:25-04",0f},
  {"2:31-02",234f},
  {"a:17-01",90f},
  {"r:02-03",180f},
  {"a:05-06",90f},
  {"a:17-04",270f},
  {"s:15-06",90f},
  {"s:28-02",90f},
  {"a:06-01",180f},
  {"b:23-04",180f},
  {"s:27-17",0f},
  {"b:24-02",90f},
  {"2:18-06",0f},
  {"1:13-01",270f},
  {"b:24-03",180f},
  {"2:31-01",41f},
  {"1:21-04",270f},
  {"b:03-03",270f},
  {"1:24-01",90f},
  {"b:32-03",255.4f},
  {"1:22-01",180f},
  {"b:32-02",157f},
  {"s:29-12",61.5f},
  {"1:39-02",178f},
  {"s:31-21",90f},
  {"a:12-04",0f},
 };
 static readonly Dictionary<string,(int count,float yaw,string host)> items=new Dictionary<string,(int,float,string)>{
  {"1:14-02",(36,270f,"P104_1:14-01 · Table_wood_01")},
  {"1:33-10",(36,0f,"P105_1:33-08 · Coffee_table_02")},
  {"1:33-11",(36,0f,"P105_1:33-08 · Coffee_table_02")},
  {"1:37-04",(36,149f,"V19_1:37_1100 · Metal_table_01")},
  {"2:33-06",(36,0f,"P105_2:33-03 · Coffee_table_02")},
  {"2:33-22",(36,0f,"P105_2:33-03 · Coffee_table_02")},
  {"r:06-04",(36,39f,"")},
  {"2:38-13",(72,53f,"")},
  {"1:07-04",(144,180f,"V19_1:07_0758 · Metal_table_01")},
  {"1:33-22",(144,0f,"P102_1:33-09 · Paper_stack_02")},
  {"2:30-06",(144,300.5f,"V19_2:30_1472 · Office_Wood_Table_01")},
  {"2:32-03",(144,64f,"P105_2:32-01 · Office_Wood_Table_01")},
  {"2:37-05",(144,126f,"P105_2:37-04 · Table_wood_01")},
  {"b:16-04",(144,180f,"V19_b:16_0469 · Office_Wood_Table_01")},
  {"b:25-05",(144,270f,"V19_b:25_0563 · Table_wood_01")},
  {"1:03-02",(180,0f,"V19_1:03_0719 · Metal_table_01")},
  {"1:10-06",(180,201.8f,"V19_1:10_0793 · Metal_table_01")},
  {"1:10-08",(180,215.6f,"P102_1:10-07 · Metal_table_01")},
  {"1:22-03",(180,0f,"V19_1:22_0914 · Table_wood_01")},
  {"1:34-02",(180,296f,"V19_1:34_1064 · Office_Wood_Table_01")},
  {"1:35-03",(180,316f,"V19_1:35_1077 · Table_office_01")},
  {"1:36-02",(180,136f,"P104_1:36-01 · folding_table_01")},
  {"2:12-04",(180,270f,"P105_2:12-03 · Metal_table_01")},
  {"2:17-04",(180,90f,"V19_2:17_1302 · computer_table_01")},
  {"2:22-03",(180,270f,"V19_2:22_1351 · Table_wood_01")},
  {"2:22-04",(180,270f,"V19_2:22_1351 · Table_wood_01")},
  {"a:03-03",(180,90f,"V19_a:03_1727 · Metal_table_01")},
  {"a:03-05",(180,0f,"")},
  {"a:13-03",(180,270f,"V19_a:13_1823 · Table_wood_01")},
  {"b:15-03",(180,0f,"")},
  {"b:32-06",(180,157f,"V19_b:32_0630 · Table_wood_01")},
  {"b:36-05",(180,187.5f,"")},
  {"r:04-05",(180,90f,"P99_r:04-03 · Metal_table_01")},
  {"r:06-02",(180,0f,"")},
  {"r:06-03",(180,0f,"")},
  {"2:33-04",(288,0f,"P105_2:33-03 · Coffee_table_02")},
  {"2:23-03",(396,90f,"P102_2:23-02 · Metal_table_01")},
  {"a:02-03",(396,0f,"V19_a:02_1718 · folding_table_01")},
  {"s:14-24",(396,0f,"P105_s:14-23 · folding_table_01")},
 };
 // The original short hand tools had empty space under their lowest face.
 // Intersect only the already placed support mesh, including its local pose.
 static bool Desk(Transform host,ref V p){
  if(!host||!host.gameObject.activeInHierarchy)return false;
  float best=-100;
  foreach(var mf in host.GetComponentsInChildren<MeshFilter>()){
   var mesh=mf.sharedMesh;
   if(!mesh||!mesh.isReadable||!mf.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff)continue;
   var v=mesh.vertices;var t=mesh.triangles;
   var matrix=mf.transform.localToWorldMatrix;
   for(int k=0;k<v.Length;k++)v[k]=matrix.MultiplyPoint3x4(v[k]);
   for(int k=0;k+2<t.Length;k+=3){
    var a=v[t[k]];var u=v[t[k+1]]-a;var w=v[t[k+2]]-a;var d=p-a;
    float det=u.x*w.z-u.z*w.x;
    if(Mathf.Abs(det)<.000001f)continue;
    float s=(d.x*w.z-d.z*w.x)/det,b=(u.x*d.z-u.z*d.x)/det;
    if(s<0||b<0||s+b>1)continue;
    float y=a.y+s*u.y+b*w.y;
    if(y>best&&Mathf.Abs(y-p.y)<.055f)best=y;
   }
  }
  if(best< -50)return false;
  p.y=best+.0006f;return true;
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Props124>(out var previous))return "Props124 present="+previous.owned.Count;
  var owner=root.AddComponent<Props124>();
  var draw=new Shapes();
  int shelving=0,goods=0,seat=0,dropped=0,relocated=0,tris=0,errors=0,unverified=0;
  var local=root.transform.Find("Локальная библиотека EFT");
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=f.sharedMesh;
   if(!src||src.subMeshCount!=1)continue;
   string key=src.name;
   if(!key.EndsWith("|part",StringComparison.Ordinal)||
      !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   string id=key.Substring(0,key.IndexOf('|'));
   try{
    var b=r.bounds;V p=b.center;p.y=b.min.y;float yaw;
    draw.Clear();
    bool rack=racks.TryGetValue(id,out yaw);
    if(rack){
     if(!src.isReadable||src.vertexCount!=(id=="a:12-04"?684:324))continue;
     if(!draw.Rack(src,f,p,yaw))continue;
    }else if(id=="1:13-04"||id=="a:12-05"){
     // Move the existing Bench121 shapes into measured gaps, preserving their
     // topology, transforms and height. Never alter the shelf cartons.
     if(!src.isReadable||src.vertexCount<=36||Mathf.Abs(b.min.y-.8335f)>.003f)continue;
     float target=id=="1:13-04"?-337:-139;
     float delta=target*.001f-(id=="1:13-04"?-.395f:0);
     var copy=Instantiate(src);copy.name=key;copy.hideFlags=HideFlags.DontSave;owner.owned.Add(copy);
     var vv=copy.vertices;V shift=f.transform.InverseTransformVector(V.right*delta);
     for(int i=0;i<vv.Length;i++)vv[i]+=shift;
     copy.vertices=vv;copy.RecalculateBounds();f.sharedMesh=copy;owner.details.Add(r);relocated++;continue;
    }else if(items.TryGetValue(id,out var item)&&src.vertexCount==item.count){
     yaw=item.yaw;
     float before=p.y;
     if(item.host.Length>0){
      if(local&&Desk(local.Find(item.host),ref p))seat++;
      else{
       unverified++;
       if(id=="1:03-02"||id=="1:35-03"||id=="2:22-03"||id=="a:03-03"||id=="a:13-03"||id=="r:04-05")p.y-=.024f;
       if(id=="2:22-04")p.y-=.006f;
      }
     }
     if(id=="b:15-03")p.y=-2.3795f;
     if(id=="a:03-05"){p.x=-43.50f;p.y=.834f;relocated++;}
     if(id=="b:36-05")p.y=-1.8055f;
     if(before-p.y>.004f)dropped++;
     if(!draw.Item(id))continue;
    }else continue;
    var mat=f.transform.worldToLocalMatrix*Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),V.one*.001f);
    var mesh=owner.Own(key);tris+=draw.Fill(mesh,mat);
    if(rack){
     var combined=owner.Own(key);
     combined.CombineMeshes(new[]{new CombineInstance{mesh=src},new CombineInstance{mesh=mesh}},true,false);
     f.sharedMesh=combined;shelving++;
    }else{f.sharedMesh=mesh;goods++;}
    owner.details.Add(r);
   }catch(Exception e){if(errors++<3)Debug.LogWarning("Props124 "+id+" "+e);}
  }
  return $"Props124 racks={shelving} objects={goods} seated={seat} unverified={unverified} lowered={dropped} relocated={relocated} triangles={tris} errors={errors}";
 }
}
