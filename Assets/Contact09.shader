Shader "Passage/Underbody" {
 SubShader {
 Tags { "Queue"="Transparent-50" "RenderType"="Transparent" "IgnoreProjector"="True" }
 Pass {
 ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha Offset -1,-1
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f {float4 p:SV_POSITION; float2 uv:TEXCOORD0;};
 v2f vert(appdata_base input){
  v2f o; o.p=UnityObjectToClipPos(input.vertex); o.uv=input.texcoord.xy;return o;
 }
 fixed4 frag(v2f input):SV_Target{
  float2 q=abs(input.uv*2.-1.);
  float d=length(q*q);
  return fixed4(.043,.038,.033,.69*(1.-smoothstep(.24,1.,d)));
 }
 ENDCG
 }
 }
}
