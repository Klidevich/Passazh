using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Object=UnityEngine.Object;
using Mat4=System.Numerics.Matrix4x4;
using TarkovSDK.Editor;
using PassagePreview;

internal static partial class LocalLibrary {
 static LocalSet09 linkSet;
 static void ResolveSceneLinks(PassageRoot view){
  var linkFile=Path.Combine(dir,"scene-links.tsv");
  string path=Path.GetFullPath(Path.Combine(stock,"../.."));
  if(!File.Exists(linkFile)||!File.Exists(Path.Combine(path,"globalgamemanagers")))return;
  linkSet?.Dispose();linkSet=new LocalSet09();
  try{linkSet.Attach(view,path,linkFile);}
  catch(Exception e){linkSet.Dispose();linkSet=null;if(Diagnostics)throw;Debug.LogWarning("Local preview "+e.Message);}
 }
 sealed class LocalSet09:IDisposable {
  readonly List<Object> buf=new List<Object>();
  readonly Dictionary<string,Mesh> geo=new Dictionary<string,Mesh>();
  readonly Dictionary<string,Texture2D> maps=new Dictionary<string,Texture2D>();
  readonly Dictionary<string,Material> styles=new Dictionary<string,Material>();
  readonly List<MeshRenderer> muted=new List<MeshRenderer>();
  readonly List<string> report=new List<string>();
  readonly List<string> matList=new List<string>();
  Dictionary<string,MeshRenderer[]> byId;
  public void Dispose(){
   foreach(var m in muted)if(m)m.forceRenderingOff=false;
   foreach(var a in Enumerable.Reverse(buf))if(a)Object.Destroy(a);
   buf.Clear();
  }
  T Temp<T>(T o)where T:Object{o.hideFlags=HideFlags.DontSave;buf.Add(o);return o;}
  static Vector3 V(System.Numerics.Vector3 v)=>new Vector3(v.X,v.Y,v.Z);
  static Quaternion Q(System.Numerics.Quaternion q)=>new Quaternion(q.X,q.Y,q.Z,q.W);
  Material Paint(GameMaterialData d,string tag,string key){
   // The Samara uses a generic exterior atlas. Keep the treatment local
   // even when a second model shares this texture and placement tag.
   bool samara=tag=="car" && key=="VAZ_2109_closed_off" && d?.Name=="exterior_d";
   var code=(d?.Key??"default")+"/"+tag+(samara?"/2109":""); if(styles.TryGetValue(code,out var m))return m;
   var mat=Temp(new Material(Lookup("Passage/Local09")));
   if(tag=="birch"||tag=="conifer"||tag=="brush"||tag=="under46")mat.SetFloat("_Tree",1f);
   var nm=d?.Name??"plain";mat.name=nm;
   var l=nm.ToLowerInvariant();var sh=(d?.ShaderName??"").ToLowerInvariant();
   if(d?.Main!=null){
    if(!maps.TryGetValue(d.MainKey,out var tex)){
     var raw=d.Main;var fmt=(TextureFormat)raw.Format;
     if(!SystemInfo.SupportsTextureFormat(fmt))throw new IOException("Unsupported "+fmt);
     tex=Temp(new Texture2D(raw.Width,raw.Height,fmt,raw.Mips,false));tex.name=nm;
     tex.LoadRawTextureData(raw.Data);tex.Apply(false,true);tex.anisoLevel=4;
     maps.Add(d.MainKey,tex);
    }
    mat.mainTexture=tex;
    if(d.MainScale!=null)mat.mainTextureScale=new Vector2(d.MainScale[0],d.MainScale[1]);
    if(d.MainOffset!=null)mat.mainTextureOffset=new Vector2(d.MainOffset[0],d.MainOffset[1]);
   }
   Color tint=mat.mainTexture?Color.white:new Color(.37f,.37f,.35f);
   bool leaves=tag=="under46"||((tag=="birch"||tag=="conifer"||tag=="brush")&&Regex.IsMatch(l,"leaf|leav|crown|atlas|foli|list|frond"));
   var glass=Regex.IsMatch(l,"glass|steklo|window")&&!l.Contains("glass_broken");
   bool body=Regex.IsMatch(l,"2106|gazel|uaz|buhank|wagon|cab|body|hyundai|kamaz|logan|paint|car.?col|metal.?col|color")&&!Regex.IsMatch(l,"wheel|tire|disc|interior|inside|salon|inter_|light|lamp|bumper|glass|window");
   if(tag=="truck"&&l.Contains("krane"))mat.SetFloat("_Cut",2f);
   if(tag=="truck"&&l.Contains("kabina")){mat.SetFloat("_Mix",.79f);tint=new Color(.844f,.304f,.186f);}
   else if(glass){tint=new Color(.36f,.425f,.418f);mat.SetFloat("_Wet",.61f);}
   else if(leaves){
     mat.SetFloat("_Foliage",tag=="conifer"?2:tag=="under46"?3:tag=="brush"?4:1);
     mat.SetFloat("_Cut",tag=="birch"?.34f:.43f);
   }
   else if(tag=="birch"||tag=="conifer"||tag=="brush"){tint=new Color(.67f,.66f,.628f);}
   else if(tag=="wreck"||tag=="stripped"){
    mat.SetFloat("_Mix",.7f);tint=tag=="wreck"?new Color(.43f,.351f,.29f):new Color(.68f,.602f,.526f);
   }else if(tag=="lounge"){tint=new Color(1.13f,.417f,.35f);mat.SetFloat("_Mix",.63f);}
   else if(body&& !Regex.IsMatch(l,"engine|kolesa|frame|floor|indoor|shassis|krane")){
    mat.SetFloat("_Veil",.29f);
    mat.SetFloat("_Body",1f);
    if(tag=="silver"||tag=="burgundy"||tag=="olive"||tag=="petrol"){
     mat.SetFloat("_Mix",.9f);
     tint=tag=="silver"?new Color(1.1f,1.075f,.976f):tag=="burgundy"?new Color(.683f,.235f,.209f):tag=="olive"?new Color(.638f,.596f,.381f):new Color(.596f,.89f,1.11f);
    }
   }
   if((sh.Contains("cutout")||sh.Contains("alphatest")||d?.Queue==2450)&&!glass&&!leaves)mat.SetFloat("_Cut",.41f);
   if(d!=null&&d.Main==null){
    if(nm=="Furniture_golden_metall")tint=new Color(.615f,.474f,.264f);
    if(nm=="Furniture_grey2_metall"||nm=="Furniture_grey3_metall")tint=new Color(.437f,.431f,.406f);
    if(nm=="City_Plastic_Scratched_White"||nm=="Lighthouse_plastic_white")tint=new Color(.747f,.735f,.684f);
    if(nm=="City_Plastic_Scratched_Black")tint=new Color(.122f,.114f,.118f);
    if(nm=="Furniture_golden_metall"||nm=="Furniture_grey2_metall"||nm=="Furniture_grey3_metall")
     mat.SetFloat("_Finish104",1f);
    if(nm=="City_Plastic_Scratched_White"||nm=="City_Plastic_Scratched_Black"||nm=="Lighthouse_plastic_white")
     mat.SetFloat("_Finish104",2f);
   }
   if(Regex.IsMatch(tag,"^(truck|car|silver|burgundy|olive|petrol|service|freight|taxi|wreck|stripped)$")){
    if(glass)mat.SetFloat("_Fleet78",2f);
    if(l.Contains("buhanka")&&Regex.IsMatch(l,"wheel|koles|tyre|tire")){tint=new Color(.32f,.298f,.263f);mat.SetFloat("_Mix",.61f);}
    else if(body||l.Contains("kabina")||l.Contains("2109"))mat.SetFloat("_Fleet78",1f);
    if(tag=="petrol"&&l.Contains("buhanka_ext")){tint=new Color(1.492f,1.539f,1.589f);mat.SetFloat("_Mix",.95f);}
   }
   if(l.Contains("couch_02")||l.Contains("club_sofa")||l.Contains("leather_sofa"))mat.SetFloat("_Fleet78",3f);
   if(samara){
    mat.SetFloat("_Cowl116",1f);
    // Lift dark paint through diffuse response. The atlas also contains
    // trim, so leave the procedural rust and the metal pass disabled.
    mat.SetFloat("_Veil",.23f);
    mat.SetFloat("_Wet",.09f);
    tint=new Color(1.09f,1.14f,1.16f);
   }
   if(tag=="paper" && l=="paper_garbage2_footsteps"){
    mat.SetFloat("_Wet",.075f);
    tint=new Color(.69f,.64f,.55f);
   }
   mat.SetColor("_Tint",tint);
   Texture2D Aux(string name,GameTextureData raw){
    if(raw==null||!SystemInfo.SupportsTextureFormat((TextureFormat)raw.Format))return null;
    string id="linear/"+name;
    if(maps.TryGetValue(id,out var cached))return cached;
    var x=Temp(new Texture2D(raw.Width,raw.Height,(TextureFormat)raw.Format,raw.Mips,true));
    x.name=nm+"/"+name;x.LoadRawTextureData(raw.Data);x.Apply(false,true);x.anisoLevel=4;
    maps[id]=x;return x;
   }
   if(d!=null && (d.Main!=null || d.Normal27!=null || d.Spec27!=null)){
    var n=Aux(d.NormalKey27,d.Normal27);var s=Aux(d.SpecKey27,d.Spec27);
    if(n){mat.SetTexture("_SurfaceN",n);mat.SetFloat("_Depth27",leaves?.24f:.78f);}
    if(s){mat.SetTexture("_SurfaceS",s);mat.SetFloat("_Channel27",d.SpecChannel27.Contains("GlossMap")&&d.SpecChannel27!="_GlossMap"?2:1);}
   }
   matList.Add(string.Join("\t",key,tag,nm,sh,d?.MainKey??"-",leaves?"leaf":body?"paint":"std",d?.NormalKey27??"-",d?.SpecKey27??"-",d?.SpecChannel27??"-"));
   if(mat.GetFloat("_Cut")<0 && mat.GetFloat("_Tree")==0 && mat.GetFloat("_Foliage")==0 &&
      mat.GetFloat("_Fleet78")==0)mat.EnableKeyword("PASSAGE_RIGID102");
   // A texture may also be used for coverage in another material. The most
   // conservative consumer wins regardless of the order of the scene links.
   if(mat.mainTexture is Texture2D color108 && color108.mipmapCount>1){
    if(!mat.IsKeywordEnabled("PASSAGE_RIGID102")||glass){
     protect108.Add(color108);
     color108.filterMode=FilterMode.Trilinear;
     color108.anisoLevel=4;
     color108.mipMapBias=0;
    }else if(!protect108.Contains(color108)){
     color108.filterMode=FilterMode.Trilinear;
     color108.anisoLevel=8;
     color108.mipMapBias=-.48f;
    }
   }
   styles[code]=mat;
   return mat;
  }
  readonly HashSet<Texture2D> protect108=new HashSet<Texture2D>();
  Mesh contactMesh;
  Material contactMat;
  void Contact09(Transform tr,Vector3 s,float baseHeight){
   if(!contactMesh){
    contactMesh=Temp(new Mesh{name="Пятно контакта"});
    contactMesh.vertices=new[]{new Vector3(-.5f,0,-.5f),new Vector3(-.5f,0,.5f),new Vector3(.5f,0,.5f),new Vector3(.5f,0,-.5f)};
    contactMesh.uv=new[]{Vector2.zero, Vector2.up, Vector2.one, Vector2.right};
    contactMesh.triangles=new[]{0,1,2,2,3,0};
    contactMat=Temp(new Material(Lookup("Passage/Underbody")));
   }
   var o=Node("Контакт с грунтом",tr);
   o.transform.localPosition=Vector3.up*baseHeight;
   o.transform.localScale=new Vector3(s.x*1.17f,1,s.z*1.32f);
   o.AddComponent<MeshFilter>().sharedMesh=contactMesh;
   var renderer=o.AddComponent<MeshRenderer>();renderer.sharedMaterial=contactMat;
   renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
  }
  GameObject Node(string name,Transform p){var x=Temp(new GameObject(name));x.transform.SetParent(p,false);return x;}
  public void Attach(PassageRoot root,string path,string linkFile){
   byId=root.GetComponentsInChildren<MeshRenderer>().Where(m=>m.GetComponent<MeshFilter>() && m.GetComponent<MeshFilter>().sharedMesh).GroupBy(m=>m.GetComponent<MeshFilter>().sharedMesh.name.Split('|')[0]).ToDictionary(g=>g.Key,g=>g.ToArray());
   var rows=File.ReadAllLines(linkFile).Where(l=>l.Length>0).Select(l=>l.Split('\t')).ToArray();
   rows=rows.Where(r=>!IsLoot104(r[2]))
    .Concat(anchors63.Where(r=>r[0]!="bundle")).ToArray();
   int drawn=0;
   try{
    using var files=new GameFiles(path);
    foreach(var level in rows.GroupBy(r=>int.Parse(r[0])).OrderBy(g=>g.Key)){
     GameSceneCache.Clear();
     var tree=GameSceneCache.Get(files,level.Key);
     foreach(var group in level.GroupBy(r=>r[1])){
      var src=group.First();
      try{
       var node=tree.Get(long.Parse(group.Key));
       if(node==null||!(node.Name==src[2]||node.Name.StartsWith(src[2]+" (")))throw new IOException("ID mismatch "+node?.Name);
       if(!Mat4.Decompose(node.World,out _,out var up,out _))throw new IOException("unknown rotation");
       var model=GameModelReader.Model(files,tree,node,1024);
       if(model.Parts.Count==0)throw new IOException("no parts "+model.Error);
       foreach(var r in group){
        var host=Node(r[3]+" · "+r[2],loose.transform);
        try{Spawn(host,model,Q(up),r);drawn++;}
        catch(Exception ex){host.SetActive(false);report.Add("skip\t"+r[3]+"\t"+r[2]+"\t"+ex.Message);}
       }
      }catch(Exception ex){report.Add("skip\t"+src[2]+"\t"+ex.Message);}
     }
    }
   }finally{
    GameSceneCache.Clear();
    if(Diagnostics){
     File.WriteAllLines(auditDir+(anchors63!=null?"/scene19-audit.tsv":"/scene-audit.tsv"),report);
     File.WriteAllLines(auditDir+(anchors63!=null?"/scene19-surfaces.tsv":"/scene-surfaces.tsv"),matList);
    }
   Debug.Log("PASSAGE_REFS placed="+drawn+"/"+rows.Length+" meshes="+geo.Count+" textures="+maps.Count+" hidden="+muted.Count);
   Debug.Log("P108_TEXTURES biased="+maps.Values.Count(x=>x&&x.mipMapBias<0)+" protected="+protect108.Count);
   }
  }
  // Evaluate the crush in the vehicle frame, across submeshes. Adjacent vertices on
  // separate panels receive exactly the same displacement. Leave the axle line intact.
  void Crush84(MeshFilter[] filters,Transform root,Vector3 original,string key){
   bool hatch=key=="1:29-03", covered=key=="1:29-01", truck=key=="s:11-08";
   bool red=key=="s:30-01", silver=key=="s:30-02";
   if(!hatch&&!covered&&!truck&&!red&&!silver)return;
   int count=0;float biggest=0;
   foreach(var mf in filters){
    var mesh=mf.sharedMesh;
    if(!mesh||!mesh.isReadable||Regex.IsMatch(mesh.name,"wheel|koles|shadow|tyre|tire",RegexOptions.IgnoreCase))continue;
    var toRoot=root.worldToLocalMatrix*mf.transform.localToWorldMatrix;var from=toRoot.inverse;
    var vertices=mesh.vertices;int n=0;
    for(int j=0;j<vertices.Length;j++){
     Vector3 p=toRoot.MultiplyPoint3x4(vertices[j]);
     float x=p.x*2/original.x,y=p.y/original.y,z=p.z*2/original.z;
     float Field(float a,float b,float c,float u,float v,float w){
      float i=(x-a)/u,k=(y-b)/v,l=(z-c)/w;
      float f=Mathf.Clamp01(1-i*i-k*k-l*l);return f*f*(3-2*f);
     }
     Vector3 delta=Vector3.zero;
     if(hatch){
      delta+=new Vector3(.105f,-.044f,.054f)*Field(-1,.846f,-.74f,.38f,.285f,.56f);
      delta+=new Vector3(-.007f,-.017f,-.109f)*Field(-.51f,.481f,.95f,.379f,.213f,.5f);
      delta+=new Vector3(.068f,.011f,.027f)*Field(-.983f,.352f,-.817f,.173f,.257f,.5f);
     }else if(covered){
      delta+=new Vector3(.052f,-.031f,.113f)*Field(-.41f,.59f,-.953f,.32f,.298f,.417f);
      delta+=new Vector3(.121f,-.021f,.037f)*Field(-.965f,.435f,-.89f,.18f,.31f,.478f);
     }else if(truck){
      delta+=new Vector3(.158f,-.098f,-.145f)*Field(-.917f,.53f,.89f,.19f,.43f,.65f);
      delta+=new Vector3(-.025f,-.04f,-.173f)*Field(.29f,.67f,1,.34f,.364f,.338f);
      delta+=new Vector3(-.057f,-.063f,.057f)*Field(.979f,.872f,-.84f,.27f,.274f,.65f);
     }else if(red){
      delta+=new Vector3(.152f,-.068f,.075f)*Field(-.96f,.424f,-.8f,.37f,.37f,.66f);
      delta+=new Vector3(.058f,-.14f,.041f)*Field(-.334f,.941f,-.417f,.44f,.42f,.66f);
      delta+=new Vector3(-.01f,.018f,.083f)*Field(.385f,.428f,-.936f,.32f,.31f,.473f);
     }else{
      delta+=new Vector3(-.185f,.147f,.116f)*Field(.968f,.55f,-.66f,.38f,.37f,.71f);
      delta+=new Vector3(-.039f,-.047f,-.133f)*Field(.279f,.428f,.92f,.37f,.251f,.64f);
      delta+=new Vector3(.017f,-.076f,0)*Field(.278f,.932f,.42f,.25f,.31f,.71f);
     }
     delta*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.21f,.31f,y));
     if(delta.sqrMagnitude<.00000012f)continue;
     biggest=Mathf.Max(biggest,delta.magnitude);
     p+=new Vector3(delta.x/root.localScale.x,delta.y/root.localScale.y,delta.z/root.localScale.z);
     vertices[j]=from.MultiplyPoint3x4(p);n++;
    }
    if(n==0)continue;
    var copy=Temp(Object.Instantiate(mesh));copy.name=mesh.name+"_"+key+"_84";copy.vertices=vertices;
    copy.RecalculateBounds();mf.sharedMesh=copy;count+=n;
   }
   if(Diagnostics)Debug.Log("P84_DENT "+key+" vertices="+count+" crush_mm="+Mathf.RoundToInt(biggest*1000));
  }


  void Settle92(MeshFilter[] all,Transform tr,Vector3 original,string id){
   bool red=id=="s:30-01",pale=id=="s:30-02",van=id=="1:29-01",blue=id=="1:29-03",hd=id=="s:11-08";
   if(!red&&!pale&&!van&&!blue&&!hd)return;
   int count=0,rubber=0,broken=0;
   float peak=0;
   foreach(var f in all){
    var m=f.sharedMesh;
    if(!m||!m.isReadable)continue;
    var to=tr.worldToLocalMatrix*f.transform.localToWorldMatrix;var from=to.inverse;
    var vv=m.vertices;int n=0;
    bool lid=m.name.Contains("closed_trun");
    for(int i=0;i<vv.Length;i++){
     var p=to.MultiplyPoint3x4(vv[i]);var v=p;
     float x=p.x*2/original.x,y=p.y/original.y,z=p.z*2/original.z;
     float Mask(float a,float b,float c,float w,float h,float d){
      float dx=(x-a)/w,dy=(y-b)/h,dz=(z-c)/d;
      float u=Mathf.Clamp01(1-dx*dx-dy*dy-dz*dz);
      return u*u*(3-2*u);
     }
     if(red&&lid){
      var axis=new Vector3(-1.29f,.902f,0);
      v=axis+Quaternion.AngleAxis(-19.5f,Vector3.forward)*(v-axis);
     }else if(red){
      v+=new Vector3(.087f,-.176f,.052f)*Mask(-.486f,.948f,-.53f,.47f,.344f,.76f);
      v+=new Vector3(.135f,-.036f,-.148f)*Mask(-.92f,.473f,.712f,.24f,.27f,.512f);
     }else if(pale){
      v+=new Vector3(-.193f,.148f,-.127f)*Mask(.926f,.542f,.616f,.444f,.291f,.68f);
      v.y-=.088f*Mask(.212f,.918f,.87f,.52f,.265f,.43f);
     }else if(hd){
      v+=new Vector3(-.142f,.081f,-.118f)*Mask(.901f,.39f,.578f,.19f,.17f,.49f);
      v+=new Vector3(.04f,-.208f,.15f)*Mask(-.957f,.947f,-.87f,.31f,.276f,.599f);
     }else if(blue){
      v+=new Vector3(.114f,-.196f,-.101f)*Mask(-.954f,.894f,.667f,.26f,.34f,.65f);
      v+=new Vector3(-.077f,-.042f,.147f)*Mask(-.538f,.524f,-.778f,.39f,.318f,.477f);
     }else{
      v+=new Vector3(.102f,-.216f,.1f)*Mask(-.87f,.95f,-.687f,.337f,.348f,.86f);
     }
     // Keep the contact patch level. Deform just the lower section of one tyre.
     float side=(red||blue||hd)?1:-1;float axle=hd?.744f:van?.57f:-.528f;
     if(y<.104f&&z*side>.34f&&Mathf.Abs(x-axle)<.328f){
      float flat=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((y-.018f)/.083f));
      v.z+=side*.036f*flat;v.x+=(x-axle)*.19f*flat;
      v.y=Mathf.Max(0,v.y-.052f*flat);rubber++;
     }
     if((v-p).sqrMagnitude<1e-8f)continue;
     peak=Mathf.Max(peak,(v-p).magnitude);vv[i]=from.MultiplyPoint3x4(v);n++;
    }
    bool glass=hd&&m.name.Contains("Door_L_Glass");
    if(n==0&&!glass)continue;
    var copy=Temp(Object.Instantiate(m));copy.name=m.name+"_92";copy.vertices=vv;
    if(glass){
     var ix=copy.triangles;var kept=new List<int>();
     for(int i=0;i<ix.Length;i+=3){
      var c=to.MultiplyPoint3x4((vv[ix[i]]+vv[ix[i+1]]+vv[ix[i+2]])/3f);
      var d=new Vector2((c.x-3.355f)/.426f,(c.y-1.773f)/.299f);
      if(d.sqrMagnitude<1+.127f*Mathf.Sin(c.x*54f+c.y*13f)){broken++;continue;}
      kept.Add(ix[i]);kept.Add(ix[i+1]);kept.Add(ix[i+2]);
     }
     if(kept.Count>0)copy.triangles=kept.ToArray();
    }
    copy.RecalculateBounds();f.sharedMesh=copy;count+=n;
   }
   if(Diagnostics)Debug.Log("P92_CAR "+id+" moved="+count+" tyre="+rubber+" glassTris="+broken+" peak="+Mathf.RoundToInt(peak*1000));
  }


  void GroundCar93(MeshFilter[] filters,Transform root,float plane,string id){
   // Fit the four actual tread contact patches. The imported pose includes the slope of its source road.
   var samples=new List<Vector3>();
   foreach(var f in filters){
    var r=f.GetComponent<MeshRenderer>();
    if(f.sharedMesh.name.IndexOf("_Glass",StringComparison.OrdinalIgnoreCase)>=0){
     var glassShader=Shader.Find("Passage/Glazing63")??Resources.FindObjectsOfTypeAll<Shader>().FirstOrDefault(s=>s.name=="Passage/Glazing63");
     if(!glassShader){r.enabled=false;continue;}
     var mat=Temp(new Material(glassShader){name="VAZ 2109 windscreen"});
     mat.SetColor("_Color",new Color(.095f,.133f,.145f,.18f));mat.SetFloat("_Glossiness",.30f);
     r.sharedMaterial=mat;r.shadowCastingMode=ShadowCastingMode.Off;
     continue;
    }
    foreach(var v in f.sharedMesh.vertices){
     var w=f.transform.TransformPoint(v);
     if(w.y>plane+.38f)continue;
     var p=Quaternion.Inverse(root.rotation)*(w-root.position);
     if(Mathf.Abs(p.z)>.52f&&Mathf.Abs(p.x)>.85f)samples.Add(root.InverseTransformPoint(w));
    }
   }
   if(samples.Count==0)return;
   var patch=new Vector3[4];
   for(int step=0;step<4;step++){
    for(int i=0;i<4;i++)patch[i]=Vector3.up*10000f;
    foreach(var point in samples){
     var w=root.TransformPoint(point);
     var k=(point.x>0?1:0)+(point.z>0?2:0);
     if(w.y<patch[k].y)patch[k]=w;
    }
    if(patch.Any(p=>p.y>=1000))return;
    if(step==3)break;
    var n=Vector3.Cross(patch[2]+patch[3]-patch[0]-patch[1],patch[1]+patch[3]-patch[0]-patch[2]).normalized;
    if(Vector3.Dot(n,Vector3.up)<.98f)return;
    root.rotation=Quaternion.FromToRotation(n,Vector3.up)*root.rotation;
    var top=samples.Select(v=>new{v,p=root.TransformPoint(v)}).GroupBy(a=>(a.v.x>0?1:0)+(a.v.z>0?2:0)).Max(g=>g.Min(x=>x.p.y));
    root.position+=Vector3.up*(plane-.004f-top);
   }
   Debug.Log("P93_WHEELS "+id+" mm="+string.Join(",",patch.Select(p=>Mathf.RoundToInt((p.y-plane)*1000))));
  }
  void Spawn(GameObject obj,GameModelData model,Quaternion up,string[] row){
   var tag=row[4];float F(int i)=>Num(row[i]);
   var centre=new Vector3(F(5),F(6),F(7));
   var sz=new Vector3(F(9),F(11),F(10));
   var local=Node("pose",obj.transform);
   foreach(var part in model.Parts){
    if(part.Mesh==null||part.MeshKey=="particle cross")continue;
    if(Regex.IsMatch(part.Mesh.Name??"","shadowcaster|shadow_proxy|_shdw|occluder|_collider",RegexOptions.IgnoreCase))continue;
    if(!geo.TryGetValue(part.MeshKey,out var mesh)){
     mesh=Temp(RuntimeMesh.CreateMesh(part.Mesh));
     if(!mesh.HasVertexAttribute(VertexAttribute.Tangent)&&mesh.HasVertexAttribute(VertexAttribute.Normal)&&mesh.HasVertexAttribute(VertexAttribute.TexCoord0))mesh.RecalculateTangents();geo.Add(part.MeshKey,mesh);
    }
    if(!Mat4.Decompose(part.Matrix,out var sc,out var q,out var pos))throw new IOException("bad part pose");
    var piece=Node(mesh.name,local.transform);var tr=piece.transform;
    tr.localPosition=V(pos);tr.localRotation=Q(q);tr.localScale=V(sc);
    piece.AddComponent<MeshFilter>().sharedMesh=mesh;
    var rr=piece.AddComponent<MeshRenderer>();rr.shadowCastingMode=ShadowCastingMode.TwoSided;
    rr.sharedMaterials=Enumerable.Range(0,mesh.subMeshCount).Select(m=>Paint(part.Materials.ElementAtOrDefault(m),tag,row[2])).ToArray();
   }
   var filters=local.GetComponentsInChildren<MeshFilter>();
   if(filters.Length==0)throw new IOException("no visible surfaces");
   Bounds Extent(){
    Bounds bb=default;bool once=false;
    foreach(var mf in filters){
     var b=mf.sharedMesh.bounds;
     for(int i=0;i<8;i++){
      var corner=b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));
      var v=mf.transform.TransformPoint(corner);
      if(!once){bb=new Bounds(v,Vector3.zero);once=true;}else bb.Encapsulate(v);
     }
    }
    return bb;
   }
   var dims=Extent().size;Vector3[] axes={Vector3.right,Vector3.forward,Vector3.up};
   var axis=axes.Where(a=>Mathf.Abs((up*a).y)<.65f).OrderByDescending(a=>Vector3.Dot(a,dims)).First();
   if(tag=="chair"&&Mathf.Abs((up*Vector3.right).y)<.1f)axis=Vector3.right;
   var forward=up*axis;
   var yaw=Mathf.Rad2Deg*Mathf.Atan2(forward.z,forward.x);
   local.transform.localRotation=Quaternion.AngleAxis(yaw,Vector3.up)*up;
   Bounds VertexBounds(){
    Bounds bound=default;
    bool first=true;
    foreach(var mf in filters){
     var mat=mf.transform.localToWorldMatrix;
     foreach(var vertex in mf.sharedMesh.vertices){
      Vector3 a=mat.MultiplyPoint3x4(vertex);
      if(first){first=false;bound=new Bounds(a,Vector3.zero);}else bound.Encapsulate(a);
     }
    }
    return bound;
   }
   var bound=tag=="birch"||tag=="conifer"?Extent():VertexBounds();
   var size=bound.size;
   if(Mathf.Min(size.x,size.y,size.z)<.001f||float.IsNaN(size.x+size.y+size.z)||float.IsInfinity(size.x+size.y+size.z))throw new IOException("invalid dimensions");
   Vector3 scale=new Vector3(sz.x/size.x,sz.y/size.y,sz.z/size.z);
   // These source poses were leaning against scenery. Rest the shoe on
   // its sole and turn the fabric onto its broad side before fitting to
   // the original floor anchor. Leave draped towels on furniture alone.
   float roll=0;
   switch(row[2]){
    case "Bag_cement_01":roll=31;sz.y=sz.x*.25f;break;
    case "shoe_sport_Single1":roll=52;sz=new Vector3(.283f,.134f,.127f);break;
    case "Towel_02":
     if(new[]{-2.6f,0f,.45f,4.2f,8.9f}.Any(y=>Mathf.Abs(centre.y-y)<.015f)){
      roll=-15;sz.y=sz.x*.21f;
     }
     break;
   }
   if(roll!=0){
    var rest=Node("floor pose",obj.transform);
    local.transform.SetParent(rest.transform,false);
    local.transform.localScale=scale;
    rest.transform.localRotation=Quaternion.AngleAxis(roll,Vector3.forward);
    local=rest;
    bound=VertexBounds();
    size=bound.size;
    scale=new Vector3(sz.x/size.x,sz.y/size.y,sz.z/size.z);
   }
   var centreLocal=new Vector3(bound.center.x,bound.min.y,bound.center.z);
   if(tag=="birch"||tag=="conifer"){
    centreLocal=new Vector3(0,.098f/scale.y,0);
    scale.x=Mathf.Max(scale.x,scale.y*.84f);scale.z=Mathf.Max(scale.z,scale.y*.84f);
    if(tag=="birch"){
     float seed=F(5)*1.772f+F(7)*.437f;
     float height=1+.101f*Mathf.Sin(seed);
     scale=Vector3.Scale(scale,new Vector3(1+.084f*Mathf.Cos(seed),height,1+.07f*Mathf.Sin(seed*.575f)));
     centreLocal.y=.098f/scale.y;
    }
   }
   if(tag=="truck"||tag=="car"||tag=="silver"||tag=="burgundy"||tag=="olive"||tag=="petrol"||tag=="service"||tag=="freight"||tag=="taxi")centre.y-=.022f;
   // The lowest triangles of the loose sheets coincide with the supporting
   // surface. Separate them on every deck. Only the road has raised paint.
   if(tag=="paper" && row[3].StartsWith("detail",StringComparison.Ordinal))
    centre.y+=Mathf.Abs(centre.y)<.001f ? .014f : .004f;
   local.transform.localPosition=-centreLocal;
   obj.transform.localScale=scale;obj.transform.localRotation=Quaternion.Euler(0,F(8),0);obj.transform.localPosition=centre;
   if(row[3]=="V19_b:35_0663" && row[2]=="Toilet_brush_1"){
    // Keep cleaning equipment with the adjacent bucket, away from the swing.
    obj.transform.localScale=Vector3.Scale(scale,new Vector3(.69f,.81f,.69f));
    obj.transform.localRotation=Quaternion.Euler(0,104,0)*Quaternion.Euler(11,0,0);
    obj.transform.localPosition=new Vector3(-19.455f,-2.564f,-23.105f);
   }
   Crush84(filters,obj.transform,size,row[3]);
   Settle92(filters,obj.transform,size,row[3]);
   if(row[2].Contains("VAZ_2109"))GroundCar93(filters,obj.transform,F(6),row[3]);
   if(row[3]=="P117_b:02-03"&&row[2]=="cardboard_box"){
    // Close the sagging lid under the folded towel. Keep the deck and
    // leading edges fixed, with a slight crease at the taped seam.
    float lid=F(6)+F(11);
    foreach(var f in filters){
     var source=f.sharedMesh;
     var points=source.vertices;
     var matrix=f.transform.localToWorldMatrix;
     var inverse=matrix.inverse;
     bool changed=false;
     for(int i=0;i<points.Length;i++){
      var p=matrix.MultiplyPoint3x4(points[i]);
      float sag=lid-p.y;
      if(sag<=0||sag>=.123f)continue;
      p.y+=sag*.98f*Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.123f,.054f,sag));
      points[i]=inverse.MultiplyPoint3x4(p);changed=true;
     }
     if(!changed)continue;
     var fitted=Temp(Object.Instantiate(source));
     fitted.name=source.name+"_loaded";fitted.vertices=points;
     fitted.RecalculateBounds();f.sharedMesh=fitted;
    }
   }
   if(row[3]=="s:30-05"&&row[2]=="birch03"){
    var capsule=GameObject.Find("Contact s:30-05 birch");
    if(capsule && capsule.scene==obj.scene && (capsule.transform.position-obj.transform.position).sqrMagnitude<.0004f){
     // Keep the original seed and the centre of the soil patch. Both
     // the trunk and the existing hit volume move into the planting bed.
     var away=Vector3.back*.35f;
     obj.transform.position+=away;
     capsule.transform.position+=away;
     float Gap116(Vector3 p)=>new Vector2(p.x+15f,p.z-5f).magnitude-42f;
     float clearance=99f,previous=99f;
     int near=0,drawnBack=0;
     foreach(var f in filters){
      var mat=f.transform.localToWorldMatrix;
      var inverse=f.transform.worldToLocalMatrix;
      var mesh=f.sharedMesh;
      var points=mesh.vertices;
      bool edited=false;
      for(int vi=0;vi<points.Length;vi++){
       var p=mat.MultiplyPoint3x4(points[vi]);
       var oldPoint=p;
       // Taper only wall-facing branches into the free space in front of
       // the curved facade. The radial map has slope 1 at the join and
       // stays monotone. Keep the root, trunk collider and crown tip fixed.
       var gap=Gap116(p);
       if(gap<.97f && p.y>1.3f && p.y<11.5f){
        float weight=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(1.3f,1.6f,p.y))*
                     Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(11.5f,9.5f,p.y));
        float next=.35f+.62f*Mathf.Exp((gap-.97f)/.62f);
        p+=new Vector3(p.x+15f,0,p.z-5f).normalized*((next-gap)*weight);
        points[vi]=inverse.MultiplyPoint3x4(p);
        edited=true;drawnBack++;
       }
       if(p.y<1.6f||p.y>8.85f)continue;
       previous=Mathf.Min(previous,Gap116(oldPoint-away));
       clearance=Mathf.Min(clearance,Gap116(p));
       near++;
      }
      if(edited){
       var crown=Temp(Object.Instantiate(mesh));
       crown.name=mesh.name+"_117";crown.vertices=points;
       crown.RecalculateBounds();f.sharedMesh=crown;
      }
     }
     if(Diagnostics) File.WriteAllText(auditDir+"/tree116.txt",FormattableString.Invariant($"sample={near} old={previous:F4} new={clearance:F4} z={obj.transform.position.z:F3} hit={capsule.transform.position.z:F3} moved={drawnBack}"));
    }
   }
   Contact104(obj.transform,row[3],size);
   if(Regex.IsMatch(tag,"^(truck|car|silver|burgundy|olive|petrol|service|freight|taxi|wreck|stripped|sofa|chair|lounge|office|bench)$"))
     Contact09(obj.transform,size,(F(6)+.016f-centre.y)/scale.y);
   if(row[2].Contains("VAZ_2109")){
    var contact=obj.transform.Find("Контакт с грунтом");
    if(contact){contact.rotation=Quaternion.Euler(0,F(8),0);contact.position=new Vector3(F(5),F(6)+.012f,F(7));}
   }
   foreach(var id in row[12].Split(',')){
    if(!byId.TryGetValue(id,out var targets))continue;
    foreach(var rr in targets){
     if(tag=="office"&&rr.name!="part"&&rr.name!="top")continue;
     if(rr.name=="stain"||rr.name=="grit"||rr.name=="paper08"||rr.name=="rubble")continue;
     rr.forceRenderingOff=true;muted.Add(rr);
    }
   }
   if(tag=="set19")Placed63(row[3],obj.transform);
   report.Add(string.Join("\t","placed",row[3],row[2],tag,size.ToString("F2"),scale.ToString("F2"),filters.Length,centreLocal.ToString("F2"),row[12]));
  }
 }
}
