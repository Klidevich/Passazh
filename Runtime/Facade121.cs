using System;
using System.Collections.Generic;
using UnityEngine;

// Keep the later decorative spalls against the curved wall like the three
// relief meshes in Facade114/115. Several meshes also contain other facades.
// Edit only the south-facing vertices, before shadow and depth batching.
internal sealed class Facade121 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){
  foreach(var mesh in owned)if(mesh)Destroy(mesh);
 }
 // Only the visual crown of the birch at the left bay. As in LocalScenes
 // for the opposite tree, preserve the trunk, physical contact and root.
 // Work in world space because imported tree axes differ between species.
 string FitBirch(GameObject root){
  var host=root.transform.Find("Локальная библиотека EFT/s:30-04 · birch02");
  if(!host || (host.position-new Vector3(-22.6f,0f,-37.6f)).sqrMagnitude>.0004f)
   return "birch04=unavailable";
  var pose=host.Find("pose");
  var f=pose?pose.GetComponentInChildren<MeshFilter>():null;
  if(!f || !f.sharedMesh || !f.sharedMesh.isReadable || f.sharedMesh.name!="birch02_LOD0" ||
     !f.TryGetComponent<MeshRenderer>(out var r) || !r.enabled || r.isPartOfStaticBatch)
   return "birch04=unexpected";
  var src=f.sharedMesh;
  var points=src.vertices;
  var mat=f.transform.localToWorldMatrix;
  var inv=f.transform.worldToLocalMatrix;
  int adjusted=0,inside=0;
  var behind=new bool[points.Length];
  var across=new Vector3(.98445f,0f,-.17564f);
  float before=99f,after=99f;
  for(int i=0;i<points.Length;i++){
   var w=mat.MultiplyPoint3x4(points[i]);
   if(w.y<1.3f || w.y>11.5f)continue;
   // Opening the narrow bays must not bring the leaf cards previously
   // clipped behind the masonry into the foreground. Trim the lateral
   // tips of this crown only, leaving the central stem and root unchanged.
   float side=Vector3.Dot(w-host.position,across);
   var originalRadial=new Vector3(w.x+15f,0f,w.z-5f);
   behind[i]=originalRadial.magnitude<42.22f&&w.y<9.5f&&w.y>=1.6f;
   float trim=Mathf.Max(0f,Mathf.Abs(side)-.35f)*.38f*
     Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(2.5f,5.6f,w.y))*
     Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(11.5f,8.9f,w.y));
   if(trim>0f){
    w-=Mathf.Sign(side)*trim*across;
    points[i]=inv.MultiplyPoint3x4(w);
   }
   var radial=new Vector3(w.x+15f,0f,w.z-5f);
   float gap=radial.magnitude-42f;
   if(gap>=1.13f)continue;
   // At the seam the derivative is 1. The trunk's clearance is 1.27 m.
   float weight=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(1.3f,1.6f,w.y))*
                Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(11.5f,9.5f,w.y));
   float next=.51f+.62f*Mathf.Exp((gap-1.13f)/.62f);
   float shift=(next-gap)*weight;
   if(shift<=0f)continue;
   if(w.y>=1.6f && w.y<=8.85f){
    before=Mathf.Min(before,gap);
    after=Mathf.Min(after,gap+shift);
    if(gap<0f)inside++;
   }
   points[i]=inv.MultiplyPoint3x4(w+radial.normalized*shift);
   adjusted++;
  }
  if(adjusted==0)return "birch04=clear";
  // A transient renderer instance is needed because the same source mesh
  // is shared by other birches on the map. Retain all foliage attributes.
  var crown=Instantiate(src);
  owned.Add(crown);
  crown.name=src.name;
  crown.vertices=points;
  int retired=0;
  for(int s=0;s<src.subMeshCount;s++){
   var tris=src.GetTriangles(s);
   int n=0;
   for(int j=0;j<tris.Length;j+=3){
    if(behind[tris[j]]&&behind[tris[j+1]]&&behind[tris[j+2]]){retired++;continue;}
    tris[n++]=tris[j];tris[n++]=tris[j+1];tris[n++]=tris[j+2];
   }
   if(n==tris.Length)continue;
   Array.Resize(ref tris,n);
   crown.SetTriangles(tris,s,false);
  }
  crown.RecalculateBounds();
  f.sharedMesh=crown;
  return $"birch04={adjusted} inside={inside} gap={before:F3}->{after:F3} clippedTriangles={retired}";
 }
 static bool Relief(string key){
  switch(key){
   case "47|break-1:33|brick":
   case "47|break-1:33|cement":
   case "47|break-1:34|brick":
   case "47|break-1:34|cement":
   case "47|break-2:33|brick":
   case "47|break-2:33|cement":
   case "48|arch-4|brick":
   case "48|arch-4|cement":
   case "63|edge-arch-0|cement":
   case "63|edge-arch-1|cement":
   case "63|edge-arch-2|cement":
   case "63|edge-arch-4|cement":
   case "73|failure-south-lintel|cement":
   case "73|failure-south-corner|cement":
   case "73|failure-south-bay|cement":
   case "78|lintel-exposed|brick":
   case "78|lintel-exposed|lime":
   case "78|lintel-exposed|cement":
    return true;
   default:
    // The three actual holes in the front elevation. Limit this to
    // fragments on the rim, excluding the metal ties, window and wall.
    if(!key.StartsWith("92|",StringComparison.Ordinal))return false;
    var parts=key.Split('|');
    if(parts.Length!=3)return false;
    switch(parts[1]){
     case "Торцы 2:33":case "Торцы 2:34":case "Торцы 2:35":
     case "Выкрашивание 2:33":case "Выкрашивание 2:34":case "Выкрашивание 2:35":
      return parts[2]=="brick"||parts[2]=="cement"||parts[2]=="lime"||parts[2]=="rust";
     default:return false;
    }
  }
 }
 // Each front quad of the broken lintels is ONE brick. Its original
 // metre-based UVs repeated up to 3.6 courses across the face. Keep
 // the bed and left edge, using the stagger of the 512 x 512 clay atlas.
 // Chips92 cuts through the old Site78 mesh and also keeps unrelated
 // elevations. Find intact pairs of triangles by index, since the cut
 // fragments at the end of the buffer need not have four vertices.
 static int FitLintelFaces(Mesh copy,Transform tr,Vector3[] points){
  var uv=copy.uv;
  var normals=copy.normals;
  var tint=copy.colors32;
  if(uv.Length!=points.Length||normals.Length!=points.Length||tint.Length!=points.Length)return 0;
  var tris=copy.GetTriangles(0);
  int faces=0;
  for(int j=0;j+5<tris.Length;j+=3){
   int i=tris[j],b=tris[j+1],c=tris[j+2],d=tris[j+5];
   if(tris[j+3]!=i||tris[j+4]!=c)continue;
   var w=tr.TransformPoint(points[i]);
   if(w.x< -34.5f||w.x> -21f||w.z> -31f||tr.TransformDirection(normals[i]).z> -.68f)continue;
   var size=uv[c];
   if(size.x<.08f||size.x>.25f||size.y<.025f||size.y>.08f||
      uv[i]!=Vector2.zero||uv[b]!=new Vector2(size.x,0f)||uv[d]!=new Vector2(0f,size.y))continue;
   // Alternate rows have the same bond. Leave the far edge inside
   // the clay, and retain the original scale on partially broken faces.
   float u=16.95f+32f*(tint[i].r%15);
   float v=(1+tint[i].g%23)*(512f/24f)-.34f;
   float du=Mathf.Min(28.5f,size.x*145f),dv=Mathf.Min(8.6f,size.y*134f);
   uv[i]=new Vector2(u,v)/512f;
   uv[b]=new Vector2(u+du,v)/512f;
   uv[c]=new Vector2(u+du,v+dv)/512f;
   uv[d]=new Vector2(u,v+dv)/512f;
   faces++;
   j+=3;
  }
  if(faces>0)copy.uv=uv;
  return faces;
 }
 internal static string Install(GameObject root){
  if(root.GetComponent<Facade121>())return "P121 facade already fitted";
  var owner=root.AddComponent<Facade121>();
  int boards=0,moved=0,skipped=0,rims=0,lintelFaces=0;
  float peak=0f;
  var block=new MaterialPropertyBlock();
  foreach(var filter in root.GetComponentsInChildren<MeshFilter>()){
   var src=filter.sharedMesh;
   if(!src)continue;
   string key=src.name;
   bool board=key.StartsWith("48|glass-",StringComparison.Ordinal)&&key.EndsWith("|board",StringComparison.Ordinal);
   if(!board&&!Relief(key))continue;
   if(!filter.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.isPartOfStaticBatch||
      !r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Faceted"||filter.GetComponent<Collider>()){
    skipped++;continue;
   }
   if(board){
    var c=r.bounds.center;
    if(c.z> -31f||Mathf.Abs(c.x+15f)>21f||Mathf.Abs(new Vector2(c.x+15f,c.z-5f).magnitude-42f)>.55f)continue;
    r.GetPropertyBlock(block);
    block.SetFloat("_Role28",-2f);
    r.SetPropertyBlock(block);
    boards++;
    continue;
   }
   if(!src.isReadable||src.subMeshCount!=1){skipped++;continue;}
   var p=src.vertices;
   var tr=filter.transform;
   bool wire=key.EndsWith("|rust",StringComparison.Ordinal);
   int count=0;
   for(int i=0;i<p.Length;i++){
    var w=tr.TransformPoint(p[i]);
    if(w.x< -34.5f||w.x> -2.5f||w.z> -31f||w.y<.4f||w.y>8.7f)continue;
    Vector2 radial=new Vector2(w.x+15f,w.z-5f);
    float radius=radial.magnitude;
    if(radius<=42.012f||radius>42.45f)continue;
    // The broken rods project a little past the masonry. Do not flatten
    // the ties at their attachment or change the silhouette of the hole.
    float offset=wire?Mathf.Max(0f,radius-42.052f)*.53f:(radius-42.012f)*.72f;
    if(offset<=0f)continue;
    peak=Mathf.Max(peak,offset);
    w.x-=radial.x*(offset/radius);
    w.z-=radial.y*(offset/radius);
    p[i]=tr.InverseTransformPoint(w);
    count++;
   }
   if(count==0)continue;
   var copy=Instantiate(src);
   owner.owned.Add(copy);
   copy.name=key;
   copy.vertices=p;
   if(key=="47|break-1:34|brick"||key=="78|lintel-exposed|brick")
    lintelFaces+=FitLintelFaces(copy,tr,p);
   copy.RecalculateBounds();
   copy.RecalculateNormals();
   copy.RecalculateTangents();
   filter.sharedMesh=copy;
   if(key.StartsWith("92|",StringComparison.Ordinal))rims++;
   if(key=="48|arch-4|brick"){
    // The same 247 x 86 mm units as arches 0..2, on the right of the sign.
    r.GetPropertyBlock(block);
    block.SetFloat("_Role28",-1f);
    block.SetFloat("_Wear28",.4f);
    r.SetPropertyBlock(block);
   }
   moved+=count;
  }
  return $"P121 facade overlays={owner.owned.Count} moved={moved} peak_mm={peak*1000f:F1} boards={boards} skipped={skipped} rims={rims} {owner.FitBirch(root)} lintelFaces={lintelFaces}";
 }
}
