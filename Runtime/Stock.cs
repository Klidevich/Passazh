using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Object=UnityEngine.Object;

internal static partial class LocalLibrary {
 static readonly Dictionary<string,AssetBundle> open8=new Dictionary<string,AssetBundle>();
 static readonly Dictionary<Material,Material> adapt8=new Dictionary<Material,Material>();
 static GameObject loose;
 static AssetBundle Local(string code){
  if(code=="item_tools_toolset")Local("tools");
  if(open8.TryGetValue(code,out var prev)&&prev)return prev;
  var rel=File.ReadLines(dir+"/requests.txt").FirstOrDefault(s=>s.EndsWith("/"+code+".bundle"));
  if(string.IsNullOrEmpty(rel))return null;
  var file=Path.Combine(stock,rel);if(!File.Exists(file))return null;
  var cached=AssetBundle.GetAllLoadedAssetBundles().FirstOrDefault(x=>x.name==rel);
  if(cached)return open8[code]=cached;
  var ab=AssetBundle.LoadFromFile(file);if(ab)owned.Add(ab);return open8[code]=ab;
 }
 static Dictionary<string,string[]> slot63;
 static readonly Dictionary<string,Texture> indexed63=new Dictionary<string,Texture>(StringComparer.Ordinal);
 static void Index63(PassageRoot root){
  slot63=File.ReadLines(Path.Combine(dir,"surface63.tsv")).Select(x=>x.Split('\t')).ToDictionary(r=>r[0]);
  var names=new HashSet<string>(slot63.Values.SelectMany(r=>r.Skip(2)).Where(n=>n!="-")){"City_concrete_fresh_01_d"};
  var codes=File.ReadLines(Path.Combine(dir,"anchors63.tsv")).Where(l=>l.StartsWith("bundle\t")).Select(l=>l.Split('\t')[2]);
  foreach(var code in root.Data.props.Select(s=>s.code).Concat(codes).Where(Scenery104).Append("wall_concrete").Distinct())Model(Local(code));
  indexed63.Clear();
  foreach(var tex in Resources.FindObjectsOfTypeAll<Texture2D>()){
   if(!tex||!names.Contains(tex.name))continue;
   if(!indexed63.TryGetValue(tex.name,out var old)||old.width<tex.width)indexed63[tex.name]=tex;
  }
  Debug.Log("PASSAGE_TEX_RESIDENT "+indexed63.Count+"/"+names.Count);
 }
 static Texture Backup63(Material m,string slot){
   if(slot63==null||!slot63.TryGetValue(m.name,out var rec))return null;
   int index=slot=="_MainTex"?2:slot=="_BumpMap"?3:
    slot=="_SpecGlossMap"&&rec[1]=="Passage/Local09"?4:
    slot=="_MetallicGlossMap"&&rec[1]=="Standard"?4:-1;
   return index>0&&indexed63.TryGetValue(rec[index],out var tex)?tex:null;
 }

