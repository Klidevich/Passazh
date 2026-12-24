Shader "Passage/Canopy"{
 Properties { _MainTex("UV",2D)="white"{} _Cutoff("Alpha",Range(0,1))=.5 }
 SubShader{
  Tags{"Queue"="AlphaTest" "RenderType"="TransparentCutout"}
  Cull Off
  CGPROGRAM
  #pragma target 3.0
  #pragma surface surf Lambert alphatest:_Cutoff addshadow
  struct Input { float4 color:COLOR; float2 uv_MainTex; float facing:VFACE; };
  sampler2D _MainTex;
  float H(float2 p){return frac(sin(dot(p,float2(129.9898,48.233)))*43758.5453);}
  void surf(Input i,inout SurfaceOutput o){
   float2 q=i.uv_MainTex;float2 xy=q*float2(13,11);float2 cell=floor(xy);
   float h=H(cell);
   float2 st=frac(xy)-.5+float2(h-.5,H(cell+2)-.5)*.49;
   float t=h*5.;float2 leaf=float2(st.x*cos(t)+st.y*sin(t),-st.x*sin(t)+st.y*cos(t));
   float4 group=float4(q-.5,q-.5);
   float e=length(group.xy*1.98);
   float size=clamp(1.3-e,.03,.69);
   o.Alpha=step(length(leaf*float2(.85,1.56)),size)*step(e,.9+.14*h)*step(.17,h);
   o.Albedo=i.color.rgb*(.45+.22*h);o.Emission=0;
   o.Normal=float3(0,0,i.facing>=0?1:-1);
  }
  ENDCG
 }
 FallBack "Diffuse"
}
