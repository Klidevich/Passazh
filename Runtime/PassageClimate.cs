using System;
using System.Threading.Tasks;
using EFT;
using EFT.Weather;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only the weather instance owned by this map may use this preset.
internal static class PassageClimate {
 internal static BepInEx.Logging.ManualLogSource Log;
 internal static bool attached;
 static bool observed;
 static int skipped;
 internal static void Awake(Harmony h, BepInEx.Logging.ManualLogSource log){
   Log=log;
   var type=AccessTools.TypeByName("DrakiaXYZ.Waypoints.Patches.DoorLinkPatch");
   if(type==null)return;
   var check=AccessTools.Method(type,"IsValidDoor",new[]{typeof(EFT.Interactive.Door),typeof(AICoversData)});
   if(check==null || check.ReturnType!=typeof(bool))return;
   h.Patch(check,prefix:new HarmonyMethod(typeof(PassageClimate),nameof(FilterDoor)));
   log.LogInfo("Waypoints door guard enabled for passazh without a voxel grid");
 }
 static bool FilterDoor(EFT.Interactive.Door __0,AICoversData __1,ref bool __result){
   if(!__0||!string.Equals(__0.gameObject.scene.name,"passazh",StringComparison.OrdinalIgnoreCase))return true;
   if(__1!=null && __1.Voxels!=null && __1.VoxelesArray!=null && __1.VoxelesArray.Length>0)return true;
   if(++skipped==1)Log.LogInfo("Passazh has no AI cells. Skipping Waypoints door links only for this scene.");
   __result=false;
   return false;
 }
 static WeatherController owner;
 static WeatherDebug original, local;
 static bool started, initialized;
 internal static bool Ready93=>started&&attached;
 static float reportAt;
 // Rainfall and the accumulated film on deferred surfaces have separate
 // lifetimes. The stock controller can enter a dry raid already soaked.
 static RainController rain101;
 static float priorFilm101, priorWater101, priorIntensity101;
 static WeatherController weather101;
 static WetRenderer surface101;
 static void ReleaseDry101(){
  if(weather101)weather101.MinLyingWater=priorWater101;
  if(surface101)surface101.Intensity=priorIntensity101;
  if(!WeatherController.Instance || WeatherController.Instance==weather101)
   RainController.Wetting=priorFilm101;
  weather101=null;rain101=null;surface101=null;
 }
 internal static void Dry101(){
  if(!Ready93||!owner||owner!=WeatherController.Instance||!owner.RainController||
     owner.gameObject.scene!=SceneManager.GetActiveScene())return;
  var rc=owner.RainController;
  var wet=rc._wetRenderer;
  if(!weather101||rain101!=rc||surface101!=wet){
   if(!ReferenceEquals(weather101,null))ReleaseDry101();
   weather101=owner;rain101=rc;surface101=wet;
   priorFilm101=RainController.Wetting;
   priorWater101=owner.MinLyingWater;
   priorIntensity101=wet?wet.Intensity:0f;
   Log.LogInfo($"[Passage101] dry start film={priorFilm101} water={priorWater101} renderer={priorIntensity101}");
  }
  owner.MinLyingWater=0f;
  if(RainController.Wetting!=0f)rc.SetWetting(0f);
  if(wet)wet.Intensity=0f;
 }
 // The SDK uses a very high cloud EV. Preserve the actual, possibly shared,
 // asset values so the next location gets exactly its own sky.
 static EFT.Rendering.Clouds.CloudLayer layer98;
 static float origExposure98;
 static void Restore98(){
  if(layer98!=null && layer98.LayerA!=null){
   layer98.LayerA.Exposure=origExposure98;

  }
  layer98=null;
 }
 static void Sky98(WeatherController w){
  if(!Ready93||!w.CloudController||!w.CloudController.IsInitialized)return;
  var s=w.CloudController.Settings;
  if(s==null||s.LayerA==null)return;
  if(layer98!=s){
   Restore98();layer98=s;
   origExposure98=s.LayerA.Exposure;
   Log.LogInfo("[Passage98] native cloud map EV="+origExposure98+" shadow="+s.ShadowMultiplier);
  }
  s.LayerA.Exposure=Mathf.Min(origExposure98,-.38f);

 }
 internal static bool Here(WeatherController w) => w && w.gameObject.scene.IsValid()
     && (string.Equals(w.gameObject.scene.name, "passazh", StringComparison.OrdinalIgnoreCase)
       || (attached && w==WeatherController.Instance && SceneManager.GetSceneByName("passazh").isLoaded));
 internal static void Apply(WeatherController w) {
  if(!Here(w) || w.WeatherDebug==null) return;
  if(owner!=w||local==null||w.WeatherDebug!=local) {
   original=w.WeatherDebug;
   owner=w;
   local=new WeatherDebug().Clone(original);
   w.WeatherDebug=local;
  }
  // The game maps cloudiness [-1,1] to [0,1] before the renderer's remap.
  local.CloudDensity=0f; // medium, 50% on the normalized weather scale
  Sky98(w);
  local.WindMagnitude=.15f;
  local.WindDirection=WeatherDebug.Direction.North;
  local.TopWindDirection=new Vector2(0f,.15f);
  local.Rain=0f;
  local.Fog=.016f;
  local.Temperature=9f;
  local.LightningThunderProbability=0;
  local.Enabled=true;
 }
 internal static void StartTime(GameWorld world) {
  var w=WeatherController.Instance;
  if(started||!world||(!attached&&!Here(w))) return;
  started=true;
  Apply(w);
  Tick(w);
 }
 internal static void Tick(WeatherController w) {
  if(!started||!Here(w))return;
  if(!observed){observed=true;Log.LogInfo("Weather owner "+w.gameObject.scene.name+" attached="+attached);}
  Apply(w);
  if(!started||!TODSkyProvider.IsAvailable||TODSkyProvider.Instance.CurrentTime==null)return;
  var clock=TODSkyProvider.Instance.CurrentTime.GameDateTime;
  if(clock==null)return;
  if(heldClock!=clock){
    ReleaseClock();
    heldClock=clock;
    previousMultiplier=clock.TimeFactorMod;
    initialTime=clock.Calculate();
    since=DateTime.UtcNow;
    initialized=false;
  }
  // Day Factory holds the solar cycle at 15.4719448 hours. Do not pause
  // Unity or the session timer, only this location's astronomical clock.
  var afternoon=initialTime.Date.AddHours(15).AddMinutes(28).AddSeconds(19);
  if(!initialized || clock.TimeFactorMod!=0f || clock.Calculate()!=afternoon){
    clock.TimeFactorMod=0f;
    clock.Reset(afternoon);
    initialized=true;
    Log.LogInfo("[Passage100] static day 15:28:19 weather=dry");
  }
  if(Time.realtimeSinceStartup>=reportAt) {
    reportAt=Time.realtimeSinceStartup+12f;
    var c=w.WeatherCurve;
    Log.LogInfo("[Passage92] actual "+clock.Calculate().ToString("HH:mm:ss")+" clouds="+c.Cloudiness+" rain="+c.Rain+" wind="+c.Wind.magnitude+" scene="+w.gameObject.scene.name);
  }
 }
 static GameDateTime heldClock;
 static DateTime initialTime,since;
 static float previousMultiplier;
 static void ReleaseClock(){
   if(heldClock==null)return;
   heldClock.TimeFactorMod=previousMultiplier;
   heldClock.Reset(initialTime.AddSeconds((DateTime.UtcNow-since).TotalSeconds*heldClock.TimeFactor*previousMultiplier));
   heldClock=null;
 }
 internal static void Clear(){
   if(!ReferenceEquals(weather101,null))ReleaseDry101();
   ReleaseClock();
   Restore98();
   if(owner && owner.WeatherDebug==local) owner.WeatherDebug=original;
   Log.LogInfo("Passazh unloaded. Ignored AI links "+skipped);
   attached=false;observed=false;skipped=0;owner=null;original=null;local=null;started=false;initialized=false;reportAt=0;
 }
 // Foliage and surfaces are autumn variants in the scene. The retail seasonal
 // material swapper has no lookup set for this addon.
 sealed class Autumn:SeasonsController.AbstractState,SeasonsController.IState {
   public Autumn(SeasonsController controller):base(controller,ESeasonStatus.Autumn,ESeason.Autumn){}
   public Task Run(){if(RainController!=null)RainController.SetupAutumn();return Task.CompletedTask;}
   public void SetupVisual(IWinterEventVisual visual){}
   public void StormStarted(IWinterEventVisual visual){}
 }
 [HarmonyPatch(typeof(SeasonsController),nameof(SeasonsController.CreateState))]
 internal static class Season {
  static bool Prefix(SeasonsController __instance,ref Task __result) {
   if(!Here(WeatherController.Instance))return true;
   var state=new Autumn(__instance);
   __instance._state=state;
   __result=state.Run();
   Log.LogInfo("[Passage92] season="+__instance.Season+" status="+__instance.Status);
   return false;
  }
 }
 [HarmonyPatch(typeof(GameWorld),nameof(GameWorld.OnGameStarted))]
 internal static class Clock {
   static void Postfix(GameWorld __instance){ StartTime(__instance); }
 }
}
