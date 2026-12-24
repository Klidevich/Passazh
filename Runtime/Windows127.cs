using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class Windows126 {
 // Measured chord endpoints of the three curved stair bays. The last
 // mullion stops 123 to 170 mm ahead of the actual masonry return.
 static readonly (float x,float z,float tx,float tz)[] endpoints={
  (-56.9687f,3.4125f,-.9979f,-.0654f),(-56.1058f,-3.6152f,-.9808f,-.1951f),
  (-39.5883f,-29.0493f,-.5556f,-.8315f),(-33.5182f,-32.6961f,-.4423f,-.8969f),
  (3.5182f,-32.6961f,.4423f,-.8969f),(9.5883f,-29.0493f,.5556f,-.8315f)
 };
 static readonly Bay[] bridge={
  new Bay(87,-20.8746f,6.4199f,-8.3881f,-.85719f,.515f,3.001f,State.Fixed),
  new Bay(88,-22.93505f,6.4199f,-11.81505f,-.85609f,.51683f,3.001f,State.Fixed),
  new Bay(91,-24.06505f,6.4199f,-6.475f,.85662f,-.51595f,3.001f,State.Fixed),
  new Bay(92,-26.125f,6.4199f,-9.9f,.85704f,-.51525f,3.010f,State.Fixed)
 };

 void InstallReturn(MeshFilter sample,MeshFilter target,Sections part,string name){
  var obj=Instantiate(sample.gameObject,target.transform.parent,false);
  obj.name=name;
  obj.transform.localPosition=target.transform.localPosition;
  obj.transform.localRotation=target.transform.localRotation;
  obj.transform.localScale=target.transform.localScale;
  var f=obj.GetComponent<MeshFilter>();
  var mesh=part.Build(name);owned.Add(mesh);
  f.sharedMesh=mesh;
  if(obj.TryGetComponent<MeshCollider>(out var c))c.sharedMesh=mesh;
 }
 void EndCaps(MeshFilter source,int num,int level){
  for(int j=0;j<2;j++){
   var e=endpoints[(num-1)*2+j];
   float bottom=level==1?.784f:4.984f;
   float top=level==1?3.712f:8.412f;
   var b=new Bay(num,e.x,0,e.z,-e.tz,e.tx,.2f,State.Fixed);
   var s=new Sections(b,source.transform,false);
   s.Bar(-.191f,.008f,bottom,top,-.072f,.072f,105);
   foreach(int sign in new[]{-1,1}){
    float z=sign*.074f;
    s.Bar(-.187f,-.148f,bottom+.006f,top-.006f,z-.013f,z+.013f,97);
    s.Bar(-.056f,-.022f,bottom+.006f,top-.006f,z-.008f,z+.008f,122);
   }
   InstallReturn(source,source,s,$"Stair return {level}-{num}-{j}");
  }
 }
 // The narrow courtyard window next to D085 left a 112 mm wall strip.
 // Restore a pier on the door side and move the window jamb inward.
 void Pier(MeshFilter wall,MeshFilter frame){
  var b=Array.Find(bays,v=>v.id==3);
  var s=new Sections(b,frame.transform,false);
  s.Bar(.426f,.723f,-1.052f,1.046f,-.108f,.108f,186);
  InstallReturn(frame,frame,s,"D085 reveal");
  var p=frame.transform.parent.Find("D085 reveal");
  p.GetComponent<MeshRenderer>().sharedMaterial=wall.GetComponent<MeshRenderer>().sharedMaterial;
 }

 // The five support portals were spaced 0.9 m away from the piers.
 // Move their heads and both legs together. Drop the four unrelated
 // leaning sash segments at the tail of the same decorative mesh.
 void AlignPortal(MeshFilter f){
  Mesh old=f.sharedMesh;
  if(old.vertexCount!=456 || old.subMeshCount!=1)throw new InvalidOperationException("unexpected portal mesh");
  var axis=new V(.515f,0,.857f).normalized;
  var origin=new V(-23.99f,0,-9.96f);
  var verts=old.vertices;
  var toWorld=f.transform.localToWorldMatrix;
  var toLocal=f.transform.worldToLocalMatrix;
  var keep=new List<int>();
  foreach(int i in old.triangles)if(i<360)keep.Add(i);
  if(keep.Count!=15*36)throw new InvalidOperationException("bridge indexing");
  for(int i=0;i<5;i++){
   float center=-7.05f+4f*i;
   V mid=V.zero;
   for(int v=0;v<72;v++)mid+=toWorld.MultiplyPoint3x4(verts[72*i+v])-origin;
   float shift=center-V.Dot(axis,mid/72f);
   if(shift<.80f||shift>1.02f)throw new InvalidOperationException("bridge origin");
   V offset=toLocal.MultiplyVector(axis*shift);
   for(int v=0;v<72;v++)verts[72*i+v]+=offset;
  }
  var mesh=Instantiate(old);owned.Add(mesh);
  mesh.name=old.name;mesh.vertices=verts;
  mesh.SetTriangles(keep,0);mesh.RecalculateBounds();
  f.sharedMesh=mesh;
  if(f.TryGetComponent<MeshCollider>(out var c)&&c.sharedMesh==old)c.sharedMesh=mesh;
 }

 void Reglaze(Bay b,MeshFilter frame,MeshFilter original){
  if(!Ready(frame)||!Ready(original))throw new InvalidOperationException("missing bridge window");
  var steel=new Sections(b,frame.transform,false);
  var glass=new Sections(b,original.transform,true);
  float x=b.width*.5f-.06f;
  const float bottom=-1.539f,top=1.547f;
  steel.Bar(-x-.095f,x+.095f,-1.656f,bottom,-.132f,.135f,104);
  steel.Bar(-x-.095f,x+.095f,top,1.641f,-.084f,.082f);
  foreach(int s in new[]{-1,1}){
   float edge=s*(x+.042f);
   steel.Bar(edge-.043f,edge+.043f,bottom,top,-.079f,.081f);
   steel.Bar(edge-.024f,edge+.024f,bottom,top,.079f,.096f,125);
  }
  // Each pane ends on a real glazing bar, including beside the lost pane.
  steel.Bar(-x,x,-.56f,-.514f,-.057f,.055f);
  steel.Bar(-x,x,.812f,.858f,-.057f,.055f);
  for(int j=0;j<3;j++){
   float a=-x+j*x*(2f/3),c=-x+(j+1)*x*(2f/3);
   if(j>0)steel.Bar(a-.023f,a+.023f,bottom,top,-.043f,.045f);
   float l=j==0?a:a+.023f,r=j==2?c:c-.023f;
   glass.Pane(l,r,bottom,-.56f);
   if(j!=b.id%3)glass.Pane(l,r,-.514f,.812f);
   glass.Pane(l,r,.858f,top);
  }
  void Replace(MeshFilter f,Sections section){
   var mesh=section.Build(f.sharedMesh.name);
   owned.Add(mesh);f.sharedMesh=mesh;
   if(f.TryGetComponent<MeshCollider>(out var c))c.sharedMesh=mesh;
  }
  Replace(frame,steel);
  Replace(original,glass);
  original.gameObject.AddComponent<SectionedGlass126>();
  foreach(string label in new[]{"rod09","splinter09"}){
   var dangling=frame.transform.parent.Find(label);
   if(dangling)dangling.gameObject.SetActive(false);
  }
 }

 string Repair127(GameObject root,Dictionary<string,MeshFilter> frames,Dictionary<string,MeshFilter> panes,List<string> misses){
  int caps=0,piers=0,portals=0,glazing=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   if(!f.sharedMesh)continue;
   string key=f.sharedMesh.name;
   try{
    if(key=="27|2:Г2|frame"){AlignPortal(f);portals=5;}
    if(key=="1:26|1:26|wall"){Pier(f,frames["ОК003"]);piers++;}
    if(key.Length==17&&key.EndsWith("|mullion",StringComparison.Ordinal)
       && key[1]==':'&&key[2]=='Л'&&key[0]>='1'&&key[0]<='2'&&key[3]>='1'&&key[3]<='3'){
     EndCaps(f,key[3]-'0',key[0]-'0');caps+=2;
    }
   }catch(Exception e){misses.Add(key+":"+e.Message);}
  }
  foreach(var b in bridge){
   try{Reglaze(b,frames[b.Key],panes[b.Key]);glazing++;}
   catch(Exception e){misses.Add(b.Key+":"+e.Message);}
  }
  return $"jambs={caps}/12 pier={piers}/1 portals={portals}/5 bridge={glazing}/4";
 }
}
