using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
internal static partial class LocalLibrary {
 static string[][] anchors63;
 static readonly HashSet<string> linked63=new HashSet<string>();
 static void Clear63(){anchors63=null;linked63.Clear();}
 static void Placed63(string key,Transform obj){
  if(!linked63.Add(key))throw new IOException("Duplicate placement "+key);
 }
 static void Extra63(){
  Clear63();
  anchors63=File.ReadLines(Path.Combine(dir,"anchors63.tsv")).Select(s=>s.Split('\t'))
    // This is the searchable duffel. Reserve the silhouette for usable containers.
    .Where(r=>!IsLoot104(r[2])&&(r[0]!="bundle"||Scenery104(r[2]))).ToArray();
  var models=new Dictionary<string,MeshFilter>();
  foreach(var row in anchors63.Where(r=>r[0]=="bundle")){
   string code=row[2];
   if(!models.TryGetValue(code,out var source))models.Add(code,source=Model(Local(code)));
   if(!source)continue;
   var go=new GameObject(row[3]);go.transform.SetParent(loose.transform,false);
   var yaw=Quaternion.Euler(0,Num(row[8]),0);
   go.AddComponent<MeshFilter>().sharedMesh=source.sharedMesh;
   go.transform.rotation=Quaternion.Inverse(source.transform.root.rotation)*source.transform.rotation;
   go.transform.localScale=source.transform.lossyScale;
   var mr=go.AddComponent<MeshRenderer>();
   mr.sharedMaterials=source.GetComponent<MeshRenderer>().sharedMaterials.Select(Adapt).ToArray();
   var b=mr.bounds;var center=new Vector3(b.center.x,b.min.y,b.center.z);
   go.transform.position=new Vector3(Num(row[5]),Num(row[6]),Num(row[7]))-yaw*center;
   go.transform.rotation=yaw*go.transform.rotation;
   Placed63(row[3],go.transform);
  }
 }
 static void Complete63(){
  Debug.Log("PASSAGE_ANCHORS linked="+linked63.Count+" expected="+anchors63.Length);
  if(linked63.Count!=anchors63.Length)Debug.LogWarning("Passage: absent local keys "+string.Join(",",anchors63.Select(e=>e[3]).Except(linked63).Take(12)));
 }
 static bool IsLoot104(string name){
  if(name.StartsWith("item_",StringComparison.OrdinalIgnoreCase)||name.StartsWith("scontainer_",StringComparison.OrdinalIgnoreCase))return true;
  switch(name.ToLowerInvariant()){
   case "bag_sport":case "bag_01":case "suitcase_01":case "suitcase_02":case "suitcase_plastic":
   case "card_file_02_a":case "pc_old_01":case "ptor_toolbox1":case "ptor_toolbox2":return true;
   default:return false;
  }
 }
}
