Shader "Passage/LowCloud98" {
 SubShader {
  Tags {"Queue"="Transparent-490" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True"}
  Pass {
   Cull Off ZWrite Off ZTest LEqual
   Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vs
   #pragma fragment ps
   #pragma target 3.0
   #include "UnityCG.cginc"
   float _PassazhSky,_PassazhRain;
   float4 _PassazhResponse92;
   float4 _CloudLight98;
   struct sky98{float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
   sky98 vs(float4 v:POSITION) {
    sky98 o;
    // At infinity in view space. Leave all scene depth, glass and foliage intact.
    #if defined(UNITY_REVERSED_Z)
     o.pos=float4(v.xy,0.,1.);
    #else
     o.pos=float4(v.xy,1.,1.);
    #endif
    float3 ray=float3((v.x+UNITY_MATRIX_P[0][2])/UNITY_MATRIX_P[0][0],
                      (v.y+UNITY_MATRIX_P[1][2])/UNITY_MATRIX_P[1][1],-1.);
    // The projected eye ray is -Z forward. Invert the actual draw view
    // (including roll and optic views) by transposing its orthonormal basis.
    // A transform's cameraToWorld can use the opposite forward convention.
    o.ray=mul(ray,(float3x3)UNITY_MATRIX_V);
    return o;
   }
   float hash98(float2 p){
    float3 p3=frac(p.xyx*float3(.1031,.11369,.13787));
    p3+=dot(p3,p3.yzx+19.19);
    return frac((p3.x+p3.y)*p3.z);
   }
   float fog98(float2 p){
    float2 g=floor(p),u=frac(p);u=u*u*(3.-2.*u);
    return lerp(lerp(hash98(g),hash98(g+float2(1,0)),u.x),
                lerp(hash98(g+float2(0,1)),hash98(g+1.),u.x),u.y);
   }
   float2 stretch98(float2 p){return float2(1.73*p.x+1.12*p.y,1.73*p.y-1.12*p.x)+8.92;}
   float field98(float2 p){
    float f=.50*fog98(p);
    p=stretch98(p);f+=.271*fog98(p);
    p=stretch98(p);f+=.142*fog98(p);
    p=stretch98(p);return f+.087*fog98(p);
   }
   half4 ps(sky98 i):SV_Target {
    float3 dir=normalize(i.ray);
    // Cover every unoccupied depth sample. A hard cutoff here exposed the
    // bright native sky whenever the player tilted their head up.
    clip(_PassazhResponse92.x-.5);
    float height=max(dir.y,.0);
    float2 p=dir.xz*1.72/sqrt(height*height+.016);
    p+=float2(.0016,-.0009)*_Time.y+float2(2.65,7.23);
    float2 warp=float2(fog98(p*.85),fog98(p*.89-9.17))-.5;
    p+=.53*warp;
    float2 light=normalize(_CloudLight98.xz+float2(.001,.002));
    float base=field98(p);
    float upwind=field98(p+light*.102);
    float2 detail=p*12.7+warp;
    float strength=1.-smoothstep(.42,1.2,length(fwidth(detail)));
    float ripples=(fog98(detail)+.55*fog98(stretch98(detail))-.775)*strength;
    float mass=base+.093*ripples;
    float cover=smoothstep(.317,.531,mass+.06574);
    float high=saturate(.6+1.27*(base-upwind)+.16*ripples);
    float falloff=smoothstep(.015,.245,height);
    float3 stratus=lerp(float3(.278,.315,.354),float3(.655,.67,.67),saturate(high+.39-1.03*mass));
    float3 blue=lerp(float3(.477,.576,.652),float3(.33,.435,.558),smoothstep(.08,.81,height));
    float3 sky=lerp(lerp(blue,float3(.472,.511,.543),.6916),stratus,cover);
    sky+=pow(saturate(dot(dir,_CloudLight98.xyz)),9.)*(.067-.056*cover);
    float3 horizon=lerp(float3(.284,.312,.329),float3(.547,.578,.602),
                       smoothstep(-.215,.018,dir.y));
    sky=lerp(horizon,sky,falloff);
    // EFT exposes the sky well above diffuse white for this cloudy sky.
    // Keep the fill in linear camera range before its tonemapper.
    sky=pow(max(.0001,sky),1.43)*.49;
    return half4(sky,saturate(_PassazhSky));
   }
   ENDCG
  }
 }
 Fallback Off
}
