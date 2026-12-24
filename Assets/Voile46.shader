Shader "Passage/Voile46"{
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #include "UnityCG.cginc"
 #pragma vertex vert
 #pragma fragment frag
 struct Out {float4 pos:SV_POSITION; float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 Out vert(appdata_base input){
   Out o;o.pos=UnityObjectToClipPos(input.vertex);o.uv=input.texcoord.xy;
   o.wp=mul(unity_ObjectToWorld,input.vertex).xyz;o.n=UnityObjectToWorldNormal(input.normal);return o;
 }
 float4 _CloudLight98;
 fixed4 frag(Out a):SV_Target{
   float2 p=float2(a.wp.z+.4*a.wp.x,a.wp.y);
   float2 thread=a.uv*float2(112,202);
   float2 phase=6.2831853*thread;
   float2 weave=cos(phase)*(1.-smoothstep(1.05,3.14,fwidth(phase)));
   float g=sin(17.*a.uv.x+a.uv.y*(.58+.39*abs(cos(9.*a.uv.x-25.215))));
   float2 width=max(fwidth(a.uv),.0001);
   float2 rim=smoothstep(0.,max(width*2.1,float2(.009,.005)),min(a.uv,1.-a.uv));
   float slit=p.x+24.4+.12*sin(p.y*1.6)+.01;
   float tear=smoothstep(.009,.031+fwidth(slit),abs(slit));
   // The pleats now form one continuous layer. Looking along the weave
   // passes through more thread. Bound the path length at grazing angles
   // so the window is still visible and fine folds cannot become opaque.
   float facing=abs(dot(normalize(a.n),normalize(_WorldSpaceCameraPos-a.wp)));
   float path=rsqrt(.24+.76*facing*facing);
   float trans=abs(dot(normalize(a.n),_CloudLight98.xyz));
   float scatter=.65+.135*trans+.087*g+.031*(weave.x+weave.y);
   half3 dye=half3(.274,.258,.205);
   float coverage=1.-pow(.68-.019*g-.014*weave.y,path);
   return half4(dye*scatter,coverage*tear*rim.x*rim.y);
 }
 ENDCG
 }
 }
}
