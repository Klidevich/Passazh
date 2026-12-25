using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using BepInEx;
using Newtonsoft.Json;
using Object=UnityEngine.Object;

[Serializable] internal sealed class Slot10 {public string code="",name="",room="";public Vector3 at=Vector3.zero;public float yaw=0;}
[Serializable] internal sealed class Layout10 {public Slot10[] props=Array.Empty<Slot10>();}
internal sealed class PassageRoot {
 public GameObject go;
 public Transform transform=>go.transform;
 public Layout10 Data;
 public T[] GetComponentsInChildren<T>()=>go.GetComponentsInChildren<T>(true);
}
internal static partial class LocalLibrary {
 internal static string dir=>Path.GetDirectoryName(typeof(LocalLibrary).Assembly.Location);
 internal static string auditDir=>Path.Combine(dir,"audit");
 static bool Diagnostics=>Directory.Exists(auditDir);
 static string stock=>Path.Combine(Application.streamingAssetsPath,"Windows");
 static readonly List<AssetBundle> owned=new List<AssetBundle>();
 static readonly Dictionary<string,Shader> shaders=new Dictionary<string,Shader>();
 static Shader Lookup(string key){
  var s=shaders.TryGetValue(key,out var v)?v:Shader.Find(key);
  if(!s||!s.isSupported)throw new InvalidOperationException("Unsupported shader "+key);
  return s;
 }
 static float Num(string s)=>float.Parse(s,CultureInfo.InvariantCulture);
 internal static void Attach(GameObject go){
  var index=go.transform.Find("PassageMaterialIndex");
  if(index)foreach(var m in index.GetComponent<MeshRenderer>().sharedMaterials)if(m&&m.shader)shaders[m.shader.name]=m.shader;
  var layout=JsonConvert.DeserializeObject<Layout10>(File.ReadAllText(Path.Combine(dir,"placement.json")));
  var start=Time.realtimeSinceStartup;
  var data=new PassageRoot{go=go,Data=layout};
  var found=ApplyStock(data);
  Debug.Log("PASSAGE_LIVE props="+found+" localShaders="+shaders.Count+" ms="+((Time.realtimeSinceStartup-start)*1000f).ToString("F0"));
 }
 internal static void Release(){
  Returns105.Release();
  Props121.Release();
  foreach(var mat in shared97.Values)if(mat)Object.Destroy(mat);
  shared97.Clear();
  Clear63();
  linkSet?.Dispose();linkSet=null;
  if(loose)Object.Destroy(loose);loose=null;
  foreach(var m in adapt8.Values)if(m)Object.Destroy(m);
  adapt8.Clear();shaders.Clear();
  foreach(var ab in owned)if(ab)ab.Unload(false);
  open8.Clear();owned.Clear();
 }
}
[BepInPlugin("local.passage.runtime","Passage Runtime","0.5.2")]
public sealed class PassagePlugin:BaseUnityPlugin {
 readonly HarmonyLib.Harmony climate=new HarmonyLib.Harmony("local.passage.runtime.climate92");
 int attached=-1;
 PassageWeatherDriver92 driver;
 public static float SurfaceScale92=.415f, CellarScale92=.222f, FillScale92=1f;
 static readonly int Response92=Shader.PropertyToID("_PassazhResponse92");
 void Awake(){
  climate.CreateClassProcessor(typeof(PassageExitNames)).Patch();
  climate.CreateClassProcessor(typeof(PassageClimate.Season)).Patch();
  climate.CreateClassProcessor(typeof(PassageClimate.Clock)).Patch();
  climate.CreateClassProcessor(typeof(FixedSky100)).Patch();
  PassageClimate.Awake(climate,Logger);
  SceneManager.sceneLoaded+=Loaded;SceneManager.sceneUnloaded+=Unloaded;
  Logger.LogInfo("Passazh ready");
 }
 void Loaded(Scene sc,LoadSceneMode mode){
  if(attached!=-1||!sc.isLoaded||!sc.name.Equals("passazh",StringComparison.OrdinalIgnoreCase))return;
  var root=sc.GetRootGameObjects().FirstOrDefault(o=>o.name=="Passazh");
  if(!root){Logger.LogWarning("No Passazh root");return;}
  attached=sc.handle;PassageClimate.attached=true;
  Logger.LogInfo("Scene weather driver handle="+sc.handle);
  driver=root.AddComponent<PassageWeatherDriver92>();driver.owner=this;
  try{
   var rainLight99=root.AddComponent<RainLight99>();
   root.AddComponent<PassageDoorways128>();
   Roof92.Load();
   spills=File.ReadLines(Path.Combine(LocalLibrary.dir,"wet63.tsv")).Select(line=>{
    var f=line.Split('\t').Select(v=>float.Parse(v,CultureInfo.InvariantCulture)).ToArray();
    return new Bounds(new Vector3(f[0],f[1],f[2]),new Vector3(f[3],f[4],f[5]));}).ToArray();
   LocalLibrary.Attach(root);
   Logger.LogInfo(Models126.Install(root));
   Logger.LogInfo(Facade121.Install(root));
   Logger.LogInfo(YardBrick123.Install(root));
   Logger.LogInfo(Rebar123.Install(root));
   Logger.LogInfo(Facade124.Install(root));
   Logger.LogInfo(Props121.Install(root));
   Logger.LogInfo(YardCargo123.Install(root));
   Logger.LogInfo(Wash121.Install(root));
   Logger.LogInfo(Interior121.Install(root));
   Logger.LogInfo(Props122.Install(root));
   Logger.LogInfo(Equipment122.Install(root));
   Logger.LogInfo(Props124.Install(root));
   Logger.LogInfo(Items125.Install(root));
   Logger.LogInfo(Furniture125.Install(root));
   Logger.LogInfo(Street125.Install(root));
   Logger.LogInfo(Utility125.Install(root));
   Logger.LogInfo(Pallets125.Install(root));
   Logger.LogInfo(Fittings125.Install(root));
   Logger.LogInfo(Curtain125.Install(root));
   var details122=root.GetComponent<Props122>();
   details122.Report=message=>Logger.LogInfo(message);
   details122.Check("created");
   Logger.LogInfo(Returns105.Create(root));
   Logger.LogInfo(WindowGap124.Install(root));
   Logger.LogInfo(GalleryGap124.Install(root));
   Logger.LogInfo(FrameStops124.Install(root));
   Logger.LogInfo(Walls126.Install(root));
   Logger.LogInfo(Windows126.Install(root));
   Logger.LogInfo(Structure127.Install(root));
   Logger.LogInfo(Props127.Install(root));
   Logger.LogInfo(Roof127.Install(root));
   Logger.LogInfo(Ground126.Install(root));
   Logger.LogInfo(Models126.Directory128(root));
   Logger.LogInfo(Sauna121.Install(root));
   Logger.LogInfo(Fixtures119.Install(root));
   Logger.LogInfo(Practical120.Install(root));
   Logger.LogInfo(Extra120.Install(root));
   Rect120.Install(root);
   Logger.LogInfo(Volume120.Install(root));
   Logger.LogInfo(Practical120.Windows(root));
   Logger.LogInfo(Cellar124.Install(root));
   Logger.LogInfo(Upper124.Install(root));
   district93=new District93(root);Logger.LogInfo("Passazh local objects loaded, faded lights "+district93.FadedCount);
   Camera.onPreCull+=BeforeDistrict98;
   try {
    var started=Time.realtimeSinceStartup;
    shadow101=new StaticShadows101(root);
    Logger.LogInfo($"Passage101 static shadows {shadow101.Objects} into {shadow101.Cells} vertices {shadow101.Input}/{shadow101.Output} time {(Time.realtimeSinceStartup-started)*1000:F0} ms");
   }catch(Exception e){Logger.LogWarning("Passage101 keeping original shadow casters "+e);}
   grain102=Render97.Grain102();
   if(grain102)solid102=Render97.Solid102(root);
   Logger.LogInfo("Passage102 solid materials "+(solid102?.Count??0));
   visibility97=new Visibility97(root,shadow101?.Sources102());
   Logger.LogInfo("Passage108 simple="+(solid102?.Count(m=>m.IsKeywordEnabled("PASSAGE_SIMPLE108"))??0)+" "+visibility97.Summary+" "+shadow101?.SunStats);
   root.AddComponent<PassageSound99>().Setup();
   rainLight99.Setup();
   Logger.LogInfo("Passage109 "+Render97.Opaque?.Summary);
   PassagePane99.Register(root);
   Logger.LogInfo(edge116.Attach(root));
   int cleared120=0,probes120=0;
   foreach(var target in root.GetComponentsInChildren<Renderer>(true)){
    if(target.gameObject.scene!=sc)continue;
    if(target.lightmapIndex>=0&&target.lightmapIndex<65534)cleared120++;
    target.lightmapIndex=-1;target.realtimeLightmapIndex=-1;
    if(target.lightProbeUsage!=UnityEngine.Rendering.LightProbeUsage.Off)probes120++;
    target.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
   }
   Logger.LogInfo($"P120 cleared maps={cleared120} probes={probes120}");
   Logger.LogInfo(Render97.Prepare(root,Directory.Exists(LocalLibrary.auditDir)));
   details122.Check("batched");
  }
  catch(Exception e){Logger.LogError(e);}
 }
 District93 district93;
 System.Collections.Generic.List<Material> solid102;
 Texture2D grain102;
 StaticShadows101 shadow101;
 Visibility97 visibility97;
 WetFloor48 wet;
 Bounds[] spills;
 double refresh;
 readonly Gallery116 edge116=new Gallery116();
 readonly Lens116 lens116=new Lens116();
 // Visibility must be correct on the first frame after crossing a doorway
 // or switching cameras, independently of the slower weather updates.
 void BeforeDistrict98(Camera eye){
  if(eye)lens116.BeforeCull(eye);
  if(eye && eye.cameraType==CameraType.Game && !eye.orthographic && eye==Camera.main){
   district93?.Tick(eye);
   Rect120.Tick(eye);
  }
 }
 internal void Refresh92(){
  if(attached== -1||Time.realtimeSinceStartupAsDouble<refresh)return;
  refresh=Time.realtimeSinceStartupAsDouble+.26;
  Shader.SetGlobalVector(Response92,new Vector4(1f,SurfaceScale92,CellarScale92,FillScale92));
  var cam=Camera.main;
  var status116=lens116.Apply(PassageClimate.Ready93?cam:null);
  if(status116!=null)Logger.LogInfo(status116);

  if(PassageClimate.Ready93&&cam&&cam.cameraType==CameraType.Game&&spills!=null&&(!wet||wet.gameObject!=cam.gameObject)){
   if(wet)Destroy(wet);
   wet=cam.gameObject.AddComponent<WetFloor48>();wet.allowReflection=false;wet.wetBounds=spills;
  }
  var sky=TOD_Sky.Instance;
  if(sky&&!PassageClimate.Ready93)Shader.SetGlobalVector("_CloudLight98",sky.SunDirection);
  var weather=EFT.Weather.WeatherController.Instance;
  PassageClimate.Tick(weather);
  float day=sky?Mathf.SmoothStep(0,1,Mathf.InverseLerp(-5f,14f,90f-sky.SunZenith)):.7f;
  Shader.SetGlobalFloat("_PassazhSky",day);
  Shader.SetGlobalFloat("_PassazhRain",0f);
 }
 void Unloaded(Scene sc){if(sc.handle==attached)Detach();}
 void Detach(){if(attached== -1)return;if(driver){driver.owner=null;Destroy(driver);}driver=null;refresh=0;
 Camera.onPreCull-=BeforeDistrict98;
  lens116.Clear();
  Volume120.Clear();
  Rect120.Clear();
  edge116.Dispose();
  Render97.Deck117=null;
  Render97.Opaque?.Dispose();Render97.Opaque=null;
  visibility97?.Dispose();visibility97=null;
 shadow101?.Dispose();shadow101=null;
 if(solid102!=null)foreach(var m in solid102)if(m){m.DisableKeyword("PASSAGE_SOLID102");m.DisableKeyword("PASSAGE_SIMPLE108");}
 solid102=null;
 if(grain102){
  if(Shader.GetGlobalTexture("_PassageGrain102")==grain102)Shader.SetGlobalTexture("_PassageGrain102",null);
  Destroy(grain102);grain102=null;
 }
 district93=null;Shader.SetGlobalVector("_CloudLight98",Vector4.zero);Shader.SetGlobalVector(Response92,Vector4.zero);Roof92.Clear();PassageClimate.Clear();if(wet){wet.enabled=false;Destroy(wet);}wet=null;spills=null;attached=-1;Shader.SetGlobalFloat("_PassazhRain",0);Shader.SetGlobalFloat("_PassazhSky",0);LocalLibrary.Release();Logger.LogInfo("Passazh detached");}
 void OnDestroy(){climate.UnpatchSelf();SceneManager.sceneLoaded-=Loaded;SceneManager.sceneUnloaded-=Unloaded;Detach();}
}
public sealed class PassageWeatherDriver92:MonoBehaviour{
 internal PassagePlugin owner;
 void LateUpdate(){if(owner)owner.Refresh92();}
}
