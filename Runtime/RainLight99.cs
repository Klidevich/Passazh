using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// One map-owned sun. Nothing is installed on UI cameras or on other levels.
[DefaultExecutionOrder(31700)]
public sealed class RainLight99:MonoBehaviour {
 public static int Probe;
 Light sun;
 float lookup;
 bool oldRange=false;
 readonly Actor127 actor=new Actor127();
 bool inventoryLogged;
 readonly List<Light> neighbours=new List<Light>();
 readonly List<float> saved=new List<float>();
 readonly Dictionary<Renderer,LightProbeUsage> preview=new Dictionary<Renderer,LightProbeUsage>();
 readonly List<Renderer> portraitParts=new List<Renderer>();
 Transform menuRoot;
 int portraitFrame;
 bool configured;
 static readonly Quaternion Day=FixedSky100.Rotation;
 static readonly Color Warm=new Color(1f,.796f,.600f,1f);
 void OnEnable(){
  // The scene can already supply baked probes while the level is being built.
  Camera.onPreCull+=Begin;
  foreach(var cam in Camera.allCameras)if(IsPortrait(cam))ProtectPreview(cam);
 }
 public void Setup(){
  actor.Setup(gameObject);
  foreach(var l in GetComponentsInChildren<Light>(true)){
   if(!l.enabled||l.type==LightType.Directional||l.shadows!=LightShadows.None)continue;
   if(l.range<1f)continue;
   neighbours.Add(l);saved.Add(l.range);
  }
  configured=true;
 }
 static bool IsPortrait(Camera cam){
  return cam && cam.cullingMask==(1<<19) &&
   (cam.name.StartsWith("Camera_timehascome",System.StringComparison.Ordinal)
    || cam.name.StartsWith("Camera_inventory",System.StringComparison.Ordinal));
 }
 void ProtectPreview(Camera cam){
  // The deployment model sits outside the probe volume. Check only its UI
  // hierarchy before each draw, including new equipment and re-enabled parts.
  portraitFrame=Time.frameCount;
  bool inventory=cam.name.StartsWith("Camera_inventory",System.StringComparison.Ordinal);
  string expected=inventory?"Common UI":"Menu UI";
  if(menuRoot && menuRoot.name!=expected)RestorePreview();
  if(!menuRoot){
   var root=cam.transform.root;
   if(root.name==expected)menuRoot=root;
   else{
    // Some UI setups keep the preview camera on a separate persistent root.
    foreach(var part in Object.FindObjectsOfType<SkinnedMeshRenderer>()){
     if(!part || part.gameObject.layer!=19 || part.transform.root.name!=expected)continue;
     menuRoot=part.transform.root;break;
    }
    if(!menuRoot)return;
   }
  }
  menuRoot.GetComponentsInChildren<Renderer>(false,portraitParts);
  foreach(var r in portraitParts){
   if(!r || r.gameObject.layer!=19 || (!(r is SkinnedMeshRenderer) && !(r is MeshRenderer)))continue;
   if(r.lightProbeUsage==LightProbeUsage.Off)continue;
   if(!preview.ContainsKey(r))preview.Add(r,r.lightProbeUsage);
   r.lightProbeUsage=LightProbeUsage.Off;
  }
  portraitParts.Clear();
  if(inventory&&!inventoryLogged&&preview.Count>0){
   Debug.Log("P126 inventory preview probes off="+preview.Count);
   inventoryLogged=true;
  }
 }
 void RestorePreview(){
  foreach(var item in preview)if(item.Key && item.Key.lightProbeUsage==LightProbeUsage.Off)item.Key.lightProbeUsage=item.Value;
  preview.Clear();menuRoot=null;
 }
 void LateUpdate(){
  // Raid readiness and closure of the deployment screen are independent.
  if((menuRoot || preview.Count>0) && Time.frameCount-portraitFrame>1)RestorePreview();
  if(!configured || !PassageClimate.Ready93)return;
  UpdateActor();
  ApplyDay();
 }
 void Begin(Camera cam){
  if(IsPortrait(cam)){ProtectPreview(cam);return;}
  if(!configured || !PassageClimate.Ready93 || !cam || cam.cameraType!=CameraType.Game)return;
  if(cam.orthographic||cam!=Camera.main)return;
  ApplyDay();
 }
 void UpdateActor(){
  var cam=Camera.main;
  if(!cam||cam.orthographic)return;
  var local=Comfort.Common.Singleton<EFT.GameWorld>.Instance?.MainPlayer;
  // EFT keeps the current weapon in its own container, separate from the hands.
  var controller=local?local.HandsController:null;
  var item=controller!=null&&!controller.Destroyed?controller.ControllerGameObject:null;
  actor.Update(local&&Probe!=127?local.GetComponent<Transform>():null,item?item.transform:null,cam);
 }
 void ApplyDay(){
  if(SceneManager.GetActiveScene().handle!=gameObject.scene.handle)return;
  PassageClimate.Dry101();
  if(!sun && Time.unscaledTime>=lookup){
   lookup=Time.unscaledTime+1f;
   foreach(var l in Object.FindObjectsOfType<Light>()){
    if(!l || l.gameObject.scene!=gameObject.scene || l.type!=LightType.Directional || l.name!="Light" || l.transform.root.name!="SDK_Weather")continue;
    sun=l;break;
   }
   if(sun)Debug.Log("Passage100: Factory day lighting active");
  }
  if(!sun)return;
  // Do not fight the raid camera's live 60 m shadow distance every frame.
  if(RenderSettings.ambientMode!=AmbientMode.Flat)RenderSettings.ambientMode=AmbientMode.Flat;
  RenderSettings.ambientLight=new Color(.288f,.315f,.35f);
  RenderSettings.ambientIntensity=.6f;
  RenderSettings.reflectionIntensity=0;
  FixedSky100.Align(TOD_Sky.Instance);
  sun.transform.rotation=Day;
  sun.color=Warm;
  sun.cullingMask=-36176105;
  // Only the isolated review observer sets a nonzero probe.
  sun.shadows=Probe==6?LightShadows.Hard:Probe==7?LightShadows.None:LightShadows.Soft;
  sun.shadowResolution=LightShadowResolution.VeryHigh;
  sun.shadowBias=.02f;sun.shadowNormalBias=0;sun.shadowNearPlane=.2f;
  sun.shadowStrength=.97f;
  sun.intensity=Probe==2?0f:Probe==1?.226f:1.2f;
  Shader.SetGlobalVector("_CloudLight98",-(Day*Vector3.forward));
  if(oldRange==(Probe!=3))return;
  oldRange=Probe!=3;
  for(int i=0;i<neighbours.Count;i++){
   var l=neighbours[i];if(!l)continue;
   if(Probe==3){l.range=saved[i];continue;}
   float y=l.transform.position.y;
   float lower=y<0?-2.60f:y<4.2f?0f:y<8.88f?4.2f:8.9f;
   float dy=y-lower;
   if(dy>1.3f && dy<4.5f)l.range=Mathf.Min(l.range,dy+.085f);
  }
 }
 void OnDisable(){
  Camera.onPreCull-=Begin;
  actor.Restore();
  RestorePreview();
 }
 void OnDestroy(){
  for(int i=0;i<neighbours.Count;i++){var l=neighbours[i];if(l&&l.range!=saved[i])l.range=saved[i];}
  Probe=0;
 }
}
