using System;

// Build the three floor masks when the existing roof texture is uploaded.
// The red channel is the original sky distance, byte for byte.
internal static class Interior108 {
 internal static byte[] Pack(byte[] depth,int width){
  if(depth.Length!=width*width)throw new ArgumentException("Expected square roof grid",nameof(depth));
  var rgba=new byte[depth.Length*4];
  for(int n=0;n<depth.Length;n++)rgba[n*4]=depth[n];
  float scale=width/160f;
  // XZ extents in map metres. Smooth shoulders keep doors and stairs continuous.
  void Pool(int band,float x0,float x1,float z0,float z1,float shoulder,float strength=1f){
   int left=Math.Max(0,(int)((x0+80f-shoulder)*scale));
   int right=Math.Min(width-1,(int)((x1+80f+shoulder)*scale));
   int bottom=Math.Max(0,(int)((z0+80f-shoulder)*scale));
   int top=Math.Min(width-1,(int)((z1+80f+shoulder)*scale));
   for(int row=bottom;row<=top;row++){
    float z=(row+.5f)/scale-80f;
    float dz=Math.Max(0f,Math.Max(z0-z,z-z1));
    for(int col=left;col<=right;col++){
     float x=(col+.5f)/scale-80f;
     float dx=Math.Max(0f,Math.Max(x0-x,x-x1));
     float t=1f-Math.Min(1f,(float)Math.Sqrt(dx*dx+dz*dz)/shoulder);
     int i=4*(row*width+col)+band;
     byte value=(byte)(255f*strength*t*t*(3f-2f*t)+.5f);
     if(value>rgba[i])rgba[i]=value;
    }
   }
  }
  // Basement cross passage, ventilation, heat exchangers, switchboard,
  // heating bend and boiler stairs (b:02-05, b:28, b:L7).
  Pool(1,-16.1f,-13.6f,19f,32f,2.1f);
  Pool(1,-22.6f,-19.6f,12.6f,14.7f,2.4f);
  Pool(1,-12.4f,-9.4f,14.2f,15.8f,2.2f);
  Pool(1,-23.1f,-21.5f,31.2f,34.8f,2.3f);
  Pool(1,-16.5f,-13.5f,47.5f,50f,2.4f);
  Pool(1,-53.5f,-51.4f,53.8f,58.4f,2.4f);
  // Return some bounce to the three lower landings and service turn.
  // Leave upper rooms and the rest of the basement on the original curves.
  Pool(1,2.25f,5.9f,14.4f,18.3f,1.8f); // b:L5
  Pool(1,-49.2f,-45.5f,1.1f,4.6f,1.8f); // b:L1
  Pool(1,-32.2f,-29.4f,-27.9f,-23.9f,1.8f); // b:L2
  Pool(1,46.6f,49.8f,13.4f,16.9f,1.9f,.85f); // b:11
  // Service aisles. Feather across a full bay and keep the walls in shadow.
  Pool(1,-46.2f,-42.9f,-8.2f,-5.7f,2.3f,.87f); // b:32
  Pool(1,-22.65f,-20.3f,15.2f,17.4f,1.65f,.7f); // b:03
  Pool(1,-22.65f,-20.4f,26.2f,28.2f,1.9f,.76f); // b:06
  Pool(1,18.55f,20.72f,15.45f,17.3f,1.9f,.7f); // b:14
  Pool(1,12.95f,14.7f,6.6f,8.35f,1.9f,.68f); // b:21
  Pool(1,20.8f,23.1f,5.25f,7.1f,1.85f,.7f); // b:23
  Pool(1,-43.95f,-42.15f,2.12f,3.8f,1.75f,.63f); // b:29
  Pool(3,-16.9f,-15.4f,15.25f,16.6f,1.4f,.66f); // 2:03
  Pool(3,-55.95f,-54.25f,3.35f,4.7f,1.4f,.58f); // 2:41
  Pool(2,16.7f,18.6f,59.3f,60.9f,1.5f,.66f); // a:06
  // Longitudinal and transverse circulation on two levels.
  Pool(2,-13f,45f,10.4f,12.6f,1.65f);
  Pool(2,-16.1f,-13.6f,11.4f,32f,1.8f);
  Pool(3,-13f,38f,10.4f,12.4f,1.65f);
  Pool(3,-16.1f,-13.6f,11.4f,32f,1.8f);
  Pool(3,-22.7f,-20.4f,15.1f,18.1f,2f,.65f); // former wash bay
  Pool(3,-24.9f,-21.6f,-28.9f,-26.8f,2f); // dressing room
  // East of x=41 only the roof radio room uses alpha.
  Pool(3,43.2f,46.6f,10.4f,12.5f,2f);
  return rgba;
 }
}
