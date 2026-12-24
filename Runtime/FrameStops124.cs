using System;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;

// Narrow vertical daylight leaks between the 20 mm glazing bead and
// 60 mm jamb. The two sides can differ on clipped and angled frames.
// Coordinates come from triangle sections in wall105.dat (stops.py).
internal sealed class FrameStops124 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){
  foreach(var m in owned)if(m)Destroy(m);
 }
 readonly struct Fit {
  internal readonly int count;
  internal readonly V origin,side,normal;
  internal readonly float a,b,c,d,lo,hi;
  internal Fit(int count,float x,float y,float z,float nx,float nz,
   float a,float b,float c,float d,float lo,float hi){
   this.count=count;origin=new V(x,y,z);
   side=new V(nz,0,-nx);normal=new V(nx,0,nz);
   this.a=a;this.b=b;this.c=c;this.d=d;this.lo=lo;this.hi=hi;
  }
  internal V World(V p)=>origin+(side*p.x+V.up*p.y+normal*p.z)*.001f;
 }
 // Key, vertex count, glass centre in metres, horizontal normal, two
 // profiled recesses [a,b] and [c,d], common sill/head levels in mm.
 // 2:Г3 is handled separately.
 static readonly Dictionary<string,Fit> cuts=new Dictionary<string,Fit>(StringComparer.Ordinal){
  {"ОК017|1:05|window",new Fit(1344,-23f,2.3415f,33.9f,1f,0.00123f,-1038.91f,-1037.53f,1037.44f,1038.92f,-982.5f,996.5f)},
  {"ОК018|1:07|window",new Fit(1128,-7f,2.3415f,33.9f,-1f,0f,-1039f,-1037.4f,1037.4f,1039f,-982.5f,996.5f)},
  {"ОК019|1:06|window",new Fit(1128,-23f,2.3415f,27.9f,1f,-0f,-1039f,-1037.4f,1037.4f,1039f,-982.5f,996.5f)},
  {"ОК020|1:08|window",new Fit(1344,-6.994f,2.3415f,27.9f,-1f,-0.00256f,-1038.81f,-1037.46f,1037.68f,1038.84f,-982.5f,996.5f)},
  {"ОК021|1:Л4|window",new Fit(1128,-23f,2.3415f,22.9f,1f,0.00028f,-1038.98f,-1037.43f,1037.41f,1038.98f,-982.5f,996.5f)},
  {"ОК022|1:09|window",new Fit(1128,-7f,2.3415f,22.9f,-1f,0f,-1039f,-1037.4f,1037.4f,1039f,-982.5f,996.5f)},
  {"ОК023|1:27|window",new Fit(1644,26.9155f,1.8915f,2.43405f,-0.99824f,0.0593f,-1037.58f,-1036.08f,1035.92f,1037.42f,-982.5f,996.5f)},
  {"ОК024|1:27|window",new Fit(1632,26.5325f,1.8915f,-1.2059f,-0.98873f,0.14974f,-1037.67f,-1036.2f,1035.84f,1037.32f,-982.5f,996.5f)},
  {"ОК025|1:28|window",new Fit(1644,25.8325f,1.8915f,-4.8019f,-0.97277f,0.23175f,-1040.21f,-1038.54f,1038.12f,1039.78f,-982.5f,996.5f)},
  {"ОК026|1:28|window",new Fit(1392,24.82405f,1.8915f,-8.321f,-0.94777f,0.31897f,-1037.02f,-1035.56f,1035.52f,1036.99f,-982.5f,996.5f)},
  {"ОК027|1:29|window",new Fit(1440,23.51f,1.8915f,-11.744f,-0.91706f,0.39874f,-1041.99f,-1040.2f,1040.2f,1042f,-982.5f,996.5f)},
  {"ОК028|1:30|window",new Fit(1440,17.863f,1.8915f,-21.146f,-0.7826f,0.62252f,-1039.99f,-1038.33f,1038.33f,1040f,-982.5f,996.5f)},
  {"ОК029|1:30|window",new Fit(1440,15.462f,1.8915f,-23.907f,-0.72795f,0.68563f,-1040.48f,-1038.81f,1038.83f,1040.48f,-982.5f,996.5f)},
  {"ОК030|1:31|window",new Fit(1380,12.825f,1.8915f,-26.45f,-0.66262f,0.74895f,-1034.49f,-1033.19f,1033.19f,1034.49f,-982.5f,996.5f)},
  {"ОК031|1:32|window",new Fit(1440,1.744f,1.8915f,-33.51f,-0.39874f,0.91706f,-1042f,-1040.2f,1040.2f,1041.99f,-982.5f,996.5f)},
  {"ОК032|1:32|window",new Fit(1392,-1.679f,1.8915f,-34.82405f,-0.31897f,0.94777f,-1036.99f,-1035.52f,1035.56f,1037.02f,-982.5f,996.5f)},
  {"ОК033|1:34|window",new Fit(1656,-26.9265f,1.8795f,-35.2555f,0.2857f,0.9583f,-1040.2f,-1038.44f,1040.99f,1042.76f,-970.5f,1008.5f)},
  {"ОК034|1:34|window",new Fit(1440,-30.392f,1.8915f,-34.071f,0.36981f,0.92911f,-1037.5f,-1036.01f,1036f,1037.5f,-982.5f,996.5f)},
  {"ОК035|1:35|window",new Fit(1440,-41.146f,1.8915f,-27.863f,0.62251f,0.78261f,-1040f,-1038.33f,1038.33f,1040f,-982.5f,996.5f)},
  {"ОК036|1:35|window",new Fit(1440,-43.907f,1.8915f,-25.462f,0.68582f,0.72777f,-1040.5f,-1038.8f,1038.8f,1040.5f,-982.5f,996.5f)},
  {"ОК037|1:36|window",new Fit(1380,-46.45f,1.8915f,-22.825f,0.74912f,0.66244f,-1034.48f,-1033.22f,1033.21f,1034.48f,-982.5f,996.5f)},
  {"ОК038|1:36|window",new Fit(1440,-50.804f,1.8915f,-16.94505f,0.85265f,0.52249f,-1042.55f,-1040.72f,1040.63f,1042.46f,-982.5f,996.5f)},
  {"ОК039|1:37|window",new Fit(1440,-52.582f,1.8915f,-13.738f,0.89336f,0.44933f,-1042.49f,-1040.66f,1040.66f,1042.49f,-982.5f,996.5f)},
  {"ОК040|1:38|window",new Fit(1440,-54.07205f,1.8915f,-10.388f,0.92978f,0.36811f,-1041.98f,-1040.18f,1040.22f,1042.02f,-982.5f,996.5f)},
  {"ОК041|1:38|window",new Fit(1428,-55.262f,1.8915f,-6.927f,0.95829f,0.28579f,-1040.99f,-1039.27f,1039.28f,1040.99f,-982.5f,996.5f)},
  {"ОК042|1:20|window",new Fit(1164,11f,1.8915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК043|1:21|window",new Fit(1380,16.457f,1.8915f,5f,-0f,1f,-1081.5f,-1077.09f,1077.1f,1081.5f,-982.5f,996.5f)},
  {"ОК044|1:22|window",new Fit(1380,21f,1.8915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК045|1:23|window",new Fit(1380,26f,1.8915f,5f,0.00007f,1f,-1539f,-1504.4f,1504.41f,1539f,-982.5f,996.5f)},
  {"ОК046|1:24|window",new Fit(1164,31f,1.8915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК047|1:25|window",new Fit(1164,41f,1.8915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК048|1:13|window",new Fit(1164,12f,1.8915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК049|1:14|window",new Fit(1164,17f,1.8915f,18f,0.00074f,-1f,-1188.95f,-1177.52f,1177.58f,1188.95f,-982.5f,996.5f)},
  {"ОК050|1:15|window",new Fit(1164,22f,1.8915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК051|1:15|window",new Fit(1380,27f,1.8915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК052|1:16|window",new Fit(1380,32f,1.8915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК053|1:17|window",new Fit(1380,37f,1.8915f,18f,0.0007f,-1f,-1188.95f,-1177.52f,1177.57f,1188.95f,-982.5f,996.5f)},
  {"ОК054|1:18|window",new Fit(1164,42f,1.8915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК055|1:33|window",new Fit(1788,-5.592f,1.6915f,-35.927f,-0.22154f,0.97515f,-1186.5f,-1174.92f,1175.41f,1186.49f,-1183.413f,1195.817f)},
  {"ОК056|1:33|window",new Fit(1944,-8.923f,1.6915f,-36.551f,-0.14694f,0.98915f,-1280.44f,-1262.99f,1263.06f,1280.44f,-1182.5f,1196.5f)},
  {"ОК057|1:33|window",new Fit(1560,-19.171f,1.6915f,-36.786f,0.09739f,0.99525f,-1116.49f,-1109.55f,1110.05f,1116.49f,-1183.419f,1195.941f)},
  {"ОК058|1:33|window",new Fit(2016,-23.8747f,1.6915f,-36.0501f,0.20177f,0.97943f,-930.87f,-904.18f,1892.9f,1919.78f,-1182.5f,1196.5f)},
  {"ОК073|2:05|window",new Fit(1128,-23f,6.0915f,33.9f,1f,0.00071f,-1038.95f,-1037.47f,1037.42f,1038.95f,-982.5f,996.5f)},
  {"ОК074|2:07|window",new Fit(1128,-7f,6.0915f,33.9f,-1f,0f,-1039f,-1037.4f,1037.4f,1039f,-982.5f,996.5f)},
  {"ОК075|2:06|window",new Fit(1128,-23f,6.0915f,27.9f,1f,-0f,-1039f,-1037.4f,1037.4f,1039f,-982.5f,996.5f)},
  {"ОК076|2:08|window",new Fit(1128,-7f,6.0915f,27.9f,-1f,0f,-1039f,-1037.12f,1037.68f,1039f,-982.5f,996.5f)},
  {"ОК077|2:Л4|window",new Fit(1128,-23f,6.0915f,22.9f,1f,0.00044f,-1038.97f,-1037.45f,1037.41f,1038.97f,-982.5f,996.5f)},
  {"ОК078|2:09|window",new Fit(1128,-7f,6.0915f,22.9f,-1f,0f,-1039f,-1037.24f,1037.56f,1039f,-982.5f,996.5f)},
  {"ОК079|2:Г1|window",new Fit(1164,-25.195f,6.0915f,1.875f,-0.12359f,0.99233f,-1435.5f,-1407.73f,1407.73f,1435.5f,-982.5f,996.5f)},
  {"ОК080|2:Г1|window",new Fit(1164,-29.165f,6.0915f,1.385f,-0.12359f,0.99233f,-1435.49f,-1407.73f,1407.73f,1435.49f,-982.5f,996.5f)},
  {"ОК081|2:Г1|window",new Fit(1164,-33.135f,6.0915f,0.9f,-0.12045f,0.99272f,-1434.98f,-1407.28f,1407.3f,1434.98f,-982.5f,996.5f)},
  {"ОК082|2:Г1|window",new Fit(1380,-37.105f,6.0915f,0.41f,-0.12017f,0.99275f,-1434.99f,-1407.26f,1407.27f,1434.99f,-982.5f,996.5f)},
  {"ОК084|2:Г1|window",new Fit(1164,-33.59f,6.0915f,4.59f,0.12016f,-0.99275f,-1439.99f,-1411.93f,1411.93f,1439.99f,-982.5f,996.5f)},
  {"ОК085|2:Г1|window",new Fit(1380,-37.56005f,6.0915f,4.105f,0.1238f,-0.99231f,-1440.54f,-1412.47f,1412.36f,1440.44f,-982.5f,996.5f)},
  {"ОК086|2:Г2|window",new Fit(1164,-18.81505f,6.4199f,-4.955f,-0.85655f,0.51607f,-1439.44f,-1411.46f,1411.55f,1439.49f,-1532.66f,1554.58f)},
  {"ОК087|2:Г2|window",new Fit(1380,-20.8746f,6.4199f,-8.3881f,-0.85719f,0.515f,-1436.92f,-1409.06f,1414.1f,1441.83f,-1532.66f,1554.58f)},
  {"ОК088|2:Г2|window",new Fit(1380,-22.93505f,6.4199f,-11.81505f,-0.85609f,0.51683f,-1439.41f,-1411.27f,1411.71f,1439.55f,-1532.66f,1554.58f)},
  {"ОК089|2:Г2|window",new Fit(1164,-24.99505f,6.4199f,-15.24505f,-0.85643f,0.51626f,-1439.41f,-1411.1f,1411.87f,1439.55f,-1532.66f,1554.58f)},
  {"ОК090|2:Г2|window",new Fit(1164,-22f,6.4199f,-3.045f,0.85778f,-0.51402f,-1436.96f,-1409.15f,1409.19f,1436.96f,-1532.66f,1554.58f)},
  {"ОК091|2:Г2|window",new Fit(1380,-24.06505f,6.4199f,-6.475f,0.85662f,-0.51595f,-1439.48f,-1411.4f,1411.63f,1439.42f,-1532.66f,1554.58f)},
  {"ОК092|2:Г2|window",new Fit(1380,-26.125f,6.4199f,-9.9f,0.85704f,-0.51525f,-1443.98f,-1415.37f,1415.99f,1443.98f,-1532.66f,1554.58f)},
  {"ОК093|2:Г2|window",new Fit(1164,-28.18f,6.4199f,-13.325f,0.85792f,-0.51378f,-1436.98f,-1409.14f,1409.16f,1436.98f,-1532.66f,1554.58f)},
  {"ОК102|2:27|window",new Fit(1644,26.9155f,6.0915f,2.43405f,-0.99824f,0.0593f,-1037.58f,-1036.08f,1035.92f,1037.42f,-982.5f,996.5f)},
  {"ОК103|2:27|window",new Fit(1632,26.5325f,6.0915f,-1.2059f,-0.98875f,0.14955f,-1037.67f,-1036.17f,1035.82f,1037.32f,-982.5f,996.5f)},
  {"ОК104|2:28|window",new Fit(1428,25.832f,6.0915f,-4.802f,-0.97277f,0.23177f,-1040f,-1038.34f,1038.33f,1040f,-982.5f,996.5f)},
  {"ОК105|2:28|window",new Fit(1392,24.82405f,6.0915f,-8.321f,-0.94786f,0.3187f,-1037.01f,-1035.56f,1035.55f,1036.97f,-982.5f,996.5f)},
  {"ОК106|2:29|window",new Fit(1656,23.51045f,6.0915f,-11.7438f,-0.91706f,0.39874f,-1042.36f,-1040.56f,1039.84f,1041.63f,-982.5f,996.5f)},
  {"ОК107|2:29|window",new Fit(1608,21.90245f,6.0915f,-15.03875f,-0.87881f,0.47717f,-1038.93f,-1037.37f,1036.5f,1038.06f,-982.5f,996.5f)},
  {"ОК108|2:30|window",new Fit(1380,20.018f,6.0915f,-18.18f,-0.83195f,0.55485f,-1040f,-1038.34f,1038.34f,1040f,-982.5f,996.5f)},
  {"ОК109|2:30|window",new Fit(1656,17.8634f,6.0915f,-21.1457f,-0.78267f,0.62243f,-1040.47f,-1038.82f,1037.86f,1039.5f,-982.5f,996.5f)},
  {"ОК110|2:31|window",new Fit(1440,15.462f,6.0915f,-23.907f,-0.72777f,0.68582f,-1040.5f,-1038.8f,1038.8f,1040.5f,-982.5f,996.5f)},
  {"ОК111|2:31|window",new Fit(1380,12.825f,6.0915f,-26.45f,-0.66262f,0.74895f,-1034.49f,-1033.19f,1033.19f,1034.49f,-982.5f,996.5f)},
  {"ОК112|2:32|window",new Fit(1440,1.744f,6.0915f,-33.51f,-0.39874f,0.91706f,-1042f,-1040.2f,1040.2f,1041.99f,-982.5f,996.5f)},
  {"ОК113|2:34|window",new Fit(1644,-19.75095f,6.0915f,-36.7255f,0.11244f,0.99366f,-1037.55f,-1035.84f,1036.26f,1037.34f,-983.409f,995.81f)},
  {"ОК114|2:35|window",new Fit(1644,-23.91265f,6.09135f,-36.04f,0.19936f,0.97993f,-490.77f,-488.94f,1592.4f,1594.23f,-982.35f,996.65f)},
  {"ОК115|2:35|window",new Fit(1656,-26.9279f,6.0915f,-35.2655f,0.2857f,0.95832f,-1041.74f,-1039.69f,1039.78f,1041.26f,-983.413f,995.816f)},
  {"ОК116|2:36|window",new Fit(1440,-30.392f,6.0915f,-34.071f,0.36977f,0.92912f,-1037.49f,-1036f,1035.99f,1037.49f,-982.5f,996.5f)},
  {"ОК117|2:37|window",new Fit(1656,-41.1457f,6.0915f,-27.8634f,0.62256f,0.78257f,-1040.48f,-1038.82f,1037.85f,1039.51f,-982.5f,996.5f)},
  {"ОК118|2:39|window",new Fit(1440,-54.07205f,6.0915f,-10.388f,0.92978f,0.36811f,-1041.98f,-1040.18f,1040.22f,1042.02f,-982.5f,996.5f)},
  {"ОК119|2:40|window",new Fit(1428,-55.262f,6.0915f,-6.927f,0.95833f,0.28566f,-1040.99f,-1039.27f,1039.27f,1041f,-982.5f,996.5f)},
  {"ОК120|2:20|window",new Fit(1164,11f,6.0915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК121|2:21|window",new Fit(1164,16.457f,6.0915f,5f,-0.00054f,1f,-1081.46f,-1077.15f,1077.11f,1081.46f,-982.5f,996.5f)},
  {"ОК122|2:22|window",new Fit(1380,21f,6.0915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК123|2:23|window",new Fit(1380,26f,6.0915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК124|2:24|window",new Fit(1164,31f,6.0915f,5f,-0f,1f,-1539f,-1504.4f,1504.4f,1539f,-982.5f,996.5f)},
  {"ОК125|2:25|window",new Fit(1164,41f,6.0915f,5f,-0.00035f,1f,-1538.98f,-1504.44f,1504.41f,1538.98f,-982.5f,996.5f)},
  {"ОК126|2:13|window",new Fit(1164,12f,6.0915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК127|2:14|window",new Fit(1380,17f,6.0915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК128|2:15|window",new Fit(1164,22f,6.0915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК129|2:15|window",new Fit(1164,26.36f,6.0915f,18f,0f,-1f,-1829f,-1817.5f,537.5f,549f,-982.5f,996.5f)},
  {"ОК130|2:16|window",new Fit(1380,32f,6.0915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК131|2:17|window",new Fit(1164,37f,6.0915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК132|2:18|window",new Fit(1164,42f,6.0915f,18f,0f,-1f,-1189f,-1177.5f,1177.5f,1189f,-982.5f,996.5f)},
  {"ОК133|2:38|window",new Fit(1944,-44.772f,5.8915f,-24.617f,0.70913f,0.70508f,-1223.46f,-1209.74f,1209.79f,1223.45f,-1182.5f,1196.5f)},
  {"ОК134|2:38|window",new Fit(2112,-46.979f,5.8915f,-22.217f,0.76142f,0.64826f,-1261.49f,-1245.22f,1245.24f,1261.49f,-1182.5f,1196.5f)},
  {"ОК135|2:38|window",new Fit(1896,-49.10305f,5.8915f,-19.504f,0.81365f,0.58136f,-1335.42f,-1314.08f,1314.7f,1335.47f,-1183.375f,1195.85f)},
  {"ОК136|2:38|window",new Fit(1884,-51.146f,5.8915f,-16.3759f,0.85576f,0.51738f,-782.13f,-769.74f,1614.32f,1626.77f,-1182.5f,1196.5f)},
  {"ОК138|2:33|window",new Fit(2160,-3.846f,5.8915f,-35.48405f,-0.26555f,0.9641f,-1258.49f,-1242.4f,1242.43f,1258.51f,-1182.5f,1196.5f)},
  {"ОК139|2:33|window",new Fit(2016,-7.367f,5.8915f,-36.289f,-0.18281f,0.98315f,-1537.46f,-1502.77f,1503.32f,1537.46f,-1183.341f,1195.878f)},
  {"ОК140|2:33|window",new Fit(1920,-11.488f,5.8915f,-36.841f,-0.08193f,0.99664f,-1698f,-1652.91f,1652.91f,1698f,-1182.5f,1196.5f)},
 };
 internal static string Install(GameObject root){
  if(root.TryGetComponent<FrameStops124>(out var previous))return "FrameStops124 already installed";
  var owner=root.AddComponent<FrameStops124>();
  // Keep the frame geometry, its vertex layout and its existing users
  // untouched. Build the additions once per material and spatial cell.
  var groups=new Dictionary<(Material material,int layer,int x,int z),Trim>();
  int skipped=0,n=0;
   foreach(var f in root.GetComponentsInChildren<MeshFilter>(false)){
    var src=f.sharedMesh;
    if(!src||!cuts.TryGetValue(src.name,out var fit))continue;
    var mid=fit.World(new V((fit.a+fit.d)*.5f,(fit.lo+fit.hi)*.5f,0));
    if(src.vertexCount!=fit.count||src.subMeshCount!=1||!src.isReadable||
       !f.TryGetComponent<MeshRenderer>(out var r)||!r.enabled||r.forceRenderingOff||
       !r.sharedMaterial||r.isPartOfStaticBatch||(r.bounds.center-mid).sqrMagnitude>.04f*.04f){
     skipped++;continue;
    }
    var key=(r.sharedMaterial,r.gameObject.layer,Mathf.FloorToInt(mid.x/24f),Mathf.FloorToInt(mid.z/24f));
    if(!groups.TryGetValue(key,out var group))groups.Add(key,group=new Trim());
    group.AddStops(fit,root.transform.worldToLocalMatrix);
    n++;
   }
  foreach(var pair in groups){
   var mesh=pair.Value.Finish("FrameStops124-"+owner.owned.Count);
   owner.owned.Add(mesh);
   var go=new GameObject(mesh.name){layer=pair.Key.layer};
   go.transform.SetParent(root.transform,false);
   go.AddComponent<MeshFilter>().sharedMesh=mesh;
   go.AddComponent<MeshRenderer>().sharedMaterial=pair.Key.material;
  }
  return $"FrameStops124 frames={n}/{cuts.Count} strips={n*2} skipped={skipped} groups={groups.Count}";
 }
 sealed class Trim {
  readonly List<V> vertices=new List<V>(160);
  readonly List<Vector2> tex=new List<Vector2>(160);
  readonly List<Color32> colors=new List<Color32>(160);
  readonly List<int> indices=new List<int>(192);
  public void AddStops(Fit fit,Matrix4x4 toLocal){
  var paint=new Color32(104,102,94,255);
  void Add(V p,V n){
   vertices.Add(toLocal.MultiplyPoint3x4(fit.World(p)));
   colors.Add(paint);
   var tile=Mathf.Abs(n.y)>.65f?new Vector2(p.x,p.z):
    Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);
   tex.Add(tile*.00135f+new Vector2(.51f,.28f));
  }
  void Face(V a,V b,V c,V d,bool triangle=false){
   int i=vertices.Count;
   var n=V.Cross(b-a,c-a).normalized;
   Add(a,n);Add(b,n);Add(c,n);
   indices.Add(i);indices.Add(i+1);indices.Add(i+2);
   if(!triangle){
    Add(d,n);indices.Add(i);indices.Add(i+2);indices.Add(i+3);
   }
  }
  void Stop(float left,float right){
   // Even the shallowest measured bead reaches 17.6 mm past centre.
   // Recess both faces, seating the edges inside solid metal.
   float x=(left+right)*.5f,a=(right-left)*.5f+1.5f;
   const float depth=13f,bevel=.65f;
   float lo=fit.lo-1.5f,hi=fit.hi+1.5f;
   V Point(int i,float y){
    i%=8;
    float dx=i%4==0||i%4==3?a:a-bevel;
    float dz=i%4==1||i%4==2?depth:depth-bevel;
    return new V(x+(i<2||i>=6?dx:-dx),y,i<4?dz:-dz);
   }
   for(int i=0;i<8;i++){
    var p=Point(i,lo);var q=Point(i+1,lo);
    var u=Point(i,hi);var v=Point(i+1,hi);
    Face(p,u,v,q);
    Face(new V(x,lo,0),p,q,p,true);
    Face(new V(x,hi,0),v,u,v,true);
   }
  }
  Stop(fit.a,fit.b);Stop(fit.c,fit.d);
  }
  public Mesh Finish(string name){
   var trim=new Mesh{name=name,hideFlags=HideFlags.DontSave};
   trim.SetVertices(vertices);trim.SetColors(colors);trim.SetUVs(0,tex);
   trim.SetTriangles(indices,0);trim.RecalculateNormals();
   trim.RecalculateTangents();trim.RecalculateBounds();
   return trim;
  }
 }
}
