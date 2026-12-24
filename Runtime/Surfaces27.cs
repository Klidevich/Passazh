using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Obj=UnityEngine.Object;
internal static partial class LocalLibrary {
 // Only our Faceted material uses these six per-renderer inputs. Give
 // equivalent overrides the same material so Unity can submit a static batch.
 // Never replace an unrelated property block or touch the EFT originals.
 static readonly Dictionary<(Material,Texture,Texture,Texture,float,float,float),Material> shared97
   =new Dictionary<(Material,Texture,Texture,Texture,float,float,float),Material>();
 static void Pool97(PassageRoot view,HashSet<MeshRenderer> exclude){
  var block=new MaterialPropertyBlock();
  int replaced=0;
  foreach(var r in view.GetComponentsInChildren<MeshRenderer>()){
   if(!r.enabled||!r.HasPropertyBlock()||exclude.Contains(r)||r.forceRenderingOff||
     !r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Faceted"||r.sharedMaterials.Length!=1||
     r.GetComponentInParent<EFT.Interactive.Door>())continue;
   r.GetPropertyBlock(block);
   var m=r.sharedMaterial;
   Texture T(string k)=>block.GetTexture(k)??m.GetTexture(k);
   float F(string k)=>block.HasFloat(k)?block.GetFloat(k):m.GetFloat(k);
   var key=(m,T("_MainTex"),T("_Aggregate28"),T("_StoneN28"),F("_Wear28"),F("_Depth28"),F("_Role28"));
   if(!shared97.TryGetValue(key,out var copy)){
    copy=new Material(m){name=m.name,hideFlags=HideFlags.HideAndDontSave};
    copy.SetTexture("_MainTex",key.Item2);copy.SetTexture("_Aggregate28",key.Item3);
    copy.SetTexture("_StoneN28",key.Item4);copy.SetFloat("_Wear28",key.Item5);
    copy.SetFloat("_Depth28",key.Item6);copy.SetFloat("_Role28",key.Item7);
    shared97.Add(key,copy);
   }
   r.sharedMaterial=copy;r.SetPropertyBlock(null);replaced++;
  }
  Debug.Log("P97_MATS pooled="+replaced+" combinations="+shared97.Count);
 }
 static void Bind27(PassageRoot view,Dictionary<string,Texture> stock27){
  var previous=new HashSet<MeshRenderer>(view.GetComponentsInChildren<MeshRenderer>().Where(r=>r.HasPropertyBlock()));

  var mats=Resources.FindObjectsOfTypeAll<MeshRenderer>().Where(r=>r.gameObject.scene==view.go.scene).SelectMany(r=>r.sharedMaterials).Where(m=>m&&m.hideFlags!=0).Distinct().ToArray();
  Texture Map(Material m,string key)=>m.HasProperty(key)?m.GetTexture(key):null;
  var report=new List<string>();
  foreach(var m in mats){
   var normal=Map(m,"_SurfaceN")??Map(m,"_BumpMap");
   var spec=Map(m,"_SurfaceS")??Map(m,"_MetallicGlossMap");
   report.Add(string.Join("\t",m.name,m.shader.name,Map(m,"_MainTex")?Map(m,"_MainTex").name:"-",normal?normal.name:"-",spec?spec.name:"-"));
  }
  var counts=new Dictionary<string,int>();
  foreach(var mr in view.GetComponentsInChildren<MeshRenderer>()){
   if(!mr.name.StartsWith("73/")&&!mr.name.StartsWith("63/")&&!mr.name.StartsWith("48/")&&!mr.name.StartsWith("47/")&&!mr.name.StartsWith("27/")&&!mr.name.StartsWith("46/")&&!mr.name.StartsWith("37/"))continue;
   var type=mr.name.Substring(3);string use=type=="frame"?"railing":type=="pipe"?"tubing":type=="cast"?"metalbin":type=="cement"?"concrete":"";
   if(use.Length==0||!stock27.TryGetValue(use,out var tx)||!tx)continue;
   var block=new MaterialPropertyBlock();mr.GetPropertyBlock(block);
   block.SetTexture("_MainTex",tx);mr.SetPropertyBlock(block);
   counts[tx.name]=counts.TryGetValue(tx.name,out var n)?n+1:1;
  }
  DetailSources28(view,mats);
  Pool97(view,previous);
  if(Diagnostics){
   var missing=new List<string>();
   foreach(var target in Resources.FindObjectsOfTypeAll<MeshRenderer>().Where(x=>x.gameObject.scene==view.go.scene&&x.enabled)){
    var mf=target.GetComponent<MeshFilter>();if(!mf||!mf.sharedMesh)continue;
    int index=0;
    foreach(var mat in target.sharedMaterials){
     if(mat&&mat.hideFlags!=0&&!Map(mat,"_MainTex")){
      string item=target.name;
      missing.Add(string.Join("\t",item,mf.sharedMesh.name,index,mat.name,mat.shader.name,
        index<mf.sharedMesh.subMeshCount?mf.sharedMesh.GetIndexCount(index).ToString():"extra",
        target.forceRenderingOff?"off":"active"));
     }
     index++;
    }
   }
   File.WriteAllLines(auditDir+"/untextured73.tsv",missing.OrderBy(l=>l));
   File.WriteAllLines(auditDir+"/bindings46.tsv",report.OrderBy(r=>r));
   File.WriteAllLines(auditDir+"/reused46.tsv",counts.Select(pair=>pair.Key+"\t"+pair.Value));
  }
  Debug.Log("P46_LOCAL sets="+mats.Length+" physical="+counts.Values.Sum()+" normal="+report.Count(l=>l.Split('\t')[3]!="-")+" spec="+report.Count(l=>l.Split('\t')[4]!="-"));
 }
 static void DetailSources28(PassageRoot view,Material[] mats){
  Material Find(string name)=>mats.FirstOrDefault(m=>m&&m.name==name&&m.HasProperty("_MainTex")&&m.mainTexture);
  var brick=Find("City_Brick_Rubble_01")??Find("Bricks_Rubble_albedo");
  var cast=Find("Lighthouse_Metal_Rust Blue")??Find("Factory_painted_metal_VP_Grey");
  var paint=Find("Factory_painted_metal_VP_Grey");
  var wood=Find("Reserve_Wood_Old_Dirt")??Find("City_WoodPlanks_Light 1");
  var sheet=Find("Cardboard_crumpled");
  var office=Find("City_Office_wall_panel_02");
  var plaster=Find("City_Wall_Paint_White 1");
  var vinyl=Find("City_plastic_grey_floor");
  var print=Find("book_paper_d");
  var boards=Find("City_WoodPlanks_Light 1");
  var road=Find("crushed_concreate_d")??vinyl??plaster;
   var rubble=Find("debris_rubble_pile_01")??brick;
   var paintBrick=Find("Factory_Brick_broken_01")??brick;
   var trash=Find("trash_paper_d")??print;
   var iron=Find("metal_garbage_tile")??cast;
   var source=new List<string>();
  var block=new MaterialPropertyBlock();
  int letters113=0,brick113=0;
  foreach(var r in view.GetComponentsInChildren<MeshRenderer>()){
   if(!r.enabled||!r.sharedMaterial||r.sharedMaterial.shader.name!="Passage/Faceted")continue;
   string key=r.name.StartsWith("73/")||r.name.StartsWith("63/")||r.name.StartsWith("48/")||r.name.StartsWith("47/")||r.name.StartsWith("46/")||r.name.StartsWith("37/")||r.name.StartsWith("28/")||r.name.StartsWith("27/")?r.name.Substring(3):r.name;
   bool wall=key=="wall"||key=="skin"||key=="soffit"||key=="floor";
   bool mainPipe=key=="part"&&r.GetComponent<MeshFilter>().sharedMesh.name.StartsWith("b:27-0")&&r.bounds.size.x>20f;
   bool pipe=mainPipe||key=="pipe"||key=="tubing"||key=="cast"||key=="frame"||key=="railing"||key=="zinc";
   bool plank=(key=="part"&&r.sharedMaterial.name=="wood")||key=="wood"||key=="board"||key=="ply";
   bool paper=key=="paper"||key=="paper08";
   var m=key=="brick"?paintBrick:key=="cement"?road:key=="cast"?iron:key=="dust"||key=="rubble"?rubble:key=="paper08"?trash:
     key=="lime"||key=="paint"?plaster:key=="board"?boards:key=="paper"?print:
    key=="floor"?(r.sharedMaterial.name=="check"?vinyl:road):key=="plinth"||key=="trim"?office:wall||key=="brick"||key=="cement"||key=="dust"||key=="rubble"||key=="chipped"?brick:
    pipe?(key=="frame"||key=="railing"?paint:cast):plank?wood:paper?sheet:null;
   string mesh113=key=="paint"||key=="brick"?r.GetComponent<MeshFilter>()?.sharedMesh?.name:null;
   bool letter=mesh113=="27|s:01|paint";
   bool masonry=mesh113=="48|arch-0|brick"||mesh113=="48|arch-1|brick"||mesh113=="48|arch-2|brick";
   if(letter&&paint)m=paint;
   if(!m)continue;
   if(letter)letters113++;
   if(masonry)brick113++;
   r.GetPropertyBlock(block);block.SetTexture("_Aggregate28",m.mainTexture);
   float weight=letter?.27f:masonry?.40f:mainPipe?.61f:wall?.219f:pipe?.44f:plank?.41f:paper?.24f:.61f;
   block.SetFloat("_Wear28",weight);
   block.SetFloat("_Role28",masonry?-1f:key=="floor"?1f:key=="soffit"?2f:wall?3f:key=="frame"?5f:pipe?4:0);
   if(m.HasProperty("_SurfaceN")&&m.GetTexture("_SurfaceN")){
    block.SetTexture("_StoneN28",m.GetTexture("_SurfaceN"));block.SetFloat("_Depth28",weight*(letter?.38f:masonry?.56f:.84f));
   }
   r.SetPropertyBlock(block);
   source.Add(key+"\t"+m.name+"\t"+m.mainTexture.name);
  }
  string assignment="P114 facade paint="+letters113+" relief="+brick113+" metal="+(paint?paint.name:"unavailable")+" brick="+(paintBrick?paintBrick.name:"unavailable");
  Debug.Log(assignment);
  if(Diagnostics)File.WriteAllText(auditDir+"/facade114.txt",assignment);
  if(Diagnostics)File.WriteAllLines(auditDir+"/sources46.tsv",source.OrderBy(x=>x));
  Debug.Log("P46_STOCK detail="+source.Count+" materials="+source.Select(x=>x.Split('\t')[1]).Distinct().Count());
 }
}
