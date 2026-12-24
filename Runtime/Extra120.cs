using System;
using UnityEngine;
using UnityEngine.Rendering;

// Generated from extra120.tsv and the underside vertices of each zinc/top
// mesh in Layout.p8mesh. Yaw follows the clip pair. The last two columns
// point away from the nearest wall (or bisect a corner), in world XZ.
internal static class Extra120 {
 internal static string Install(GameObject root){
  Material glow=null;
  foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
   var mat=r.sharedMaterial;
   if(mat&&mat.name.Equals("Glow",StringComparison.OrdinalIgnoreCase)){glow=mat;break;}
  }
  if(!glow)return "P120 extra missing Glow";
  int mask=LayerMask.GetMask("Terrain","HighPolyCollider","LowPolyCollider");
  int lamps=0,fills=0,limited=0;
  Physics.SyncTransforms();
  void Add(string id,float x,float y,float z,float yaw,bool small,float dx,float dz){
   string name="Passage120 "+id+" MainSpot";
   if(root.transform.Find(name))return;
   var p=new Vector3(x,y,z);
   var inward=new Vector3(dx,0,dz).normalized;
   bool wall=inward.sqrMagnitude>.5f,basement=id.StartsWith("b:"),upper=id.StartsWith("2:");
   float floor=basement?-2.60f:upper?4.20f:0f;
   float ceiling=basement?-.16f:upper?8.74f:4.04f;
   bool narrow=id=="2:02";
   float span=narrow?1.32f:small?1.75f:2.28f;
   var node=new GameObject(name);
   var t=node.transform;
   t.SetParent(root.transform,false);
   var origin=p+inward*.064f-Vector3.up*.103f;
   t.SetPositionAndRotation(origin,Quaternion.LookRotation(Vector3.down+inward*.61f,Vector3.forward));
   if(id=="b:20"||id=="b:34"){
    var across=id=="b:20"?new Vector3(.66f,0f,.39f):Vector3.left*.70f;
    t.rotation=Quaternion.LookRotation(Vector3.down+across,Vector3.forward);
   }
   var lens=GameObject.CreatePrimitive(PrimitiveType.Cube);
   lens.name="Светильник";
   var collider=lens.GetComponent<Collider>();
   collider.enabled=false;UnityEngine.Object.Destroy(collider);
   lens.transform.SetParent(t,false);
   // Narrow lenses avoid the rear wall even on the suspended corner models.
   lens.transform.SetPositionAndRotation(p-Vector3.up*.009f,Quaternion.Euler(0f,yaw,0f));
   lens.transform.localScale=small?new Vector3(.476f,.035f,.206f):new Vector3(.638f,.035f,.208f);
   var renderer=lens.GetComponent<MeshRenderer>();
   renderer.sharedMaterial=glow;
   renderer.shadowCastingMode=ShadowCastingMode.Off;
   float drop=origin.y-floor;
   float reach=Mathf.Sqrt(drop*drop+span*span);
   var main=node.AddComponent<Light>();
   main.type=LightType.Spot;
   main.range=Mathf.Clamp(reach*1.52f,3.8f,6.65f);
   main.intensity=Mathf.Clamp(reach*reach*.339f,2.25f,4.65f)*(narrow?.71f:1f);
   main.spotAngle=narrow?65f:Mathf.Clamp(2f*Mathf.Rad2Deg*Mathf.Atan2(span,drop)+20f,88f,114f);
   main.innerSpotAngle=main.spotAngle*.46f;
   if(id=="b:13"||id=="b:25"){
    // Reach the outer aisle using the ceiling source. Do not move the
    // physical fitting, its up-light or the reflected light through a wall.
    var lensTransform=lens.transform;
    var at=lensTransform.position;var rot=lensTransform.rotation;
    var ray=id=="b:13"?new Vector3(-.24f,-1f,-.79f):new Vector3(-.42f,-1f,.23f);
    t.rotation=Quaternion.LookRotation(ray,Vector3.forward);
    lensTransform.SetPositionAndRotation(at,rot);
    main.range=id=="b:13"?5.18f:5.54f;
    main.spotAngle=id=="b:13"?101f:110f;
    main.innerSpotAngle=main.spotAngle*.46f;
   }
   main.color=basement?new Color(1f,.895f,.77f):new Color(1f,.899f,.758f);
   main.shadows=LightShadows.Soft;main.shadowStrength=1f;
   main.shadowBias=.01f;main.shadowNormalBias=.23f;main.shadowNearPlane=.085f;
   main.cullingMask&=~(1<<19);
   if(id=="b:04"){
    // The heat exchanger bank sits beyond the downlight cone. Use the
    // east end of this fixture and shield the spill from adjacent rooms.
    var reflector=new GameObject("Теплообменники • боковой отражатель");
    reflector.transform.SetParent(t,false);
    reflector.transform.position=origin+Vector3.right*.24f;
    reflector.transform.rotation=Quaternion.LookRotation(new Vector3(3,-1.06f,.87f));
    var side=reflector.AddComponent<Light>();
    side.type=LightType.Spot;side.range=5.65f;side.intensity=2.24f;
    side.color=main.color;side.spotAngle=91;side.innerSpotAngle=53;
    side.shadows=LightShadows.Soft;side.shadowNearPlane=.065f;
    side.shadowBias=.009f;side.shadowNormalBias=.21f;
    side.cullingMask=main.cullingMask;
   }
   lamps++;
   void Fill(string key,Vector3 centre,float radius,float gain,Color tint){
    if(Physics.Linecast(origin,centre,out var hit,mask,QueryTriggerInteraction.Ignore))
     centre=Vector3.Lerp(origin,hit.point,.52f);
    radius=Mathf.Min(radius,Mathf.Min(centre.y-floor,ceiling-centre.y)-.035f);
    if(wall)radius=Mathf.Min(radius,.10f+.68f*Vector3.Dot(centre-p,inward));
    if(radius>.02f&&Physics.CheckSphere(centre,radius,mask,QueryTriggerInteraction.Ignore)){
     limited++;
     float lo=0f,hi=radius;
     for(int j=0;j<7;j++){
      float mid=(lo+hi)*.5f;
      if(Physics.CheckSphere(centre,mid,mask,QueryTriggerInteraction.Ignore))hi=mid;
      else lo=mid;
     }
     radius=lo;
    }
    if(radius<.04f)return;
    var source=new GameObject("Fill120 "+id+" "+key);
    source.transform.SetParent(t,false);source.transform.position=centre;
    var point=source.AddComponent<Light>();
    point.type=LightType.Point;point.shadows=LightShadows.None;
    point.color=Color.Lerp(main.color,tint,.54f);
    point.intensity=gain*(narrow?.68f:1f);point.range=radius+(key=="GI"?Mathf.Min(.115f,radius*.14f):.028f);
    point.cullingMask=main.cullingMask;fills++;
   }
   Fill("Base",origin+inward*.40f-Vector3.up*.235f,.68f,.24f,new Color(1f,.85f,.67f));
   var reflected=p+inward*1.08f;
   reflected.y=floor+Mathf.Min(1.09f,drop*.45f);
   Fill("GI",reflected,1.04f,.34f,new Color(.91f,.81f,.71f));
  }
  Add("1:01",12f,3.24f,11.5f,0f,false,0f,0f);
  Add("1:02",-15f,3.24f,24.9f,0f,false,0f,0f);
  Add("1:04",-13.245f,2.21f,17.675f,90f,true,1f,0f);
  Add("1:29",16.917f,3.24f,-13.057f,0f,false,0f,0f);
  Add("1:33",-14.683f,3.24f,-31.383f,0f,false,0f,0f);
  Add("1:Л1",-52.25f,2.21f,-2.657f,168f,true,-0.208f,0.978f);
  Add("1:Л3",-0.243f,2.21f,-24.673f,64.2f,true,0.899f,0.438f);
  Add("1:Л4",-22.705f,2.66f,24.745f,0f,true,0.784f,-0.621f);
  Add("1:Л6",38.745f,2.21f,8.575f,90f,true,-1f,0f);
  Add("2:01",12f,7.44f,11.5f,0f,false,0f,0f);
  Add("2:02",-15f,7.44f,24.9f,0f,false,0f,0f);
  Add("2:13",11f,7.44f,15.4f,0f,false,0f,0f);
  Add("2:16",30f,7.44f,15.4f,0f,false,0f,0f);
  Add("2:19",-3f,7.44f,7.6f,0f,false,0f,0f);
  Add("2:24",30f,7.44f,7.6f,0f,false,0f,0f);
  Add("2:Л1",-59.911f,6.41f,-0.76f,78.7f,true,0f,0f);
  Add("2:Л2",-30.025f,6.41f,-25.223f,115.8f,true,-0.899f,0.438f);
  Add("2:Л3",9.58f,6.41f,-29.547f,63.8f,true,-0.053f,-0.999f);
  Add("2:Л5",7.745f,6.41f,15.075f,90f,true,-1f,0f);
  Add("2:Л6",35.7f,6.41f,5.255f,0f,true,0f,1f);
  Add("b:02",-15f,-0.32f,24.9f,0f,false,0f,0f);
  Add("b:04",-10.25f,-0.32f,15.4f,0f,false,0f,0f);
  Add("b:05",-19.75f,-0.32f,34f,0f,false,0f,0f);
  Add("b:07",-10.25f,-0.32f,34f,0f,false,0f,0f);
  Add("b:08",-10.25f,-0.32f,28f,0f,false,0f,0f);
  Add("b:09",-10.25f,-0.32f,21.5f,0f,false,0f,0f);
  Add("b:13",10.625f,-0.45f,17.745f,0f,true,0f,-1f);
  Add("b:15",24f,-0.32f,15.4f,0f,false,0f,0f);
  Add("b:16",31.5f,-0.32f,15.4f,0f,false,0f,0f);
  Add("b:17",38.5f,-0.32f,15.4f,0f,false,0f,0f);
  Add("b:18",44f,-0.32f,15.4f,0f,false,0f,0f);
  Add("b:20",5f,-0.32f,7.6f,0f,false,0f,0f);
  Add("b:21",12f,-0.32f,7.6f,0f,false,0f,0f);
  Add("b:22",18f,-0.32f,7.6f,0f,false,0f,0f);
  Add("b:24",30f,-0.32f,7.6f,0f,false,0f,0f);
  Add("b:25",43f,-0.32f,7.6f,0f,false,0f,0f);
  Add("b:28",-16.245f,-0.45f,43.097f,90f,true,1f,0f);
  Add("b:34",-26.621f,-0.32f,-26.927f,0f,false,0f,0f);
  Add("b:35",-20.131f,-0.32f,-24.097f,0f,false,0f,0f);
  Add("b:36",-20.906f,-0.32f,-28.494f,0f,false,0f,0f);
  Add("b:37",-6.053f,-0.32f,-22.534f,0f,false,0f,0f);
  Add("b:40",5.072f,-0.32f,-18.09f,0f,false,0f,0f);
  Add("b:Л2",-38.458f,-0.45f,-33.734f,33.7f,true,0.556f,0.831f);
  Add("b:Л3",3.239f,-0.45f,-31.813f,64.1f,true,0.899f,0.438f);
  Add("b:Л4",-22.745f,-0.45f,20.042f,90f,true,1f,0f);
  Add("b:Л5",2.3f,-0.45f,17.745f,0f,true,0.792f,-0.611f);
  Add("b:Л7",-47.255f,-0.45f,53.385f,90f,true,-1f,0f);
  return "P120 extra lamps="+lamps+" fills="+fills+" limited="+limited;
 }
}
