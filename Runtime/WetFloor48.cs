using UnityEngine;
using UnityEngine.Rendering;

// Only the active review camera needs a reflected view. The cut is horizontal in world space.
[ExecuteAlways, RequireComponent(typeof(Camera)), DisallowMultipleComponent]
public sealed class WetFloor48 : MonoBehaviour {
 public Bounds[] wetBounds;
 public bool allowReflection=true;
 public int passes {get;private set;}
 [System.NonSerialized] public bool full63=false;
 public float cut {get;private set;}
 public RenderTexture buffer=>image;
 static readonly int active=Shader.PropertyToID("_Passage48Active");
 static readonly int plane=Shader.PropertyToID("_Passage48Y");
 static readonly int reflected=Shader.PropertyToID("_Passage48Color");
 static readonly int project=Shader.PropertyToID("_Passage48VP");
 Camera mirror;
 RenderTexture image;
 readonly Plane[] frustum=new Plane[6];
 bool busy,armed;
 void Release(){
  if(!image)return;
  if(mirror)mirror.targetTexture=null;
  image.Release();Dispose(image);image=null;
 }
 static void Dispose(Object o){if(Application.isPlaying)Destroy(o);else DestroyImmediate(o);}
 void OnDisable(){ResetBindings();Release();if(mirror)Dispose(mirror.gameObject);mirror=null;}
 void OnPostRender()=>ResetBindings();
 void ResetBindings(){
  if(!armed)return;
  Shader.SetGlobalFloat(active,0);Shader.SetGlobalTexture(reflected,Texture2D.blackTexture);
  Shader.SetGlobalMatrix(project,Matrix4x4.identity);Shader.SetGlobalFloat(plane,0);armed=false;
 }
 float[] ranges63;
 Vector3 lastEye;
 bool history73;
 bool Choose(Camera eye,out float h){
  h=0;
  if(wetBounds==null||eye.orthographic)return false;
  var pos=eye.transform.position;
  GeometryUtility.CalculateFrustumPlanes(eye,frustum);
  float best=full63?44f*44f:27f*27f;
  bool useHistory=!full63&&image&&history73&&((lastEye-pos).sqrMagnitude<.3f);
  lastEye=pos;
  bool found=false;
  foreach(var box in wetBounds){
   float dy=pos.y-box.center.y;
   if(dy<.075f||dy>4.17f)continue;
   float cost=box.SqrDistance(pos)+Mathf.Abs(dy-1.6f)*8;
   if(useHistory&&Mathf.Abs(cut-box.center.y)<.085f)cost*=.66f;
   if(useHistory&&Mathf.Abs(cut-box.center.y)<.085f)cost*=.82f;
   if(cost>=best||!GeometryUtility.TestPlanesAABB(frustum,box))continue;
   // Reject occluded reflections when a wall or a solid slab hides the entire visible spill.
   if(!full63&&cost>6f&&Occluded63(pos,box))continue;
   h=Mathf.Round(box.center.y*10)*.1f+.018f;best=cost;found=true;
  }
  return found;
 }
 bool Occluded63(Vector3 pos,Bounds box){
  var c=box.center+Vector3.up*.04f;
  bool Blocked(Vector3 b){
   Vector3 d=b-pos;
   if(!Physics.Raycast(pos,d,out var hit,d.magnitude-.06f,1<<11,QueryTriggerInteraction.Ignore))return false;
   string k=hit.collider.name;
   return k=="wall"||k=="skin"||k=="floor"||k=="cap"||k=="concrete";
  }
  if(!Blocked(c))return false;
  var v=Vector3.Scale(box.extents,new Vector3(.91f,0,.91f));
  if(!Blocked(c+v)||!Blocked(c-v))return false;
  v.x=-v.x;return Blocked(c+v)&&Blocked(c-v);
 }
 void OnPreCull(){
  if(busy)return;
  ResetBindings();
  if(!allowReflection)return;
  var eye=GetComponent<Camera>();
  if(Roof92.Dry(eye.transform.position)){history73=false;return;}
  if(!Choose(eye,out var y)){history73=false;return;}
  history73=true;
  cut=y;
  if(!mirror){
   var tmp=new GameObject("Passage wet surface reflection",typeof(Camera));
   tmp.hideFlags=HideFlags.HideAndDontSave;
   mirror=tmp.GetComponent<Camera>();mirror.enabled=false;
  }
  var width=full63?Mathf.Clamp(eye.pixelWidth/2,128,704):Mathf.Clamp(eye.pixelWidth*3/8,128,512);
  var height=Mathf.Clamp(Mathf.RoundToInt(width/eye.aspect),96,768);
  if(!image||image.width!=width||image.height!=height){
   Release();
   image=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32){hideFlags=HideFlags.HideAndDontSave,
    name="Passage 63 water",useMipMap=true,autoGenerateMips=false,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
   image.Create();
  }
  mirror.CopyFrom(eye);mirror.enabled=false;mirror.targetTexture=image;
  mirror.rect=new Rect(0,0,1,1);mirror.allowMSAA=false;mirror.allowHDR=false;
  mirror.depthTextureMode=DepthTextureMode.None;mirror.useOcclusionCulling=false;
  if(!full63){
   // Omit distant loose clutter and structure in the low-pass reflection only.
   // Preserve the main camera's custom clipping for player and FX layers.
   if(ranges63==null)ranges63=eye.layerCullDistances;
   float radius63=y<-.5f?32f:y>3f&&y<8f?45f:78f;
   ranges63[0]=Mathf.Min(radius63,mirror.farClipPlane);
   ranges63[11]=Mathf.Min(radius63+19f,mirror.farClipPlane);
   mirror.layerCullSpherical=true;
   mirror.layerCullDistances=ranges63;
  }
  mirror.cameraType=CameraType.Reflection;mirror.renderingPath=RenderingPath.Forward;
  mirror.clearFlags=CameraClearFlags.SolidColor;
  mirror.backgroundColor=new Color(.666f,.716f,.738f,1);
  var flip=Matrix4x4.identity; flip.m11=-1;flip.m13=2f*y;
  var view=eye.worldToCameraMatrix*flip;
  var trans=eye.transform;var v=flip.MultiplyPoint(trans.position);
  mirror.transform.SetPositionAndRotation(v,Quaternion.LookRotation(flip.MultiplyVector(trans.forward),flip.MultiplyVector(trans.up)));
  mirror.worldToCameraMatrix=view;
  var up=view.MultiplyVector(Vector3.up).normalized;
  var cp=view.MultiplyPoint(new Vector3(0,y+.045f,0));
  // Use a stable camera projection. The reflection has no temporal resolve of its own.
  var clean=eye.nonJitteredProjectionMatrix;
  if(clean.m00!=0f && clean.m11!=0f)mirror.projectionMatrix=clean;
  var p=mirror.CalculateObliqueMatrix(new Vector4(up.x,up.y,up.z,-Vector3.Dot(cp,up)));
  mirror.projectionMatrix=p;
  var inverted=GL.invertCulling;
  try{
   busy=true;GL.invertCulling=!inverted;
   mirror.Render();
   image.GenerateMips();
   passes++;
  }finally{GL.invertCulling=inverted;busy=false;}
  armed=true;
  Shader.SetGlobalTexture(reflected,image);
  Shader.SetGlobalMatrix(project,p*view);
  Shader.SetGlobalFloat(plane,y);Shader.SetGlobalFloat(active,1);
 }
}
