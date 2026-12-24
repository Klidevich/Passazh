using UnityEngine;

// Called once after both lamp builders and before District93 records fade
// powers. Keep the existing lenses, projection, reach and soft shadows.
internal static class Upper124 {
 internal static string Install(GameObject root){
  int cones=0,returns=0,windows=0;
  foreach(var lamp in root.GetComponentsInChildren<Light>(true)){
   if(lamp.type!=LightType.Spot)continue;
   string id;
   float direct,bounce;
   switch(lamp.name){
    // The landing lamp is low and close to the painted wall. Rect120
    // also scales its diffuse panel down below 2.5 units of cone power.
    case "Passage120 2:Л6 MainSpot":
     id="2:Л6";direct=1.08f;bounce=.15f;break;
    // The raised cutting room floor is 45 cm above the reference plane.
    // The steel work surface and pail are closer still.
    case "1:07-06":
     id=lamp.name;direct=2.35f;bounce=.24f;break;
    // The floor by the jack receives both the ceiling cone and panel.
    case "Passage120 1:29 MainSpot":
     id="1:29";direct=2.12f;bounce=.23f;break;
    // Both the window and the ceiling lamp reach the cashier's stool.
    // Keep the weak return and the daylight on the other windows intact.
    case "1:23-06":
     id=lamp.name;direct=2.55f;bounce=0f;break;
    case "Window120 ОК045|1:23|glass":
     lamp.intensity=Mathf.Min(lamp.intensity,.69f);
     windows++;continue;
    default:continue;
   }
   if(!lamp.transform.Find("Светильник"))continue;
   lamp.intensity=Mathf.Min(lamp.intensity,direct);
   cones++;
   // Fill lights are local children. Do not select unrelated room lights
   // or other storeys by position. District93 applies the final near gain.
   if(bounce<=0f)continue;
   var child=lamp.transform.Find("Fill120 "+id+" GI");
   if(!child||!child.TryGetComponent<Light>(out var fill)||fill.type!=LightType.Point)continue;
   fill.intensity=Mathf.Min(fill.intensity,bounce);
   returns++;
  }
  return $"Upper124 cones={cones}/4 returns={returns}/3 windows={windows}/1";
 }
}
