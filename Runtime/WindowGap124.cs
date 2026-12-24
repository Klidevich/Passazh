using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// The internal observation window 2:08-01 is absent from windows47.tsv,
// so it did not receive any of the Returns105 jambs. No glass, wall,
// collider or neighbouring window is changed here.
internal sealed class WindowGap124 : MonoBehaviour {
 Mesh addition,combined;
 void OnDestroy(){
  if(addition)Destroy(addition);
  if(combined)Destroy(combined);
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<WindowGap124>(out var previous))return "WindowGap124 already installed";
  var owner=root.AddComponent<WindowGap124>();int fixedFrames=0;
  foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
   var src=f.sharedMesh;
   if(!src)continue;
   bool narrow=src.name=="ОК083|2:Г1|window";
   if(!narrow&&src.name!="2:08-01|2:08|window")continue;
   if(src.vertexCount!=(narrow?1092:1128)||src.subMeshCount!=1||!src.isReadable||
      !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||r.isPartOfStaticBatch)
    continue;
   var b=r.bounds;
   if((b.center-(narrow?new V(-31.095f,6.0795f,4.90f):new V(-10.25f,5.7545f,25))).sqrMagnitude>.000004f||
      (b.size-(narrow?new V(.192f,2.141f,.294f):new V(1.562f,.891f,.272f))).sqrMagnitude>.000009f)
    continue;
   var target=narrow?root.AddComponent<WindowGap124>():owner;
   target.Fit(f,src,narrow);fixedFrames++;
  }
  return $"WindowGap124 frames={fixedFrames} jambs={2*fixedFrames}";
 }
 void Fit(MeshFilter f,Mesh src,bool narrow){
  var vertices=new List<V>();
  var tex=new List<Vector2>();
  var colors=new List<Color32>();
  var indices=new List<int>();
  var toLocal=f.transform.worldToLocalMatrix;
  var center=narrow?new V(-31.095f,6.0915f,4.90f):new V(-10.25f,5.7665f,25f);
  void Add(V p,Color color,V normal){
   vertices.Add(toLocal.MultiplyPoint3x4(center+p));
   colors.Add(color);
   var tile=Mathf.Abs(normal.y)>.65f?new Vector2(p.x,p.z):
    Mathf.Abs(normal.x)>Mathf.Abs(normal.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);
   tex.Add(tile*1.35f+new Vector2(.51f,.28f));
  }
  void Face(V a,V b,V c,V d,Color color,bool tri=false){
   int n=vertices.Count;
   var normal=V.Cross(b-a,c-a).normalized;
   Add(a,color,normal);Add(b,color,normal);Add(c,color,normal);
   indices.Add(n);indices.Add(n+1);indices.Add(n+2);
   if(!tri){
    Add(d,color,normal);indices.Add(n);indices.Add(n+2);indices.Add(n+3);
   }
  }
  void Extrude(float x,float z,float width,float depth,float lo,float hi,float fillet,Color c){
   float a=width*.5f,b=depth*.5f;
   V Point(int i,float y){
    i%=8;
    float dx=i%4==0||i%4==3?a:a-fillet;
    float dz=i%4==1||i%4==2?b:b-fillet;
    return new V(x+(i<2||i>=6?dx:-dx),y,z+(i<4?dz:-dz));
   }
   for(int i=0;i<8;i++){
    var p=Point(i,lo);var q=Point(i+1,lo);
    var u=Point(i,hi);var v=Point(i+1,hi);
    Face(p,u,v,q,c);
    Face(new V(x,lo,z),p,q,p,c,true);
    Face(new V(x,hi,z),v,u,v,c,true);
   }
  }
  var paint=new Color(.58f,.57f,.50f);
  var lip=new Color(.44f,.42f,.37f);
  foreach(int side in new[]{-1,1}){
   if(narrow){
    // OK083. Frame ends at 46 mm and the return begins at 125 mm.
    Extrude(side*.087f,0,.090f,.214f,-1.061f,1.067f,.003f,paint);
    foreach(int face in new[]{-1,1})
     Extrude(side*.123f,face*.108f,.018f,.012f,-1.052f,1.06f,.002f,lip);
    continue;
   }
   // Frame occupies |X| .639..699, plaster starts at .810, wall surfaces
   // at Z +/-.103. Embed the core 5 mm into the frame and 10 mm into
   // plaster. Stop short of the exposed sill and cap projection.
   Extrude(side*.757f,0,.126f,.214f,-.436f,.444f,.003f,paint);
   foreach(int face in new[]{-1,1}){
    Extrude(side*.704f,face*.108f,.023f,.013f,-.428f,.438f,.002f,lip);
    Extrude(side*.814f,face*.106f,.024f,.012f,-.431f,.441f,.002f,lip);
   }
  }
  addition=new Mesh{name="WindowGap124 jambs",hideFlags=HideFlags.DontSave};
  addition.SetVertices(vertices);addition.SetColors(colors);addition.SetUVs(0,tex);
  addition.SetTriangles(indices,0);addition.RecalculateNormals();
  addition.RecalculateTangents();addition.RecalculateBounds();
  combined=new Mesh{name=src.name,hideFlags=HideFlags.DontSave};
  combined.CombineMeshes(new[]{new CombineInstance{mesh=src},new CombineInstance{mesh=addition}},true,false);
  f.sharedMesh=combined;
 }
}
