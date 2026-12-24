using UnityEngine;
using UnityEditor.AssetImporters;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System;

[ScriptedImporter(1,"p8mesh")]
public sealed class PassageGeometry : ScriptedImporter {
 static string Word(BinaryReader r){return Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));}
 public override void OnImportAsset(AssetImportContext ctx){
   var sb=new StringBuilder();int count;
   using(var b=new BinaryReader(File.OpenRead(ctx.assetPath))){
    count=b.ReadInt32();
    for(int j=0;j<count;j++){
     var id=Word(b);var room=Word(b);var part=Word(b);var surface=Word(b);var label=Word(b);var place=Word(b);
     int n=b.ReadInt32();int solid=b.ReadInt32();
     var points=new Vector3[n];var uv=new Vector2[n];var color=new Color32[n];var t=new int[n];
     for(int i=0;i<n;i++){
      points[i]=new Vector3(b.ReadSingle()-75f,b.ReadSingle(),75f-b.ReadSingle());
      t[i]=i%3==0?i:(i%3==1?i+1:i-1);
     }
     for(int i=0;i<n;i++){
      Color c=(Color)new Color32(b.ReadByte(),b.ReadByte(),b.ReadByte(),b.ReadByte());
      color[i]=QualitySettings.activeColorSpace==ColorSpace.Linear?c:c.gamma;
     }
     for(int i=0;i<n;i++)uv[i]=new Vector2(b.ReadSingle(),1-b.ReadSingle());
     var mesh=new Mesh();mesh.indexFormat=n>=65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
     var key=id+"|"+room+"|"+part;
     mesh.name=key;mesh.vertices=points;mesh.colors32=color;mesh.uv=uv;mesh.triangles=t;
     mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
     var pivot=mesh.bounds.center; pivot.y=mesh.bounds.min.y;
     for(int i=0;i<n;i++)points[i]-=pivot;
     mesh.vertices=points;mesh.RecalculateBounds();
     ctx.AddObjectToAsset(key,mesh);
     sb.AppendLine(string.Join("\t",key,surface,label,place,solid,pivot.x.ToString("R",System.Globalization.CultureInfo.InvariantCulture),pivot.y.ToString("R",System.Globalization.CultureInfo.InvariantCulture),pivot.z.ToString("R",System.Globalization.CultureInfo.InvariantCulture)));
    }
    if(b.BaseStream.Position!=b.BaseStream.Length)throw new IOException("Stream length mismatch");
   }
   var index=new TextAsset(sb.ToString());index.name="Model";
   ctx.AddObjectToAsset("rows",index);ctx.SetMainObject(index);
 }
}