 static Texture Match(Material m,string[] keys){
  if(!m)return null;
  foreach(string key in keys)if(m.HasProperty(key)){var tex=m.GetTexture(key);if(tex)return tex;}
  return Backup63(m,keys[0]);
 }
 static Texture Diff(Material m)=>Match(m,new[]{"_MainTex","_MainTex0","_BaseMap","_Albedo","_Diffuse"});
 static Material Adapt(Material m){
  if(m&&adapt8.TryGetValue(m,out var p)&&p)return p;
  var alt=new Material(Lookup("Standard")){hideFlags=HideFlags.HideAndDontSave};
  var tex=Diff(m);alt.mainTexture=tex;
  alt.name="Локально "+(m?m.name:"без покрытия");
  alt.SetFloat("_Glossiness",.245f);
  Texture bump=Match(m,new[]{"_BumpMap","_NormalMap","_Bump","_BumpMap0","_Normal"});
  Texture metal=Match(m,new[]{"_MetallicGlossMap"});
  if(bump){alt.SetTexture("_BumpMap",bump);alt.EnableKeyword("_NORMALMAP");alt.SetFloat("_BumpScale",.8f);}
  if(metal){alt.SetTexture("_MetallicGlossMap",metal);alt.EnableKeyword("_METALLICGLOSSMAP");}
  if(!metal && m){
   var s=Match(m,new[]{"_SpecGlossMap","_SpecMap","_SMap","_SpecularMap"});
   if(s && tex){alt.shader=Lookup("Passage/Local09");alt.mainTexture=tex;
    if(bump){alt.SetTexture("_SurfaceN",bump);alt.SetFloat("_Depth27",.8f);}
    alt.SetTexture("_SurfaceS",s);alt.SetFloat("_Channel27",Match(m,new[]{"_SpecGlossMap"})?2:1);}
  }
  if(!tex)alt.color=new Color(.39f,.39f,.34f);
  if(m)adapt8[m]=alt;return alt;
 }
 static MeshFilter Model(AssetBundle ab){
  if(!ab)return null;
  foreach(var name in ab.GetAllAssetNames().Where(s=>s.ToLowerInvariant().EndsWith(".prefab"))){
   var p=ab.LoadAsset<GameObject>(name);if(!p)continue;
   var mf=p.GetComponentsInChildren<MeshFilter>(true).FirstOrDefault(x=>x.sharedMesh&&x.GetComponent<MeshRenderer>()&& !x.name.ToLowerInvariant().Contains("shadow")&&!x.name.ToLowerInvariant().Contains("collider")&&!x.name.ToLowerInvariant().Contains("lod1"));
   if(mf)return mf;
  }
  return null;
 }
 static Texture Surface(string code,string tex){
  var ab=Local(code);if(!ab)return null;
  var name=ab.GetAllAssetNames().FirstOrDefault(s=>s.ToLowerInvariant().EndsWith("/"+tex+".tga"));
  if(name!=null)return ab.LoadAsset<Texture2D>(name);
  foreach(var n in ab.GetAllAssetNames().Where(s=>s.ToLowerInvariant().EndsWith(".prefab"))){
    var p=ab.LoadAsset<GameObject>(n);if(!p)continue;
    foreach(var mr in p.GetComponentsInChildren<MeshRenderer>(true))
     foreach(var m in mr.sharedMaterials)if(m&&m.name.ToLowerInvariant().Contains(tex)){
      var texture=Diff(m);if(texture)return texture;
     }
  }
  if(code=="wall_concrete"&&indexed63.TryGetValue("City_concrete_fresh_01_d",out var slab))return slab;
  return null;
 }
 // Old serialized slot lists include pickup models. Only the industrial
 // valve is scenery. An unknown bundle must not silently become a prop.
 static bool Scenery104(string code)=>string.Equals(code,"valve_blue_01_a",System.StringComparison.OrdinalIgnoreCase);
 static int ApplyStock(PassageRoot view){
  if(!Directory.Exists(stock)||!File.Exists(dir+"/requests.txt"))return 0;
  if(loose)Object.Destroy(loose);
  loose=new GameObject("Локальная библиотека EFT"){hideFlags=HideFlags.DontSave};
  loose.transform.SetParent(view.transform,false);
  Index63(view);
  var surfaces=new Dictionary<string,Texture>{
   {"railing",Surface("fence_metall","fence_metall")},{"hinge",Surface("steel_dye01","steel_dye01")},
   {"tubing",Surface("steel_dye01","steel_dye01")},{"metalbin",Surface("scrap_d","scrap_d")},
   {"concrete",Surface("wall_concrete","concrete")},{"stairs",Surface("wall_concrete","concrete")}};
  var props=new Dictionary<string,int>();
  var audit=new List<string>();
  foreach(var mr in view.GetComponentsInChildren<MeshRenderer>()){
   if(!surfaces.TryGetValue(mr.name,out var tex)||!tex)continue;
   var pb=new MaterialPropertyBlock();pb.SetTexture("_MainTex",tex);mr.SetPropertyBlock(pb);
   if(!props.ContainsKey(mr.name))props[mr.name]=0;props[mr.name]++;
  }
  foreach(var s in surfaces)audit.Add("surface\t"+s.Key+"\t"+(s.Value?s.Value.name:"stand-in")+"\t"+(props.TryGetValue(s.Key,out var a)?a:0));
  int found=0;
  foreach(var slot in view.Data.props){
   if(!Scenery104(slot.code))continue;
   var mf=Model(Local(slot.code));
   if(!mf){audit.Add("missing\t"+slot.code);continue;}
   var obj=new GameObject(slot.room+"  "+slot.name){hideFlags=HideFlags.DontSave};
   obj.transform.SetParent(loose.transform,false);
   var mesh=mf.sharedMesh;
   obj.AddComponent<MeshFilter>().sharedMesh=mesh;
   obj.transform.rotation=Quaternion.Euler(0,slot.yaw,0)*Quaternion.Inverse(mf.transform.root.rotation)*mf.transform.rotation;
   obj.transform.localScale=mf.transform.lossyScale;
   var mr=obj.AddComponent<MeshRenderer>();
   mr.sharedMaterials=mf.GetComponent<Renderer>().sharedMaterials.Select(Adapt).ToArray();
   // This fitting was left on Standard when the bundle lacked a spec map.
   // Route it through the same indoor occlusion as the pipes next to it.
   if(slot.code.Equals("valve_blue_01_a",System.StringComparison.OrdinalIgnoreCase)){
    foreach(var finish in mr.sharedMaterials){
     if(!finish||!finish.mainTexture)continue;
     var local=Lookup("Passage/Local09");
     if(!local)continue;
     if(finish.shader!=local){
      var d=finish.mainTexture;
      var n=finish.HasProperty("_BumpMap")?finish.GetTexture("_BumpMap"):null;
      finish.shader=local;finish.mainTexture=d;
      if(n){finish.SetTexture("_SurfaceN",n);finish.SetFloat("_Depth27",.8f);}
     }
     finish.SetColor("_Tint",new Color(.39f,.39f,.34f,1));
     finish.SetFloat("_Mix",.47f);
     finish.SetFloat("_Wet",.09f);
    }
   }
   var bb=mr.bounds;
   obj.transform.position+=slot.at-new Vector3(bb.center.x,bb.min.y,bb.center.z);
   var main=mr.sharedMaterial;
   audit.Add("prop\t"+slot.room+"\t"+mesh.name+"\t"+(main&&main.mainTexture?main.mainTexture.name:"stand-in")+"\t"+bb.size.ToString("F2"));
   found++;
  }
  Extra63();
  ResolveSceneLinks(view);
  Complete63();
  Bind27(view,surfaces);
  indexed63.Clear();slot63=null;
  if(Diagnostics)File.WriteAllLines(auditDir+"/stock-audit.tsv",audit);
  Debug.Log("PASSAGE_LOCAL "+found+" props, "+props.Values.Sum()+" material links");
  return found;
 }
}
