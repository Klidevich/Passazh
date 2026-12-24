Shader "Hidden/PassageAtmosphere"{
 Properties { _MainTex ("Source", 2D) = "white" {} }
 SubShader{ Cull Off ZTest Always ZWrite Off Pass{
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 half _PassazhSky;
 sampler2D _MainTex,_Meter28;float4 _MainTex_TexelSize,_Angle;float4x4 _ViewToWorld;
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float hash(float2 p){float3 s=frac(p.xyx*float3(.1031,.1030,.0973));s+=dot(s,s.yxz+33.33);return frac((s.x+s.y)*s.z);}
 float cloud(float2 p){float2 f=frac(p);p=floor(p);f=f*f*(3-2*f);return lerp(lerp(hash(p),hash(p+float2(1,0)),f.x),lerp(hash(p+float2(0,1)),hash(p+1),f.x),f.y);}
 float3 pos(float2 uv){return float3((uv*2-1)*_Angle.xy,-1)*LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
 half4 frag(v2f_img i):SV_Target{
  float2 uv=i.uv;
  #if UNITY_UV_STARTS_AT_TOP
    if(_MainTex_TexelSize.y<0)uv.y=1-uv.y;
  #endif
  float3 P=pos(uv);float d=-P.z;
  if(d>615){
   float3 sun=normalize(mul((float3x3)_ViewToWorld,normalize(P)));
   float2 xz=sun.xz*2.7/max(.035,sun.y+.14);
   float grey=cloud(xz)*.48+cloud(xz*2.3)*.26+cloud(xz*4.8)*.16+cloud(xz*10)*.065+cloud(xz*24)*.035;
   float3 sky=lerp(float3(.45,.54,.59),float3(.80,.82,.83),smoothstep(.19,.62,grey));
   sky=lerp(sky,float3(.776,.798,.815),.38); sky+=.06*smoothstep(.57,.79,grey);
   return half4(lerp(float3(.77,.78,.76),sky,smoothstep(-.05,.34,sun.y)),1);
  }
  float3 c=tex2D(_MainTex,i.uv).rgb;
  float3 normal=normalize(cross(ddx(P),ddy(P)));normal*=sign(dot(normal,-P));
  float angle=hash(floor(uv*_ScreenParams.xy))*6.28;float2 rot=float2(sin(angle),cos(angle));
  float occlusion=0;
  [unroll]for(int k=0;k<16;k++){
   rot=mul(float2x2(-.737,-.676,.676,-.737),rot);
   float2 off=rot*(.025+k*.021)/max(1.0,d)/_Angle.xy*.45;
   float3 dif=pos(saturate(uv+off))-P;float len=length(dif);
   occlusion+=saturate(dot(normal,dif)/max(.001,len)-.036)*(1-smoothstep(.04,1.14,len));
  }
  float3 world=mul(_ViewToWorld,float4(P,1)).xyz;
  float cellar=1.-smoothstep(-.32,-.035,world.y);
  c*=lerp(float3(1,1,1),float3(.815,.829,.85),cellar);
  c*=max(.445,1-.077*occlusion);
  // Gentle toe for mesopic vision in the utility rooms. Keep daylight neutral.
  float gain28=1.-smoothstep(-.37,.13,world.y);
  c=lerp(c,pow(max(.0001,c),.876),.34+.42*gain28);
  c+=gain28*half3(.019,.022,.023);
  // Lift dark interiors only. A smooth shoulder protects lamps and windows.
  float3 avg28=tex2Dlod(_Meter28,float4(.5,.5,0,5)).rgb;
  float lux=dot(avg28,float3(.255,.67,.075));
  float power28=1.-smoothstep(.06,.301,lux);
  float grey28=dot(c,float3(.255,.67,.075));
  float exposure28=(1.-smoothstep(.17,.62,grey28))*power28;
  c=max(c,0);
  c=lerp(c,pow(c,.715)*1.058,exposure28*.9);
  float y=dot(c,float3(.26,.65,.09));
  c=lerp(y,c,.87)*float3(1.006,1,.993);
  c=(c-.41)*1.028+.415;
  float shoulder=max(c.x,max(c.y,c.z));
  float bright=max(0.,shoulder-.71);
  c*=(min(shoulder,.71)+bright/(1.+bright*2.85))/max(shoulder,.0001);
  // Keep the outside haze out of the underground level. At arm's length the air stays clear.
  float falloff=smoothstep(8.,74.,d)*(1.-cellar);
  c=lerp(c,float3(.598,.634,.66),falloff*.066);
  // Daylight adaptation in gamma space. Scale the colour triplet together to preserve the hue of windows and brick.
  float light47=saturate(dot(c,float3(.26,.65,.09)));
  float above47=smoothstep(-.64,.53,_ViewToWorld._m13);
  float ambient47=lerp(.21+.22*(1-smoothstep(.04,.16,lux)),.43+.32*(1.-smoothstep(.085,.42,lux)),above47);
  float gain47=ambient47*(1.-smoothstep(.53,.87,light47))*(1.-light47)*smoothstep(.17,.95,_PassazhSky);
  // Reduce the lift of pale, lamp-lit basement surfaces. A floor in shadow keeps its detail.
  float hot47=(1.-above47)*smoothstep(.085,.29,light47);
  gain47*= (1.-.68*hot47)*(1.-.69*smoothstep(23.,108.,_ViewToWorld._m13));
  // Shallow slope on mid-tones avoids flattening the texture of the lit ceiling.
  c*=1.-.096*hot47;
  c*=1.+gain47*float3(.98,1.,1.039);
  c=lerp(c,float3(.74,.787,.83),smoothstep(36.,160.,d)*.042*above47);
  float nearLight=saturate(1-length((world-float3(-38.2,-.48,56.84))/float3(2.2,2.4,1.56)));
  c+=float3(.031,.017,.007)*nearLight*cellar;
  return half4(c*(1-dot(uv-.5,uv-.5)*.25),1);
 }
 ENDCG
 }}
}
