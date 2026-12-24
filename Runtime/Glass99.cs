using System;
using UnityEngine;
using EFT.Ballistics;
using System.Collections.Generic;

// Static glass belongs to one local scene. An intact pane shares the exported
// mesh until its first impact. Only the hit object's geometry is then copied.
public sealed class PassagePane99 : MonoBehaviour {
 BallisticCollider plate;
 MeshCollider shape;
 MeshRenderer pane;
 MeshFilter filter;
 Mesh changed;
 bool sectional;
 public static void Register(GameObject root){
  int count=0;
  foreach(var mf in root.GetComponentsInChildren<MeshFilter>(true)){
   var m=mf.sharedMesh;if(!m||!m.name.StartsWith("ОК",StringComparison.Ordinal)
    ||!m.name.EndsWith("|glass",StringComparison.Ordinal)||!mf.TryGetComponent<BallisticCollider>(out var bc)
    ||!mf.TryGetComponent<MeshCollider>(out var c)||!mf.TryGetComponent<MeshRenderer>(out var r))continue;
   if(!m.isReadable||c.sharedMesh!=m||!r.enabled)continue;
   var p=mf.gameObject.AddComponent<PassagePane99>();
   p.plate=bc;p.shape=c;p.pane=r;p.filter=mf;
   p.sectional=mf.TryGetComponent<SectionedGlass126>(out _);
   bc.OnHitAction+=p.Impact;count++;
  }
  Debug.Log("P99_GLASS registered="+count);
 }
 void OnDestroy(){
  if(plate)plate.OnHitAction-=Impact;
  if(changed)Destroy(changed);
 }
 static float Dist(Vector3 p,Vector3 a,Vector3 b,Vector3 c){
  var e=b-a;var f=c-a;var d=p-a;
  float ee=Vector3.Dot(e,e),ef=Vector3.Dot(e,f),ff=Vector3.Dot(f,f);
  float den=ee*ff-ef*ef;
  if(den>1e-12f){
   float u=(ff*Vector3.Dot(d,e)-ef*Vector3.Dot(d,f))/den;
   float v=(ee*Vector3.Dot(d,f)-ef*Vector3.Dot(d,e))/den;
   if(u>=0&&v>=0&&u+v<=1)return (d-e*u-f*v).sqrMagnitude;
  }
  float Edge(Vector3 x,Vector3 y){
   Vector3 xy=y-x;
   return (p-x-xy*Mathf.Clamp01(Vector3.Dot(p-x,xy)/Mathf.Max(.000001f,xy.sqrMagnitude))).sqrMagnitude;
  }
  return Mathf.Min(Edge(a,b),Mathf.Min(Edge(b,c),Edge(c,a)));
 }
 void Impact(DamageInfo info){
  if(!shape||!shape.enabled||info.Damage<=0||!filter.sharedMesh)return;
  var m=filter.sharedMesh;
  var vertices=m.vertices;var ix=m.triangles;
  var local=transform.InverseTransformPoint(info.HitPoint);
  var remain=new List<int>(ix.Length);
  float radius=Mathf.Clamp(.118f+info.Damage*.0027f,.15f,.46f);
  // The refitted windows are separate rectangular sheets, 24 vertices
  // per sheet. Break the struck sheet all the way to its retaining beads.
  // Triangle filtering leaves vertex IDs stable across repeated impacts.
  int hit=-1;
  if(sectional){
   float nearest=float.PositiveInfinity;
   for(int j=0;j<ix.Length;j+=3){
    float d=Dist(local,vertices[ix[j]],vertices[ix[j+1]],vertices[ix[j+2]]);
    if(d<nearest){nearest=d;hit=ix[j]/24;}
   }
   if(hit<0||nearest>.06f*.06f)return;
  }
  for(int j=0;j<ix.Length;j+=3){
   var a=vertices[ix[j]];var b=vertices[ix[j+1]];var c=vertices[ix[j+2]];
   if(sectional?ix[j]/24==hit:Dist(local,a,b,c)<radius*radius)continue;
   remain.Add(ix[j]);remain.Add(ix[j+1]);remain.Add(ix[j+2]);
  }
  if(remain.Count==ix.Length)return;
  if(remain.Count==0){
   shape.enabled=false;pane.enabled=false;gameObject.SetActive(false);
  }else{
   if(!changed){changed=Instantiate(m);changed.name=m.name;}
   changed.SetTriangles(remain,0,true);
   filter.sharedMesh=changed;shape.sharedMesh=null;shape.sharedMesh=changed;
  }
  var environment=GetComponentInParent<PassageSound99>();
  if(environment)environment.Shatter(info.HitPoint);
  Debug.Log("P99_IMPACT "+m.name+" before="+ix.Length/3+" after="+remain.Count/3);
 }
}
