using System;
using System.IO;
using UnityEngine;
internal static class Roof92 {
 const int W=1024;
 static Texture2D texture, depth;
 // Horizontal distance to open sky, in thirds of a grid cell. Unlike the
 // binary rain mask this is filtered, so a wall does not acquire a bright seam.
 static void Shade104(){
  var d=new byte[W*W];
  for(int n=0;n<d.Length;n++)d[n]=(byte)(heights[n]>65?120:0);
  for(int s=1;s>=-1;s-=2){
   for(int y=1;y<W-1;y++)for(int x=1;x<W-1;x++){
    int n=s>0?y*W+x:d.Length-1-(y*W+x);
    if(d[n]==0)continue;
    int axial=3+Math.Min(d[n-s],d[n-s*W]);
    int diagonal=4+Math.Min(d[n-s*W-1],d[n-s*W+1]);
    d[n]=(byte)Math.Min((int)d[n],Math.Min(axial,diagonal));
   }
  }
  depth=new Texture2D(W,W,TextureFormat.RGBA32,false,true){name="Passage daylight depth",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
  depth.LoadRawTextureData(Interior108.Pack(d,W));
  depth.Apply(false,true);
  Shader.SetGlobalTexture("_PassazhDepth104",depth);
 }
 static byte[] heights;
 internal static void Load(){
  using(var stream=typeof(Roof92).Assembly.GetManifestResourceStream("Passage.Roof92"))
  using(var reader=new BinaryReader(stream))heights=reader.ReadBytes(W*W);
  if(heights.Length!=W*W)throw new InvalidDataException("Roof grid size");
  texture=new Texture2D(W,W,TextureFormat.R8,false,true){name="Passage dry cover",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  texture.LoadRawTextureData(heights);
  texture.Apply(false,true);
  Shader.SetGlobalTexture("_PassazhRoof92",texture);
  Shade104();
 }
 internal static bool Dry(Vector3 v){
  if(heights==null)return false;
  int i=Mathf.FloorToInt((v.x+80)*6.4f),j=Mathf.FloorToInt((v.z+80)*6.4f);
  return i>=0 && j>=0 && i<W && j<W && heights[j*W+i]*.1f-5f>v.y+.12f;
 }
 internal static void Clear(){
  heights=null;
  Shader.SetGlobalTexture("_PassazhRoof92",Texture2D.blackTexture);
  if(texture)UnityEngine.Object.Destroy(texture);
  Shader.SetGlobalTexture("_PassazhDepth104",Texture2D.blackTexture);
  if(depth)UnityEngine.Object.Destroy(depth);
  depth=null;
  texture=null;
 }
}
