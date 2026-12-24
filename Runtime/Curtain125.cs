using UnityEngine;

// The sheer curtain in front of OK089 used nine faceted strips. Seen
// along the passage, three of the folds projected back onto themselves
// and applied the transparent blend several times to the same pixel.
internal sealed class Curtain125 : MonoBehaviour {
 Mesh fabric;
 void OnDestroy(){if(fabric)Destroy(fabric);}
 internal static string Install(GameObject root){
  if(root.GetComponent<Curtain125>())return "Curtain125 already installed";
  foreach(var f in root.GetComponentsInChildren<MeshFilter>()){
   if(!f.sharedMesh||f.sharedMesh.name!="46|2:Г2|voile"||
     !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||
     !r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Voile46")continue;
   var origin=new Vector3(-25.215f,6.42f,-14.53f);
   var local=f.transform.worldToLocalMatrix*Matrix4x4.TRS(origin,Quaternion.Euler(0,121,-7),Vector3.one);
   if((r.bounds.center-origin).sqrMagnitude>.04f)continue;
   const int U=72,V=22;
   var pos=new Vector3[(U+1)*(V+1)];
   var uv=new Vector2[pos.Length];
   var indices=new int[6*U*V];
   int w=0;
   for(int i=0;i<=U;i++){
    float u=i/(float)U;
    // Keep the original tear pattern, pins, lean and local width.
    float fall=.58f+.39f*Mathf.Abs(Mathf.Cos(9*u+origin.x));
    for(int j=0;j<=V;j++){
     float s=j/(float)V;
     int k=i*(V+1)+j;
     // Sample a single sheet at physical height. The torn hem only ends
     // each column, it must not stretch adjacent folds in depth.
     float drop=s*fall;
     float hang=.044f*drop*Mathf.Sin(6*u);
     float phase=17*u+drop;
     float depth=.0085f*Mathf.Sin(phase)-.069f*drop;
     float hem=.49f-drop;
     pos[k]=local.MultiplyPoint3x4(new Vector3(.81f*(u-.5f+hang),1.66f*hem,depth));
     uv[k]=new Vector2(u,s);
     if(i==U||j==V)continue;
     int next=k+V+1;
     indices[w++]=k;indices[w++]=next;indices[w++]=next+1;
     indices[w++]=k;indices[w++]=next+1;indices[w++]=k+1;
    }
   }
   var sheet=new Mesh{name=f.sharedMesh.name,hideFlags=HideFlags.DontSave};
   sheet.vertices=pos;sheet.uv=uv;sheet.triangles=indices;
   sheet.RecalculateNormals();sheet.RecalculateBounds();
   root.AddComponent<Curtain125>().fabric=sheet;
   f.sharedMesh=sheet;
   return $"Curtain125 sheets=1 triangles={indices.Length/3}";
  }
  return "Curtain125 sheets=0";
 }
}
