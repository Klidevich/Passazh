using System;
using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;

// Both pieces are anchored in the broken cover of the same slab and pier.
// Use the original map's two decorative renderers and leave collision alone.
internal sealed class Rebar123 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
 static V Wall(float x,float y,float depth){
  float k=(x+15f)/42f;
  return new V(-15f,y,5f)+(42f+depth)*new V(k,0,-Mathf.Sqrt(1-k*k));
 }
 sealed class Faces {
  readonly List<V> pos=new List<V>();
  readonly List<int> tri=new List<int>();
  readonly List<Color32> col=new List<Color32>();
  readonly List<Vector2> uv=new List<Vector2>();
  internal int rods;
  public void Face(V a,V b,V c,Color color,V toward){
   if(V.Dot(V.Cross(b-a,c-a),toward)<0){var swap=b;b=c;c=swap;}
   int i=pos.Count;
   var e=(b-a).normalized;
   float x=V.Dot(c-a,e),y=(c-a-e*x).magnitude;
   var origin=new Vector2(a.x+a.z,a.y);
   uv.Add(origin);uv.Add(origin+new Vector2((b-a).magnitude,0));
   uv.Add(origin+new Vector2(x,y));
   pos.Add(a);pos.Add(b);pos.Add(c);
   for(int n=0;n<3;n++){tri.Add(i+n);col.Add(color);}
  }
  public Mesh Build(MeshFilter f){
   var src=f.sharedMesh;
   var m=new Mesh{name=src.name,hideFlags=HideFlags.DontSave};
   var inv=f.transform.worldToLocalMatrix;
   for(int i=0;i<pos.Count;i++)pos[i]=inv.MultiplyPoint3x4(pos[i]);
   m.SetVertices(pos);m.SetUVs(0,uv);m.SetColors(col);m.SetTriangles(tri,0);
   m.RecalculateBounds();m.RecalculateNormals();m.RecalculateTangents();
   return m;
  }
  // Rings use a transported local axis so ribs follow bends without twisting.
  public void Bar(float radius, Color tint,params V[] path){
   rods++;
   V axis=(path[1]-path[0]).normalized;
   V side=V.Cross(axis,Mathf.Abs(axis.y)>.8f?V.forward:V.up).normalized;
   const int sides=9;
   V[] prev=null;
   void Loop(V origin,V along,float r,float shade,bool cap){
    side=V.ProjectOnPlane(side,along).normalized;
    V around=V.Cross(along,side);
    var ring=new V[sides];
    for(int k=0;k<sides;k++){
     float a=2*Mathf.PI*k/sides;
     ring[k]=origin+(side*Mathf.Cos(a)+around*Mathf.Sin(a))*r;
    }
    for(int k=0;k<sides;k++){
     int j=(k+1)%sides;
     if(cap)Face(origin,ring[k],ring[j],new Color(.72f,.55f,.39f),along);
     if(prev==null)continue;
     var outwards=(ring[k]+ring[j])*.5f-origin;
     Color c=tint*(shade*(.91f+.08f*Mathf.Sin(3.43f*k+4*origin.y)));
     c.a=1;
     Face(prev[k],ring[k],ring[j],c,outwards);
     Face(prev[k],ring[j],prev[j],c,outwards);
    }
    prev=ring;
   }
   Loop(path[0],axis,radius,1,false);
   for(int i=1;i<path.Length;i++){
    var d=path[i]-path[i-1];var l=d.magnitude;axis=d/l;
    if(radius>.011f){
     for(float j=.042f;j<l-.026f;j+=.057f){
      Loop(path[i-1]+axis*(j-.004f),axis,radius,1,false);
      Loop(path[i-1]+axis*j,axis,radius+.0028f,1.3f,false);
      Loop(path[i-1]+axis*(j+.005f),axis,radius,.82f,false);
     }
    }
    bool last=i==path.Length-1;
    var tangent=last?axis:(axis+(path[i+1]-path[i]).normalized).normalized;
    Loop(path[i],tangent,radius,1,last);
   }
  }
  public void Exposure(float x,float y,float w,float h,int seed){
   int first=pos.Count;
   var rng=new System.Random(seed);
   float J()=> (float)rng.NextDouble();
   const int sides=41;
   var center=Wall(x,y,-.009f);
   var norm=new V(center.x+15,0,center.z-5).normalized;
   V horizontal=V.Cross(norm,V.up);
   var outer=new V[sides];var lip=new V[sides];var inner=new V[sides];
   for(int i=0;i<sides;i++){
    float a=2*Mathf.PI*(i+J()*.48f)/sides;
    // Break the edges along the pier rather than a circular cutout.
    float c=Mathf.Cos(a),s=Mathf.Sin(a);
    float scale=Mathf.Pow(c*c*c*c+s*s*s*s,-.25f);
    float dx=c*w*scale,dy=s*h*scale;
    V Rim(float s,float depth)=>Wall(x+dx*s,y+dy*s,depth);
    outer[i]=Rim(1.02f+.13f*J(),-.058f);
    lip[i]=Rim(.81f+.2f*J(),.029f+.036f*J());
    // Keep the continuous substrate planar. Only the broken lip has sharp edges.
    V p=Rim(.55f+.22f*J(),0)+horizontal*((J()-.5f)*.006f);
    inner[i]=p-norm*V.Dot(p-center,norm);
   }
   for(int i=0;i<sides;i++){
    int j=(i+1)%sides;
    Color light=Color.Lerp(new Color(.59f,.56f,.49f),new Color(.95f,.91f,.8f),J());
    Color ck=new Color(.59f,.56f,.51f);
    Face(outer[i],lip[i],lip[j],light,norm);
    Face(outer[i],outer[j],lip[j],light,norm);
    Face(lip[i],lip[j],inner[j],Color.Lerp(light,ck,.45f),norm);
    Face(inner[i],lip[i],inner[j],light,norm);
    Face(center,inner[i],inner[j],ck,norm);
    // Aggregate, chipped along the broken arris. Embedded in the return.
    if(J()<.72f){
     var basePt=V.Lerp(lip[i],inner[i],.45f);
     var top=basePt+norm*(.01f+J()*.023f);
     var a=V.Lerp(basePt,lip[i],.38f);var b=V.Lerp(basePt,inner[i],.4f);
     var c=V.Lerp(basePt,inner[j],.25f);
     Face(a,b,top,ck,norm);Face(b,c,top,light,norm);Face(c,a,top,light,norm);
    }
   }
   // Unwrap each exposed patch once, across the fan and the perimeter.
   // Individual faces must not start a fresh copy of the concrete pattern.
   for(int i=first;i<pos.Count;i++){
    V local=pos[i]-center;
    uv[i]=new Vector2(V.Dot(horizontal,local)+x,local.y+y);
   }
  }
 }
 // Older brick and plaster overlays sit up to 75 mm in front of the wall.
 // Ease these into the broken cover, retaining their silhouettes on the rim.
 int RecessOverlays(GameObject root){
  int total=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   var m=f.sharedMesh;
   if(!m||!m.isReadable||m.subMeshCount!=1)continue;
   var key=m.name;
   if(!(key.StartsWith("48|arch-0|",StringComparison.Ordinal)||
        key.StartsWith("48|arch-1|",StringComparison.Ordinal)||
        key.StartsWith("78|lintel-exposed|",StringComparison.Ordinal)||
        key.StartsWith("84|Осыпь фасадов|",StringComparison.Ordinal)||
        key.StartsWith("92|Торцы 2:35|",StringComparison.Ordinal)))continue;
   if(!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||
      r.isPartOfStaticBatch||f.GetComponent<Collider>())continue;
   var p=m.vertices;int count=0;
   var tr=f.transform.localToWorldMatrix;var inv=tr.inverse;
   for(int i=0;i<p.Length;i++){
    V v=tr.MultiplyPoint3x4(p[i]);
    if(v.z> -31||v.y<4.04f||v.y>6.27f)continue;
    bool west=v.x< -29;
    float u=Mathf.Abs(v.x+(west?32.62f:25.45f))/(west?.51f:.245f);
    float h=Mathf.Abs(v.y-(west?5.15f:5.16f))/(west?.82f:.73f);
    float d=Mathf.Pow(u*u*u*u+h*h*h*h,.25f);
    if(d>=1.22f)continue;
    V radial=new V(v.x+15,0,v.z-5);float gap=radial.magnitude-42;
    if(gap<=-.047f||gap>.13f)continue;
    float t=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(1.22f,.77f,d));
    float setback=gap+.047f-.12f*(gap+.047f);
    p[i]=inv.MultiplyPoint3x4(v-radial.normalized*(setback*t));count++;
   }
   if(count==0)continue;
   var copy=Instantiate(m);copy.name=key;copy.hideFlags=HideFlags.DontSave;
   copy.vertices=p;copy.RecalculateNormals();copy.RecalculateTangents();copy.RecalculateBounds();
   owned.Add(copy);f.sharedMesh=copy;total+=count;
  }
  return total;
 }
 internal static string Install(GameObject root){
  MeshFilter bars=null,old=null; Material mortar=null;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   var mesh=f.sharedMesh;
   if(!mesh||!f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff)continue;
   switch(mesh.name){
    case "48|bent|cast":bars=f;break;
    case "73|failure-south-corner|cast":old=f;break;
    case "73|failure-south-corner|cement":mortar=r.sharedMaterial;break;
   }
  }
  if(!bars||!old||!mortar||bars.sharedMesh.vertexCount!=6970||old.sharedMesh.vertexCount!=2160)
   return $"P123 cage missing bars={bars!=null} old={old!=null} mortar={mortar!=null}";
  var owner=root.AddComponent<Rebar123>();
  var steel=new Faces();var slab=new Faces();
  int inset=owner.RecessOverlays(root);
  Color rust=new Color(.71f,.39f,.21f), iron=new Color(.58f,.48f,.39f);
  void Pier(float x,float h,float w,float height,int seed,bool main){
   slab.Exposure(x,h,w,height,seed);
   V P(float u,float y,float d)=>Wall(x+w*u,h+height*y,d);
   // Broken vertical steel and embedded ends, caught by the ties in front.
   steel.Bar(.014f,rust,P(-.41f,-1.12f,-.048f),P(-.41f,-.72f,.121f),
     P(-.41f,.59f,.121f),P(-.46f,.83f,.075f),P(-.46f,1.08f,-.046f));
   steel.Bar(.015f,iron,P(.37f,-1.08f,-.048f),P(.37f,-.72f,.121f),
     P(.37f,.09f,.121f),P(.36f,.25f,.176f),P(.49f,.41f,.331f),
     P(.74f,.43f,main?.49f:.36f));
   steel.Bar(.0135f,rust,P(.37f,1.12f,-.043f),P(.37f,.69f,.121f),
     P(.37f,.36f,.121f),P(.28f,.22f,.134f));
   if(main)steel.Bar(.014f,rust,P(.02f,1.14f,-.044f),P(.01f,.64f,.12f),
     P(.01f,-.26f,.12f),P(-.07f,-.39f,.203f),P(-.17f,-.67f,.304f));
   foreach(var row in new[]{-.54f,-.14f,.5f}){
    float slope=row<0?.021f:-.023f;
    steel.Bar(.009f,iron,P(-1.04f,row,-.045f),P(-.64f,row,.144f),
     P(.57f,row+slope,.144f),P(.79f,row+slope,.095f),P(.98f,row+slope,-.044f));
   }
  }
  Pier(-32.62f,5.15f,.51f,.82f,711,true);
  Pier(-25.45f,5.16f,.245f,.73f,39,false);
  var ironMesh=steel.Build(bars);var cementMesh=slab.Build(old);
  owner.owned.Add(ironMesh);owner.owned.Add(cementMesh);
  bars.sharedMesh=ironMesh;
  old.sharedMesh=cementMesh;old.GetComponent<MeshRenderer>().sharedMaterial=mortar;
  return $"P123 cage piers=2 bars={steel.rods} steel={ironMesh.vertexCount} spall={cementMesh.vertexCount} inset={inset}";
 }
}
