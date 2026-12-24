using System;
using UnityEngine;
using System.Collections.Generic;

// Supplements the SDK's Day/Night, Wind and Rain beds. Never changes the
// listener, global mixer or other maps. All sources die with this scene.
public sealed class PassageSound99 : MonoBehaviour {
 sealed class Point99 {
  public AudioSource src;
  public AudioLowPassFilter filter;
  public float cutoff=20000;
  public float gain, target, retry;
  public int family;
 }
 readonly List<Point99> points=new List<Point99>();
 readonly List<AudioClip> made=new List<AudioClip>();
 readonly System.Random random=new System.Random(234177);
 AudioSource[] glass;
 int channel;
 float next;
 double Noise()=>random.NextDouble()*2-1;
 AudioClip Make(string name,int family,float seconds){
  const int hz=24000;
  var samples=new float[(int)(hz*seconds)];
  double low=0,slow=0,last=0;
  if(family==1||family==2){
   for(int i=0;i<samples.Length;i++){
    double t=(double)i/hz;
    double x=Noise();
    low=low*.932+x*.068;slow=slow*.991+low*.009;
    double wave=(.65+.21*Math.Sin(2*Math.PI*t/seconds)+.14*Math.Sin(4*Math.PI*t/seconds));
    samples[i]=(float)((family==1?(low-slow)*1.46:(x-last)*.047+low*.19)*wave);
    last=x;
   }
  }
  int pulses=family==0?36:family==2?465:family==3?11:family==4?3:0;
  for(int j=0;j<pulses;j++){
   var start=family==0?(int)(Math.Pow(random.NextDouble(),2)*hz*.48):random.Next(samples.Length);
   double pitch=family==0?1900+2700*random.NextDouble():family==4?102+61*random.NextDouble():490+random.NextDouble()*870;
   double decay=family==0?34:family==2?111:family==4?4.7:24;
   double strength=(family==0?.165:family==2?.048:.26)*(.51+random.NextDouble()*.49);
   int ticks=Math.Min((int)(7*hz/decay),samples.Length);
   for(int n=0;n<ticks;n++){
    double t=(double)n/hz;
    double phase=2*Math.PI*pitch*t*(family==4?1+.047*Math.Sin(t*19):family==3?1+2.7*t:1);
    double y=Math.Sin(phase)+.39*Math.Sin(phase*1.78)+.17*Noise();
    int k=(start+n)%samples.Length;
    samples[k]+=(float)(y*Math.Min(1,t*900)*Math.Exp(-decay*t)*strength);
   }
  }
  for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Clamp(samples[i],-.94f,.94f);
  var clip=AudioClip.Create("Passage99 "+name,samples.Length,1,hz,false);
  clip.SetData(samples,0);made.Add(clip);return clip;
 }
 AudioSource Source(AudioClip clip,Vector3 position,float max){
  var obj=new GameObject(clip.name);obj.transform.SetParent(transform,false);obj.transform.position=position;
  var src=obj.AddComponent<AudioSource>();src.clip=clip;src.playOnAwake=false;src.volume=0;
  src.spatialBlend=1;src.spread=12;src.dopplerLevel=0;src.rolloffMode=AudioRolloffMode.Linear;
  var lp=obj.AddComponent<AudioLowPassFilter>();lp.cutoffFrequency=20000;lp.lowpassResonanceQ=1;
  src.minDistance=1.25f;src.maxDistance=max;src.priority=186;
  return src;
 }
 int lastFrame=-1;
 public Vector3 Ear99 {get; private set;}
 public void Setup(){
  Camera.onPreCull+=Before99;
 }
 void Update(){
  if(!PassageClimate.Ready93||AudioListener.pause||!Camera.main)return;
  if(glass==null)Build();
  foreach(var p in points){
   var s=p.src;
   if(!s || !s.isActiveAndEnabled)continue;
   float factor=1-Mathf.Exp(-Time.unscaledDeltaTime*8);
   s.volume=Mathf.Lerp(s.volume,p.target,factor);
   if(Mathf.Abs(p.cutoff-p.filter.cutoffFrequency)>4)
    p.filter.cutoffFrequency=Mathf.Exp(Mathf.Lerp(Mathf.Log(p.filter.cutoffFrequency),Mathf.Log(p.cutoff),factor));
   if(p.target>0 && !s.isPlaying && Time.unscaledTime>=p.retry && s.clip && s.clip.loadState==AudioDataLoadState.Loaded){
    p.retry=Time.unscaledTime+.8f;
    s.time=Time.unscaledTime%s.clip.length;
    s.Play();
   }
   if(p.target==0 && s.volume<.001f && s.isPlaying)s.Stop();
  }
 }
 void Build(){
  var broken=Make("glass",0,.92f);glass=new AudioSource[3];
  for(int i=0;i<glass.Length;i++)glass[i]=Source(broken,Vector3.zero,13);
  var breeze=Make("draught",1,7.3f);
  var drip=Make("drip",3,11.8f);var creak=Make("beam",4,15.3f);
  void Place(AudioClip clip,int type,float x,float y,float z,float level,float radius){
   var s=Source(clip,new Vector3(x,y,z),radius);s.loop=true;
   s.pitch=.956f+(float)random.NextDouble()*.088f;
   points.Add(new Point99{src=s,gain=level,family=type,filter=s.GetComponent<AudioLowPassFilter>()});
  }
  Place(creak,4,-21.5f,7.6f,-7,.16f,10);
  Place(creak,4,-37.4f,7.8f,-14.5f,.14f,12);
  Place(creak,4,-57f,3.32f,51f,.18f,13);
  Place(breeze,1,-26.8f,5.9f,-13.6f,.19f,9);
  Place(breeze,1,-8.4f,5.7f,-3.3f,.21f,11);
  Place(breeze,1,-29.3f,1.96f,-33.5f,.18f,10);
  Place(drip,3,-23.18f,-1.7f,-22.3f,.18f,8);
  Place(drip,3,40.5f,-1.9f,12f,.15f,8);
  Place(drip,3,-39.2f,-1.77f,55.8f,.17f,11);
 }
 public void Shatter(Vector3 position){
  if(glass==null)return;
  var s=glass[channel++%glass.Length];s.transform.position=position;
  float transmission=Path104(Ear99,position,out float cutoff);
  s.GetComponent<AudioLowPassFilter>().cutoffFrequency=cutoff;
  s.pitch=.9f+(float)random.NextDouble()*.2f;s.volume=.42f*transmission;s.Play();
 }
 int obstacleMask;
 readonly RaycastHit[] hits104=new RaycastHit[16];
 // Small aperture at the source. A difference in elevation alone does
 // not imply a ceiling (e.g. stairwells, balconies and the courtyard).
 float Path104(Vector3 ear,Vector3 position,out float cutoff){
  if(obstacleMask==0)obstacleMask=LayerMask.GetMask("Terrain","HighPolyCollider","LowPolyCollider");
  var delta=position-ear;
  if(delta.sqrMagnitude<.36f){cutoff=20000;return 1;}
  var right=Vector3.Cross(Vector3.up,delta);
  right=right.sqrMagnitude<.0001f?Vector3.right:right.normalized;
  var up=Vector3.Cross(delta.normalized,right);
  float blocked=0,slabs=0;
  for(int j=0;j<5;j++){
   var ray=delta+(j==0?Vector3.zero:j==1?right*.31f:j==2?-right*.31f:j==3?up*.21f:-up*.21f);
   int n=Physics.RaycastNonAlloc(ear,ray.normalized,hits104,ray.magnitude-.21f,obstacleMask,QueryTriggerInteraction.Ignore);
   if(n==0)continue;
   float weight=j==0?.4f:.15f;
   blocked+=weight;
   if(Mathf.Abs(ray.y)<1.85f)continue;
   for(int k=0;k<n;k++){
    var h=hits104[k];
    if(Mathf.Abs(h.normal.y)<.8f||Mathf.Abs(h.point.y-ear.y)<.48f)continue;
    slabs+=weight;break;
   }
  }
  cutoff=20000*Mathf.Pow(.11f,blocked)*Mathf.Pow(.42f,slabs);
  return Mathf.Pow(.34f,blocked)*Mathf.Pow(.32f,slabs);
 }
 void Before99(Camera cam){
  if(!PassageClimate.Ready93 || !cam || cam.cameraType!=CameraType.Game || cam.orthographic || cam!=Camera.main || lastFrame==Time.frameCount)return;
  lastFrame=Time.frameCount;
  if(Time.unscaledTime>=next){
   next=Time.unscaledTime+.10f;
   var ear=cam.transform.position;Ear99=ear;
   var wet=Mathf.Clamp01(Shader.GetGlobalFloat("_PassazhRain")*2.35f);
   var dry=Roof92.Dry(ear);
   foreach(var p in points){
    var delta=p.src.transform.position-ear;
    var d=delta.magnitude;
    if(d>=p.src.maxDistance){p.target=0;continue;}
    float transmission=Path104(ear,p.src.transform.position,out p.cutoff);
    p.target=p.gain*transmission*(p.family==2?wet*(dry?.37f:1f):p.family==3?.6f+.4f*wet:1f);
   }
  }
 } 
 void OnDestroy(){Camera.onPreCull-=Before99;foreach(var c in made)if(c)Destroy(c);}
}
