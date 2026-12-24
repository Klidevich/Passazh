using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Street125 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 sealed partial class Model {
  static V P(float x,float y,float z){return new V(x,y,z);}
  static Color C(float r,float g,float b){return new Color(r,g,b,1);}
  static readonly Color iron=C(.23f,.25f,.23f),black=C(.105f,.12f,.115f),steel=C(.52f,.54f,.5f),
   zinc=C(.72f,.73f,.68f),paint=C(.31f,.54f,.46f),blue=C(.26f,.43f,.58f),rust=C(.52f,.29f,.19f),
   red=C(.76f,.33f,.15f),oak=C(.76f,.63f,.455f),cloth=C(.55f,.49f,.36f);
  static readonly int[] ends={-1,1};
  static readonly V X=V.right,Y=V.up,Z=V.forward;
  readonly List<V> v=new List<V>();
  readonly List<int> ix=new List<int>();
  readonly List<Color32> colors=new List<Color32>();
  readonly List<Vector2> uv=new List<Vector2>();
  void Face(Color c,params V[] a){
   var n=V.Cross(a[1]-a[0],a[2]-a[0]).normalized;
   V u=Mathf.Abs(n.x)>.7f?Z:X,w=Mathf.Abs(n.y)>.7f?Z:Y;
   int t=v.Count;c.a=1;
   foreach(V p in a){v.Add(p);colors.Add(c);uv.Add(new Vector2(V.Dot(p,u),V.Dot(p,w))*.0014f);}
   for(int i=2;i<a.Length;i++){ix.Add(t);ix.Add(t+i-1);ix.Add(t+i);}
  }
  // Ring winding follows the extrusion axis. Caps have their own normals.
  void Join(Color c,V[] a,V[] b,bool cap=true){
   for(int i=0;i<a.Length;i++){int j=(i+1)%a.Length;Face(c,a[i],a[j],b[j],b[i]);}
   if(cap){Array.Reverse(a);Face(c,a);Face(c,b);}
  }
  V[] Rim(float x,float y,float z,float w,float d,float r){
   float l=x-w/2,h=x+w/2,f=z-d/2,g=z+d/2;
   if(r==0)return new[]{P(l,y,f),P(l,y,g),P(h,y,g),P(h,y,f)};
   return new[]{P(l+r,y,f),P(l,y,f+r),P(l,y,g-r),P(l+r,y,g),P(h-r,y,g),P(h,y,g-r),P(h,y,f+r),P(h-r,y,f)};
  }
  void Box(Color c,float x,float y,float z,float w,float h,float d,float r=0){
   Join(c,Rim(x,y-h/2,z,w,d,r),Rim(x,y+h/2,z,w,d,r));
  }
  void Rod(Color c,V a,V b,float r,int count=8,float r2=0){
   V dir=(b-a).normalized,u=V.Cross(dir,Mathf.Abs(dir.y)>.9f?X:Y).normalized,w=V.Cross(dir,u);
   var p=new V[count];var q=new V[count];
   for(int i=0;i<count;i++){
    float a0=(2*Mathf.PI/count)*i;V d=u*Mathf.Cos(a0)+w*Mathf.Sin(a0);
    p[i]=a+d*r;q[i]=b+d*(r2>0?r2:r);
   }
   Join(c,p,q);
  }
  internal Mesh Bake(Matrix4x4 mat,string key){
   if(v.Count==0||v.Count>65000)return null;
   for(int i=0;i<v.Count;i++)v[i]=mat.MultiplyPoint3x4(v[i]);
   Mesh m=new Mesh{name=key,hideFlags=HideFlags.DontSave};
   m.SetVertices(v);m.SetUVs(0,uv);m.SetColors(colors);m.SetTriangles(ix,0);
   m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();return m;
  }
  internal bool Chips(Mesh src){
   V[] a=src.vertices;Color32[] tint=src.colors32;
   if(a.Length%24!=0||tint.Length!=a.Length)return false;
   for(int i=0;i<a.Length;i+=24){
    V o=a[i],x=(a[i+1]-o)*.5f,z=(a[i+3]-o)*.5f,y=a[i+4]-o-.59f*x;
    V p=o+x+z;
    if((a[i+6]-p-.41f*x-y-.41f*z).sqrMagnitude>.000001f)return false;
    float t=.19f+.09f*((i/24)%5);
    V[] edge={-x-z*t,-x*.66f+z,x*t+z*.91f,x+z*.55f,x*.8f-z,-x*.39f-z*.84f};
    V[] lo=new V[6],hi=new V[6];
    for(int j=0;j<6;j++){
     lo[j]=(p+edge[j])*1000;
     hi[j]=(p+edge[j]*(.48f+((j+i/24)%3)*.125f)+y*(j==2?.82f:1f))*1000;
    }
    Color c=tint[i];
    for(int j=0;j<6;j++){
     int k=(j+1)%6;Face(c,lo[j],lo[k],hi[k],hi[j]);
     Face(c,hi[j],hi[k],(p+y*1.04f)*1000);
    }
    Array.Reverse(lo);Face(c,lo);
   }
   return true;
  }
 }
 static readonly Dictionary<string,(int count,float yaw)> items=new Dictionary<string,(int,float)>{
  {"s:19-08",(684,7.4f)},{"s:21-08",(684,173)},{"s:11-11",(648,354)},{"s:11-12",(1800,353)},
  {"s:10-12",(360,0)},{"s:20-09",(360,52.3f)},{"s:25-03",(360,180)},{"s:24-48",(180,0)},
  {"s:31-17",(216,0)},{"s:09-07",(216,0)},{"s:28-03",(36,0)},
  {"s:11-15",(864,180)},{"s:13-31",(864,180)},{"s:16-06",(864,180)},{"s:24-52",(864,0)},
  {"s:09-06",(36,0)},{"s:13-30",(36,0)},{"s:16-03",(36,180)},{"s:17-05",(36,270)},
  {"s:19-09",(36,59)},{"s:24-51",(36,180)},{"s:26-15",(36,0)},{"s:24-50",(36,0)},
  {"s:17-02",(36,90)},{"s:24-49",(36,0)}
 };
 internal static string Install(GameObject root){
  if(root.GetComponent<Street125>())return "street already installed";
  var owner=root.AddComponent<Street125>();
  int bins=0,objects=0,shards=0,skips=0,tris=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=f.sharedMesh;
   if(!src||src.subMeshCount!=1)continue;
   string key=src.name;
   if(!key.StartsWith("s:",StringComparison.Ordinal)&&!key.StartsWith("46|s:",StringComparison.Ordinal))continue;
   var k=key.Split('|');
   if(k.Length!=3||k[1].Length!=4||!k[1].StartsWith("s:",StringComparison.Ordinal))continue;
   string id=k[0];
   bool bin=id==k[1]&&k[2]=="metalbin"&&src.vertexCount==180;
   bool chips=id=="46"&&(k[2]=="brick"||k[2]=="dust"||k[2]=="cement"||k[2]=="lime");
   bool item=items.TryGetValue(id,out var spec)&&id.Substring(0,4)==k[1]&&spec.count==src.vertexCount&&k[2]==(spec.count==36||spec.count==864?"trace":"part");
   if(!item&&!chips&&!bin)continue;
   if(!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)continue;
   try{
    Model draw=new Model();
    var mat=Matrix4x4.Scale(V.one*.001f);
    if(chips){
     if(!src.isReadable||!draw.Chips(src)){skips++;continue;}
    }else{
     float yaw=spec.yaw;
     if(bin){
      if(!src.isReadable){skips++;continue;}
      var a=src.vertices;V x=f.transform.TransformVector(a[2]-a[0]);
      yaw=Mathf.Atan2(-x.z,x.x)*Mathf.Rad2Deg;
      draw.Bin();
     }else switch(id){
      case "s:19-08":case "s:21-08":draw.Cart(id=="s:19-08");break;
      case "s:11-11":draw.Jack();break;
      case "s:11-12":case "s:10-12":case "s:20-09":case "s:25-03":draw.Pallet(id=="s:11-12");break;
      case "s:24-48":draw.Spool();break;
      case "s:28-03":draw.Hose();break;
      case "s:11-15":case "s:13-31":case "s:16-06":case "s:24-52":
       if(!src.isReadable){skips++;continue;}
       var points=src.vertices;
       V origin=r.bounds.center;origin.y=r.bounds.min.y;
       Quaternion toLocal=Quaternion.Euler(0,-yaw,0);
       for(int j=0;j<points.Length;j++)points[j]=toLocal*(f.transform.TransformPoint(points[j])-origin);
       draw.Scatter(id,points);break;
      case "s:31-17":case "s:09-07":draw.Post(id=="s:31-17");break;
      default:draw.Drain(id=="s:17-02"||id=="s:24-49",id=="s:24-50");break;
     }
     var b=r.bounds;V p=b.center;p.y=b.min.y;
     mat=f.transform.worldToLocalMatrix*Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),V.one*.001f);
    }
    Mesh m=draw.Bake(mat,key);
    if(!m){skips++;continue;}
    owner.owned.Add(m);f.sharedMesh=m;
    tris+=(int)m.GetIndexCount(0)/3;
    if(chips)shards+=src.vertexCount/24;else if(bin)bins++;else objects++;
   }catch(Exception e){skips++;Debug.LogWarning("Street125 "+key+" "+e.Message);}
  }
  return $"street objects={objects} bins={bins} chips={shards} meshes={owner.owned.Count} tris={tris} skips={skips}";
 }
}
