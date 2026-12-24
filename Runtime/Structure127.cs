using System.Collections.Generic;
using UnityEngine;

// Fit the masonry returns and the fixed postal entrance independently
// of the operable doors. Coordinates are in the same world frame as doors19.
internal sealed class Structure127 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var mesh in owned)if(mesh)Destroy(mesh);}

 sealed class Joinery {
  readonly Transform basis;
  readonly Material material;
  readonly List<Vector3> vertices=new List<Vector3>();
  readonly List<Color> colors=new List<Color>();
  readonly List<Vector2> uv=new List<Vector2>();
  readonly List<int> indices=new List<int>();
  internal Joinery(Transform tr,Material mat){basis=tr;material=mat;}
  void Face(Vector3 p,Vector3 u,Vector3 v,Color tint){
   int k=vertices.Count;
   vertices.Add(p-(u+v)*.5f);vertices.Add(p+(u-v)*.5f);
   vertices.Add(p+(u+v)*.5f);vertices.Add(p+(v-u)*.5f);
   for(int i=0;i<4;i++)colors.Add(tint);
   var shift=new Vector2(p.x+p.z,p.y)*.25f;
   Vector2 sx=Vector2.right*(u.magnitude*.25f),sy=Vector2.up*(v.magnitude*.25f);
   uv.Add(shift);uv.Add(shift+sx);uv.Add(shift+sx+sy);uv.Add(shift+sy);
   indices.Add(k);indices.Add(k+1);indices.Add(k+2);
   indices.Add(k);indices.Add(k+2);indices.Add(k+3);
  }
  internal void Box(Color tint,float x,float y,float z,float w,float h,float depth,bool solid=false){
   var p=new Vector3(x,y,z);
   Vector3 a=Vector3.right*w,b=Vector3.up*h,c=Vector3.forward*depth;
   Face(p+c*.5f,a,b,tint);Face(p-c*.5f,-a,b,tint);
   Face(p+a*.5f,-c,b,tint);Face(p-a*.5f,c,b,tint);
   Face(p+b*.5f,a,-c,tint);Face(p-b*.5f,a,c,tint);
   if(solid){
    var box=basis.gameObject.AddComponent<BoxCollider>();box.center=p;box.size=new Vector3(w,h,depth);
   }
  }
  internal void Bind(Structure127 owner,string title){
   var mesh=new Mesh{name=title,hideFlags=HideFlags.DontSave};
   owner.owned.Add(mesh);mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetColors(colors);
   mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
   var obj=new GameObject(title){layer=basis.gameObject.layer};obj.transform.SetParent(basis,false);
   obj.AddComponent<MeshFilter>().sharedMesh=mesh;
   obj.AddComponent<MeshRenderer>().sharedMaterial=material;
  }
 }

 static Transform Origin(MeshRenderer frame,string title,Vector3 at,float yaw){
  var tr=new GameObject(title){layer=frame.gameObject.layer}.transform;
  tr.SetParent(frame.transform.parent,false);
  tr.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));return tr;
 }

 // The double doors have two 2.00 m moving leaves and a high former gate.
 // The head is a masonry infill with a steel lintel. Its two finishes
 // meet the actual outside and inside planes, clear of the swept leaves.
 void Loading(MeshRenderer frame,Material outside,Material inside){
  var tr=Origin(frame,"Д057 · перемычка",new Vector3(50.25f,0,8.25f),135);
  var front=new Joinery(tr,outside);
  var back=new Joinery(tr,inside);
  var trim=new Joinery(tr,frame.sharedMaterial);
  var dark=new Color(.58f,.57f,.54f);
  front.Box(Color.white,0,2.67f,.081f,2.484f,1.012f,.144f);
  back.Box(Color.white,0,2.67f,-.081f,2.484f,1.012f,.144f);
  trim.Box(dark,0,2.119f,0,2.495f,.102f,.317f,true);
  trim.Box(Color.white,0,2.176f,.022f,2.502f,.023f,.389f);
  trim.Box(dark,0,2.147f,.205f,2.502f,.042f,.019f);
  front.Bind(this,"Д057 · штукатурка");back.Bind(this,"Д057 · откос");
  trim.Bind(this,"Д057 · обвязка");
 }

 // Opening Д075 leads directly onto the 1:Л6 landing. The slab at the
 // first stair starts 1.35 m behind the facade. Hang the 1.035 m steel
 // leaf outwards against a ground stop, away from the top of the flight.
 void Post(MeshRenderer frame){
  var door=frame.sharedMaterial;
  var tr=Origin(frame,"Д075 · коробка",new Vector3(36,0,5),0);
  var trim=new Joinery(tr,door);
  var oxide=new Color(.55f,.49f,.41f);var shadow=new Color(.30f,.29f,.27f);
  var green=new Color(.51f,.64f,.60f);var edge=new Color(.87f,.82f,.69f);
  for(int s=-1;s<=1;s+=2){
   trim.Box(oxide,s*.592f,1.071f,0,.134f,2.122f,.226f,true);
   trim.Box(edge,s*.548f,1.057f,-.127f,.047f,2.071f,.031f);
   trim.Box(shadow,s*.55f,1.057f,.114f,.041f,2.071f,.018f);
  }
  trim.Box(oxide,0,2.099f,0,1.052f,.092f,.228f,true);
  trim.Box(edge,0,2.08f,-.127f,1.05f,.052f,.031f);
  var pivot=new Vector3(-.523f,.043f,-.167f);
  for(int i=0;i<3;i++){
   trim.Box(shadow,-.553f,.247f+.782f*i,-.153f,.059f,.125f,.062f);
   trim.Box(edge,-.523f,.247f+.782f*i,-.167f,.034f,.156f,.04f);
  }
  var leaf=Origin(frame,"Д075 · полотно на упоре",tr.TransformPoint(pivot),112);
  var steel=new Joinery(leaf,door);
  steel.Box(green,.5175f,1,0,1.035f,2,.045f,true);
  for(int s=-1;s<=1;s+=2){
   steel.Box(oxide,.518f,.151f,.026f*s,.968f,.222f,.012f);
   steel.Box(edge,.922f,.963f,.03f*s,.069f,.219f,.021f);
   steel.Box(shadow,.922f,1.017f,.063f*s,.031f,.031f,.054f);
   steel.Box(edge,.858f,1.017f,.095f*s,.162f,.029f,.029f);
   steel.Box(shadow,.922f,.916f,.043f*s,.012f,.022f,.009f);
   for(int j=0;j<2;j++)steel.Box(oxide,.032f+.971f*j,1,.026f*s,.033f,1.993f,.012f);
   steel.Box(oxide,.518f,1.972f,.026f*s,.94f,.035f,.012f);
  }
  steel.Box(oxide,.861f,-.022f,-.074f,.112f,.043f,.124f);
  steel.Box(shadow,.861f,.034f,-.064f,.081f,.088f,.077f);
  trim.Bind(this,"Д075 · сталь");steel.Bind(this,"Д075 · входное полотно");
 }

 // Between the two glazed bridges the nearest safe region is a wedge
 // south of the round wall at z=-3. Keep the trunk, roots and all geometry
 // above the parapet. Smoothly shorten only tips crossing this envelope.
 int Birch(GameObject root){
  var host=root.transform.Find("Локальная библиотека EFT/Env47_1111 · birch01");
  if(!host||(host.position-new Vector3(-15,0,-6)).sqrMagnitude>.04f)return -1;
  int adjusted=0;
  foreach(var f in host.GetComponentsInChildren<MeshFilter>(true)){
   var src=f.sharedMesh;
   if(!src||!src.isReadable||!f.TryGetComponent<MeshRenderer>(out var renderer)||renderer.isPartOfStaticBatch)continue;
   var p=src.vertices;int count=0;
   var world=f.transform.localToWorldMatrix;var local=f.transform.worldToLocalMatrix;
   for(int i=0;i<p.Length;i++){
    var w=world.MultiplyPoint3x4(p[i]);
    if(w.y<1.6f||w.y>10.9f)continue;
    float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(10.9f,9.5f,w.y));
    float z=w.z> -4.43f?-3.43f-Mathf.Exp(-4.43f-w.z):w.z;
    float half=.601f*(5-z)-2.69f;
    float dx=w.x+15,extent=Mathf.Abs(dx);
    if(extent>half-.7f)extent=half-.7f*Mathf.Exp((half-.7f-extent)/.7f);
    var fit=new Vector3(-15+Mathf.Sign(dx)*extent,w.y,z);
    if((fit-w).sqrMagnitude<1e-10f)continue;
    p[i]=local.MultiplyPoint3x4(Vector3.Lerp(w,fit,t));count++;
   }
   if(count==0)continue;
   var copy=Instantiate(src);copy.name=src.name;copy.hideFlags=HideFlags.DontSave;owned.Add(copy);
   copy.vertices=p;copy.RecalculateBounds();f.sharedMesh=copy;adjusted+=count;
  }
  return adjusted;
 }

 internal static string Install(GameObject root){
  if(root.GetComponent<Structure127>())return "Structure127 already fitted";
  var owner=root.AddComponent<Structure127>();
  MeshRenderer loading=null,post=null;Material outside=null,inside=null;
  int loose=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   if(!f.sharedMesh||!f.TryGetComponent<MeshRenderer>(out var rr))continue;
   switch(f.sharedMesh.name){
    case "Д057|1:11|door":loading=rr;break;
    case "Д075|1:Л6|door":post=rr;break;
    case "1:11|1:11|skin":outside=rr.sharedMaterial;break;
    case "1:11|1:11|wall":inside=rr.sharedMaterial;break;
    case "2:Г3-01|2:Г3|part":
     if(!f.GetComponent<Collider>()){rr.enabled=false;loose++;}
     break;
   }
  }
  bool lintel=loading&&outside&&inside;
  if(lintel)owner.Loading(loading,outside,inside);
  if(post)owner.Post(post);
  return $"Structure127 D057={lintel} D075={post!=null} loose={loose} birchVertices={owner.Birch(root)}";
 }
}
