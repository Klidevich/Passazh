Shader "Passage/Local09" {
 Properties {
  _MainTex("Local surface",2D)="white"{}
  _SurfaceN("Source normal",2D)="bump"{}
  _SurfaceS("Source specular",2D)="gray"{}
  _Depth27("Normal gain",Float)=0
  _Channel27("Spec channel",Float)=0
  _Tint("Tint",Color)=(1,1,1,1)
  _Mix("Repaint",Range(0,1))=0
  _Cut("Cutoff",Float)=-.1
  _Wet("Gloss",Float)=.24
  _Veil("Dust",Float)=0
  _Body("Car body",Float)=0
  _Tree("Tree",Float)=0
  _Fleet78("Wear family",Float)=0
  _Finish104("Bare metal or moulded plastic",Float)=0
  _Foliage("Foliage",Float)=0
  _Cowl116("Samara trim",Float)=0
 }
 SubShader{
  Tags{"RenderType"="TransparentCutout" "Queue"="AlphaTest"}
  Cull Off
  CGPROGRAM
  #pragma target 3.0
  #pragma surface surf Standard addshadow fullforwardshadows vertex:breeze99
  #pragma multi_compile_local __ PASSAGE_RIGID102
  #include "MaterialDetail110.cginc"
  sampler2D _MainTex,_SurfaceN,_SurfaceS;
  half _Depth27,_Channel27;
  half4 _Tint;
  half _PassazhSky;
  half _PassazhRain;
  sampler2D _PassazhRoof92;
  #include "Indoor104.cginc"
  half _Fleet78,_Cowl116;
  half _Finish104;
  half _Mix,_Cut,_Wet,_Veil,_Foliage,_Body,_Tree;
  // Match animated shadow casters to the foliage pass. One continuous wind
  // field in world space keeps neighbouring leaf cards together.
  struct Input {
   float2 uv_MainTex;float3 worldPos;float facing:VFACE;
   #ifndef PASSAGE_RIGID102
    float3 rest118;
   #endif
  };
  void breeze99(inout appdata_full v,out Input data) {
   UNITY_INITIALIZE_OUTPUT(Input,data);
   #ifndef PASSAGE_RIGID102
   // The colour and the thinning mask must stay on the same leaves as
   // the branch moves, also when the shadow map samples the other side.
   data.rest118=mul(unity_ObjectToWorld,v.vertex).xyz;
   if (_Tree>.5 && _Foliage>.5){
    float3 p=data.rest118;
    float phase=dot(p.xz,float2(.187,.092))+_Time.y*.72;
    // The stems beside the two bridges are in the wind shadow of the
    // courtyard. Keep the high canopy mobile and tie both passes to the
    // same fixed pivot. Never use camera distance for displacement.
    float gust=sin(phase)+.09*sin(phase*2.1+.44*p.y);
    float shelter=1.-smoothstep(6.6,12.5,p.y);
    float amp=lerp(.0039,.00095,shelter)*smoothstep(.06,1.96,p.y+.13);
    if(_Foliage>2.5)amp*=.65;
    float3 delta=float3(.43,.066,1.)*amp*gust;
    v.vertex.xyz+=mul((float3x3)unity_WorldToObject,delta);
   }
   #endif
  }
  float hash78(float2 p){float3 s=frac(p.xyx*float3(.113,.094,.126));s+=dot(s,s.yxz+25.62);return frac(s.x*(s.y+s.z));}
  float grain78(float2 p){
   float2 x=floor(p),f=frac(p);f=f*f*(3.-2.*f);
   return lerp(lerp(hash78(x),hash78(x+float2(1,0)),f.x),lerp(hash78(x+float2(0,1)),hash78(x+1.),f.x),f.y);
  }
  half4 _PassazhResponse92;
  // Integrate the stationary thinning mask over a pixel. Neighbouring
  // cells must agree on their hash from either side of the boundary.
  float mask124(float2 p, float2 span, float2 key, float gain){
   float2 w=clamp(span,.00001,1.);
   float2 b=floor(p-.5*w);
   float2 a=saturate((p-b-1.)/w+.5);
   float4 seed=float4(dot(b,key),dot(b+float2(1,0),key),
                      dot(b+float2(0,1),key),dot(b+float2(1,1),key));
   float4 h=frac(sin(seed)*gain);
   return lerp(lerp(h.x,h.y,a.x),lerp(h.z,h.w,a.x),a.y);
  }
  void surf(Input i,inout SurfaceOutputStandard o){
   // World coordinates, independent of the player's room. Outside stays wet through a window.
   float2 coverUv92=(i.worldPos.xz+80.)/160.;
   float ceiling92=tex2D(_PassazhRoof92,coverUv92).r*25.5-5.;
   half localRain92=_PassazhRain*lerp(1.,step(ceiling92,i.worldPos.y+.12),saturate(_PassazhResponse92.x));

   half4 c=tex2D(_MainTex,i.uv_MainTex);
   half trim116=0;
   #if defined(PASSAGE_RIGID102) && !defined(UNITY_PASS_SHADOWCASTER)
    if(_Cowl116>.5){
     // Restrict the matte rubber treatment to the lower windscreen rail.
     float3 at116=abs(i.worldPos-float3(-9.5,.922,-58.72));
     trim116=(1.-smoothstep(.78,.93,at116.x))*(1.-smoothstep(.099,.154,at116.y))*(1.-smoothstep(.14,.226,at116.z));
    }
    half resolved127=1.-smoothstep(.004,.033,max(length(ddx(i.worldPos)),length(ddy(i.worldPos))));
    c.rgb=Detail110(c.rgb,tex2Dbias(_MainTex,float4(i.uv_MainTex,0.,1.9)).rgb,saturate(_PassazhResponse92.x)*(1.-trim116)*resolved127);
   #elif !defined(UNITY_PASS_SHADOWCASTER)
    UNITY_BRANCH if(_Fleet78>.5 && _Fleet78<1.5 && _Body>.5 && _Cut<0.){
     // Colour only. Preserve the imported alpha, normal and gloss.
     half3 paint116=tex2Dbias(_MainTex,float4(i.uv_MainTex,0.,-.68)).rgb;
     half3 coarse116=tex2Dbias(_MainTex,float4(i.uv_MainTex,0.,1.48)).rgb;
     c.rgb=lerp(c.rgb,Detail110(paint116,coarse116,1.),.78*saturate(_PassazhResponse92.x));
    }
   #endif
   #ifndef PASSAGE_RIGID102
   // Filter the coverage, leaving the colour atlas at its native mip.
   // Integrate over both axes. Switching the sampling axis when two
   // derivatives crossed used to pop the edge of a rotating leaf card.
   // Keep the exact same coverage test in the colour and shadow passes.
   half coverage119=c.a;
   UNITY_BRANCH if(_Foliage>.5){
    float2 dx119=ddx(i.uv_MainTex),dy119=ddy(i.uv_MainTex);
    // Integrate the alpha footprint in addition to the native colour.
    // For narrow or oblique leaves, give the next mip of the atlas some
    // weight before testing the cutout. The close colour stays full res.
    float2 a122=.39*(dx119+dy119),b122=.39*(dx119-dy119);
    half around122=tex2Dgrad(_MainTex,i.uv_MainTex-a122,dx119,dy119).a
                  +tex2Dgrad(_MainTex,i.uv_MainTex+a122,dx119,dy119).a
                  +tex2Dgrad(_MainTex,i.uv_MainTex-b122,dx119,dy119).a
                  +tex2Dgrad(_MainTex,i.uv_MainTex+b122,dx119,dy119).a;
    float far125=smoothstep(.003,.018,length(fwidth(i.rest118)));
    half low125=tex2Dgrad(_MainTex,i.uv_MainTex,dx119*1.72,dy119*1.72).a;
    coverage119=lerp(coverage119*.24+around122*.19,low125,.38*far125);
   }
   clip(coverage119-_Cut);
   if (_Tree>.5 && i.worldPos.z < -32. && abs(i.worldPos.x+15.)<17.)
      clip(length(i.worldPos.xz-float2(-15,5))-42.22);
   #endif
   float lum=dot(c.rgb,half3(.24,.62,.14));
   #ifndef PASSAGE_RIGID102
   if(_Foliage>.5){
     float3 rest=i.rest118;
     float2 h=rest.xz*.87+rest.y*.64;
     half noise=mask124(h,fwidth(h),float2(34.15,71.69),3117.5);
     float2 domain122=i.uv_MainTex*13.;
     float twig=mask124(domain122,fwidth(domain122),float2(8.99,48.2),311.61);
     // Unresolved thinning cells must not punch a different set of holes
     // into the same branch at every sub-pixel move. Keep the close mask.
     float2 span122=fwidth(domain122);
     twig=lerp(twig,.5,smoothstep(.22,.96,max(span122.x,span122.y)));
     float yard=1.-smoothstep(4.,8.,length(rest.xz-float2(-2.,-4.)));
     // Keep twigs and cluster edges, lose foliage towards the tips.
     float2 seed119=rest.xz*4.4+rest.y*float2(.7,.47);
     float hue=mask124(seed119,fwidth(seed119),float2(12.419,4.632),6529.3);
     float2 footprint119=fwidth(seed119);
     hue=lerp(hue,.5,smoothstep(.22,.96,max(footprint119.x,footprint119.y)));
     if(_Foliage<1.5){
       float thinning=noise+.42*twig+.14*hue-.53-.634*yard;
       // Keep authored openings, but don't recut every speckle of the
       // high-frequency colour variation into a sub-pixel silhouette.
       float canopy=noise-.25-.634*yard;
       float coarse=smoothstep(.012,.065,length(fwidth(rest)));
       clip(lerp(thinning,canopy,.74*coarse));
     }
     float patch=sin(rest.x*.79+rest.z*.63)*.5+.5;
     if(_Foliage<1.5) c.rgb=lum*lerp(half3(.98,.665,.266),half3(1.56,1.057,.412),.23*noise+.33*hue+.44*patch);
     else if(_Foliage<2.5) c.rgb=lerp(c.rgb*.7,lum*half3(.59,.72,.47),.76);
     else c.rgb=lum*lerp(half3(.754,.652,.343),half3(1.226,.872,.419),.31*hue+.69*patch);
   }
   #endif
   half strength=1;
   if(_Body>.5){
     strength=smoothstep(.35,.68,i.worldPos.y)*smoothstep(.055,.275,lum);
     float2 floorUV=floor(i.worldPos.xz*36. +i.worldPos.y*51.);
     float grit=frac(sin(dot(floorUV,float2(17.91,67.1)))*3756.7);
     c.rgb=lerp(c.rgb,half3(.33,.255,.18),(.12+.37*grit)*(1-smoothstep(.1,.98,i.worldPos.y)));
   }
   o.Albedo=lerp(c.rgb,lerp(c.rgb,lum.xxx,_Mix)*_Tint.rgb,strength);
   if(_Body>.5){
     float2 loc=float2(i.worldPos.x*.705+i.worldPos.z,i.worldPos.y)*7.5;
     float grains=frac(sin(dot(floor(loc*49.),float2(12.1,74.9)))*12194.76);
     float rim=sin(loc.x*1.74+loc.y*.65)+.39*sin(loc.y*4.16-loc.x*7.3)+.49*grains;
     float oxide=smoothstep(.78,1.57,rim)*(1.-smoothstep(.26,1.14,i.worldPos.y));
     o.Albedo=lerp(o.Albedo,half3(.221,.108,.053)*(.62+.52*grains),oxide*.73);
   }
   o.Albedo=lerp(o.Albedo,half3(.245,.211,.18),_Veil*pow(1-saturate(lum),1.25));
   half3 relief=UnpackNormal(tex2D(_SurfaceN,i.uv_MainTex));
   half2 grad=relief.xy*_Depth27;
   o.Normal=normalize(half3(grad,sqrt(saturate(1-dot(grad,grad)))))*(i.facing>=0?1:-1);
   half4 src=tex2D(_SurfaceS,i.uv_MainTex);
   half spec=_Channel27>1.5?src.a:dot(src.rgb,half3(.28,.57,.15));
   o.Smoothness=min(.74,_Wet+.135*_Body*localRain92);
   o.Smoothness=lerp(o.Smoothness,clamp(o.Smoothness+(.48*spec-.116),.085,.76),saturate(_Channel27));
// All wear is anchored to the model's actual location; no camera/elapsed time masks.
   if(_Finish104>.5){
    float3 pos104=i.worldPos;
    float2 q104=pos104.xz+pos104.y*float2(.543,.892);
    float2 r104=float2(q104.x+.41*q104.y,q104.y-.41*q104.x);
    float footprint104=length(fwidth(r104));
    float metal104=1.-step(1.5,_Finish104);
    float stain104=grain78(q104*4.73)*.65+grain78(r104*18.62)*.35;
    float rub104=lerp(grain78(r104*float2(14.,156.)),.5,smoothstep(.002,.011,footprint104));
    float scratch104=smoothstep(.764,.94,rub104+.13*stain104);
    float oxide104=smoothstep(.54,.84,stain104)*metal104;
    o.Albedo*=.81+.22*stain104+.11*rub104;
    o.Albedo=lerp(o.Albedo,half3(.159,.102,.056),oxide104*.48);
    o.Albedo=lerp(o.Albedo,o.Albedo*.8+half3(.118,.108,.096),scratch104*.52);
    o.Metallic=metal104*(.57-.36*oxide104);
    o.Smoothness=clamp(.36+.14*metal104-.25*stain104-.12*scratch104,.13,.47);
   }
   if (_Fleet78>.5) {
    float3 w=i.worldPos;
    float2 s=float2(w.x+.713*w.z,w.y);
    float2 uv=i.uv_MainTex;
    float span104=length(fwidth(uv));
    float m=.54*grain78(s*6.13)+.29*lerp(grain78(uv*83.1),.5,smoothstep(.38,1.3,span104*83.1))+.17*lerp(grain78(s*103.7),.5,smoothstep(.38,1.3,length(fwidth(s))*103.7));
    float speck=lerp(grain78(uv*439.2),.5,smoothstep(.38,1.3,span104*439.2));
    if(_Fleet78<1.5){
     float run=grain78(s*float2(28.,1.35));
     float dirt=1.-smoothstep(.21,1.26,w.y+.29*(m-.55));
     float fine=grain78(s*32.+uv*27.);
     float damage=smoothstep(.661,.805,.63*m+.25*fine+.12*speck+.067*run+.096*dirt);
     float rim=smoothstep(.65,.78,.77*m+.23*fine+.069*run+.065*dirt);
     float sun=smoothstep(.68,1.78,w.y);
     float3 dry=lerp(o.Albedo,o.Albedo*1.22+half3(.048,.043,.039),sun*.52+.26*run);
     o.Albedo=lerp(dry,half3(.32,.288,.226)*(.54+.68*m),dirt*(.13+.23*speck));
     o.Albedo=lerp(o.Albedo,half3(.277,.138,.076)*(.57+.57*speck),.29*rim);
     o.Albedo=lerp(o.Albedo,half3(.105,.058,.027)*(.31+1.25*speck),damage*.82);
     o.Albedo*=1.-.141*run-.047*speck;
     float flake92=smoothstep(.664,.774,m+.069*speck+.023*run);
     o.Albedo=lerp(o.Albedo,half3(.121,.063,.029)*(.41+.78*fine),flake92*.44);
     o.Albedo*=1.-smoothstep(.54,.68,.77*run+.23*speck)*.168*dirt;
     o.Smoothness=lerp(o.Smoothness,.1,saturate(.89*damage+.56*dirt));
    }else if(_Fleet78<2.5){
     // Broad sky reflection under old wipe marks, with no tiled grid.
     float trace104=lerp(grain78(s*float2(38.,3.2)),.5,smoothstep(.009,.039,length(fwidth(s))));
     float film104=smoothstep(.35,.8,.55*m+.45*trace104);
     o.Albedo=lerp(o.Albedo,half3(.16,.18,.19),film104*.2);
     o.Smoothness=lerp(.445,.306,film104)-.07*smoothstep(.009,.057,length(fwidth(w)));
    }else{
     float abrasion=smoothstep(.515,.64,m+.08*speck);
     float wear=abrasion*smoothstep(.52,.72,grain78(uv*17.));
     o.Albedo=lerp(o.Albedo,lerp(half3(.055,.032,.016),half3(.397,.306,.189),speck),.87*wear);
    }
   }

   if(i.worldPos.x> -2.58&&i.worldPos.x< -.23&&i.worldPos.z> -2.53&&i.worldPos.z<-.19&&i.worldPos.y<.88){
      o.Albedo*=half3(.267,.214,.178);
   }
   if(i.worldPos.y>.71 && i.worldPos.x> -2. && i.worldPos.x<5.64 && i.worldPos.z>27.5 && i.worldPos.z<37.){
      float damp=smoothstep(.22,.77,grain78(float2(i.worldPos.z+i.worldPos.x*.53,i.worldPos.y*.22)*17.44));
      float blue=smoothstep(.028,.12,o.Albedo.b-o.Albedo.r);
      o.Albedo=lerp(o.Albedo,o.Albedo*half3(.822,.728,.616)+half3(.023,.018,.012)*damp,blue);
   }
   if(_Fleet78>.52 && _Fleet78<1.51 && i.worldPos.x>13.12 && i.worldPos.x<18.6 && i.worldPos.z< -9.5 && i.worldPos.z> -16.7){
      float top=smoothstep(.33,1.641,i.worldPos.y);
      float dirt=grain78(i.worldPos.xz*61.+i.worldPos.y);
      o.Albedo*=1.+top*(.067+.086*dirt);
   }
   o.Emission=0;
   o.Alpha=1;
   #ifndef PASSAGE_RIGID102
     if(_Fleet78>.5 && _Fleet78<2.5){
    float3 pos84=i.worldPos;
    float2 s84=float2(pos84.x+.657*pos84.z,pos84.y);
    float scale84=grain78(s84*float2(12.,2.1));
    float coarse105=grain78(s84*14.);
    float medium105=grain78(s84*49.);
    float fine105=grain78(s84*162.);
    float layer84=.48*coarse105+.32*medium105+.20*fine105;
    float seam84=smoothstep(.71,.852,layer84+.141*scale84);
    float oxide84=smoothstep(.685,.783,layer84+.146*scale84);
    float sill84=1.-smoothstep(.06,.68,pos84.y+.217*layer84);
    float soot84=.3+.7*grain78(s84*5.);
    float cuff=1.-smoothstep(.54,.89,length((pos84.xz-float2(-24.63,-43.05))/float2(1.7,1.66)));
    o.Albedo=lerp(o.Albedo,o.Albedo*half3(.39,.33,.32),cuff*.64*soot84);
    o.Albedo=lerp(o.Albedo,half3(.295,.133,.063)*(.48+layer84),saturate(.64*oxide84+.42*sill84*soot84));
    o.Albedo=lerp(o.Albedo,half3(.083,.041,.016),seam84*.883);
    // Keep the original paint and rust detail. Filter only the wet reflection
    // mask when the two fine corrosion bands are smaller than a pixel.
    float span105=length(fwidth(s84));
    float specLayer105=.48*coarse105+.32*lerp(medium105,.5,smoothstep(.38,1.3,span105*49.))
                        +.20*lerp(fine105,.5,smoothstep(.38,1.3,span105*162.));
    float specSeam105=smoothstep(.71,.852,specLayer105+.141*scale84);
    o.Smoothness=lerp(o.Smoothness,.087,saturate(specSeam105+sill84*.67));
    if(pos84.x>12.85&&pos84.x<18.6&&pos84.z> -16.88&&pos84.z< -9.49){
      float2 off=pos84.xz-float2(15.82,-15.01);
      float door=dot(off,float2(.9063,-.4226));
      float u=dot(off,float2(.4226,.9063));
      float height84=pos84.y;
      // Rear pane shards only in the two window recesses, away from the door seam and handles.
      if(door< -1.986&&height84>1.23&&height84<1.78&&abs(u)>.094&&abs(u)<.741){
        float2 uv84=float2(u,height84);
        float dis=length((uv84-float2(-.37,1.48))/float2(.312,.25));
        float hole84=dis+.41*(grain78(uv84*40.)-.5)+.19*(grain78(uv84*121.)-.5);
        clip(hole84-.877);
        float wet84=1.-smoothstep(.88,.961,hole84);
        o.Albedo+=half3(.282,.331,.337)*wet84;
      }
    }
   }


   #endif
   // Scene-local compensation for the EFT renderer. Unity preview leaves x at zero.
   if (_PassazhResponse92.x > .5){

    half below92 = 1.-smoothstep(-1.85,-.22,i.worldPos.y);
    half attenuation92 = lerp(_PassazhResponse92.y, _PassazhResponse92.z, below92);
    half luma92=dot(o.Albedo,half3(.24,.68,.08));
    half retain92 = (1.-smoothstep(.028,.28,luma92))*.19;
    attenuation92 = lerp(attenuation92,1.,retain92);

    attenuation92=lerp(attenuation92,1.,.33);

    attenuation92*=1.+.30*(1.-smoothstep(.02,.17,luma92))-.25*smoothstep(.18,.61,luma92);
    o.Albedo *= attenuation92;
    o.Smoothness *= lerp(.84,.72,below92);
    half overcast=lerp(.60,1.,step(ceiling92,i.worldPos.y+.12));
    if(_Tree>.5){
     // The leaf atlas includes highlights. Keep some original tonal range and
     // avoid a second specular lobe when the sky is covered.
     half peak=max(max(o.Albedo.r,o.Albedo.g),o.Albedo.b);
     o.Albedo*=rcp(1.+1.06*peak);
     o.Smoothness=min(o.Smoothness,.087);
     o.Metallic=0;
    }else{
     half paint=step(.5,_Body);
     half cap104=(_Fleet78>1.5 && _Fleet78<2.5)?.362:lerp(.22,.275,paint);
     o.Smoothness=lerp(o.Smoothness,min(o.Smoothness,cap104),overcast);
     if(_Fleet78>.5 && _Fleet78<2.5){
      // Narrow glints from steep normal-map changes are unstable at grazing
      // angles. Broaden only their specular lobe, leaving the normal intact.
      float3 normalSpan105=fwidth(o.Normal);
      float slope105=smoothstep(.0025,.0625,dot(normalSpan105,normalSpan105));
      float footprint105=smoothstep(.004,.027,length(fwidth(i.worldPos)));
      o.Smoothness*=1.-slope105*(.045+.135*footprint105);
     }
     half shade=1.-smoothstep(.028,.165,dot(o.Albedo,half3(.21,.72,.07)));
    }
    if(trim116>.001){
     o.Smoothness=lerp(o.Smoothness,.065,trim116);
     o.Metallic*=1.-trim116;
     o.Normal=normalize(lerp(o.Normal,half3(0,0,i.facing>=0?1:-1),trim116*.68));
     o.Albedo*=1.-trim116*.27;
    }
    o.Occlusion=Indoor120(coverUv92,i.worldPos.y,ceiling92);
   }
  }
  ENDCG
 }
 FallBack "Diffuse"
}
