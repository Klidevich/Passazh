Shader "Passage/Residue27" {
 Properties{ _MainTex("UV",2D)="white"{} _Gloss("Water",Range(0,1))=0
  _Soil124("Dry residue",Range(0,1))=0 }
 SubShader{
  Tags{"Queue"="Transparent-20" "RenderType"="Transparent" "IgnoreProjector"="True"}
  ZWrite Off Cull Off Offset -1,-1
  CGPROGRAM
  #pragma target 3.0
  #pragma surface surf Standard alpha:premul fullforwardshadows finalcolor:residue124
  half _Soil124;
  half _Gloss;
  half4 _PassazhResponse92;
  sampler2D _Passage48Color;
  float _Passage48Y, _Passage48Active;
  float4x4 _Passage48VP;
  struct Input { float2 uv_MainTex; float4 color:COLOR; float3 worldPos; };
  sampler2D _MainTex;
  float n(float2 p){float2 i=floor(p),f=frac(p); f=f*f*(3-2*f);float4 a=frac(sin(dot(i,float2(37.39,97.93))+float4(0,37.39,97.93,135.32))*4181.548);return lerp(lerp(a.x,a.y,f.x),lerp(a.z,a.w,f.x),f.y);}
  // Fade both premultiplied light and coverage. Reducing the diffuse
  // albedo alone leaves the dielectric highlight on each overlapping quad.
  void residue124(Input i, SurfaceOutputStandard o, inout fixed4 c){
   if(_Soil124>.5){
    float2 p=i.worldPos.xz;
    float breakup=n(p*1.35)*.63+n(p*8.6)*.37;
    float cellar=1.-smoothstep(-1.85,-.54,i.worldPos.y);
    c*=lerp(.57,.34,cellar)*smoothstep(.17,.72,breakup);
   }
  }
  void surf(Input i,inout SurfaceOutputStandard o){
   float2 p=i.worldPos.xz+i.worldPos.y*float2(.45,.86);
   float b=n(p*5)*.51+n(p*14)*.29+n(p*39)*.15+n(p*101)*.05;
   float t=length(i.uv_MainTex*2-1)+(b-.5)*.64;
   float m=1-smoothstep(lerp(.18,.71,_Gloss),.93,t);
   clip(m-.024);
   float w=_Gloss*smoothstep(.125,.85,m);
   float rim=saturate(4.*m*(1.-m));
   float calm=smoothstep(.19,.62,b);
   o.Albedo=i.color.rgb*(.61+.56*b)*(1.-.49*w-.14*rim);
   if(_Soil124>.5)o.Albedo*=half3(.33,.31,.29);
   o.Smoothness=lerp(.11,lerp(.76+.14*calm,.57+.10*calm,saturate(_PassazhResponse92.x)),w);
   o.Metallic=.078*w;
   float2 grit=float2(n(p*24),n(p*57))-.5;
   o.Normal=normalize(half3(grit*(.043+.122*rim)*w,1));
   o.Alpha=lerp(i.color.a,min(.77,.2+i.color.a),_Gloss)*m;
   #if !defined(UNITY_PASS_FORWARDADD)
   if(_Passage48Active>.5 && _Gloss>.5 && abs(i.worldPos.y-_Passage48Y)<.065){
    float4 h=mul(_Passage48VP,float4(i.worldPos.x,_Passage48Y,i.worldPos.z,1));
    float2 uv=h.xy/max(h.w,.001)*.5+.5;
    float2 v=min(uv,1-uv);
    float visible=saturate(min(v.x,v.y)*35)*step(.02,h.w);
    float inv=1.-saturate(normalize(_WorldSpaceCameraPos-i.worldPos).y);
    float footprint73=max(length(ddx(p)),length(ddy(p)));
    float2 warp=grit*(.0012+.0029*rim)*(1.-smoothstep(.012,.13,footprint73))+(float2(n(p*3.4),n(p*5.7))-.5)*.0012;
    float blur73=saturate(footprint73*6.8);
    float3 reflected=tex2Dlod(_Passage48Color,float4(clamp(uv+warp,.003,.997),0,.41+1.3*rim+.53*b+1.23*blur73)).rgb;
    float strength=visible*w*(.257+.512*inv*inv)*(1.-.18*blur73);
    o.Albedo*=1.-strength*.79;
    o.Smoothness=lerp(o.Smoothness,.48,strength);
    o.Emission=reflected*strength*float3(.88,.947,.96);
   }
   #endif
  }
  ENDCG
 }
}
