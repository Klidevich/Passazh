Shader "Hidden/Passage/Depth103" {
 SubShader {
  Tags { "Queue" = "Geometry-100" "RenderType" = "Opaque" "DisableBatching"="True" }
  Pass {
   Name "PRIME103"
   Tags { "LightMode" = "Deferred" }
   ColorMask 0 0
   ColorMask 0 1
   ColorMask 0 2
   ColorMask 0 3
   ZWrite On
   ZTest LEqual
   Cull Off
   Offset 1, 4
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vs
   #pragma fragment ps
   #include "UnityCG.cginc"
   float4 vs(float4 p:POSITION):SV_POSITION {
    float4 v=UnityObjectToClipPos(p);
    // Keep the actual surface in front even at long range.
    #if defined(UNITY_REVERSED_Z)
     v.z-=abs(v.z)*.0001;
    #else
     v.z+=abs(v.w-v.z)*.0001;
    #endif
    return v;
   }
   void ps() {}
   ENDCG
  }
 }
 Fallback Off
}
