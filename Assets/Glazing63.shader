Shader "Passage/Glazing63" {
 Properties {
  _MainTex("Original pane",2D)="white"{}
  _Color("Glass tint",Color)=(.74,.85,.85,.23)
  _Glossiness("Gloss",Range(0,1))=.72
  _Shards126("Indoor vehicle glass",Range(0,1))=0
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Cull Off ZWrite Off
  CGPROGRAM
  #pragma target 3.0
  #pragma surface surf Standard alpha:premul fullforwardshadows finalcolor:Edge104 vertex:Pane116
  sampler2D _MainTex;
  half4 _Color;
  half _Glossiness, _PassazhSky;
  struct Input{float2 uv_MainTex;float3 worldPos;float3 worldNormal;float4 edge116;};
  void Pane116(inout appdata_full v,out Input data){
   UNITY_INITIALIZE_OUTPUT(Input,data);
   data.edge116=v.texcoord2;
  }
  float h63(float2 p){float3 r=frac(p.xyx*float3(.111,.097,.194));r+=dot(r,r.yzx+24.47);return frac((r.x+r.z)*r.y);}
  float n63(float2 p){
   float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
   return lerp(lerp(h63(i),h63(i+float2(1,0)),f.x),lerp(h63(i+float2(0,1)),h63(i+1.),f.x),f.y);
  }
  // Fade unresolved streaks to their mean. Smooth fractured cell boundaries
// only across a pixel, preserving the original shard shapes at close range.
float runoff98(float2 p, float2 span, float2 freq){
 float2 w=span*freq;
 return lerp(n63(p*freq),.5,smoothstep(.35,1.30,max(w.x,w.y)));
}
float chips98(float2 uv,float2 span){
 float2 w=clamp(span*.7,.0001,.48);
 float2 cell=floor(uv+w)-1.;
 float2 t=smoothstep(0.,2.*w,frac(uv+w));
 float raw=lerp(lerp(h63(cell),h63(cell+float2(1,0)),t.x),lerp(h63(cell+float2(0,1)),h63(cell+1.),t.x),t.y);
 return lerp(raw,.5,smoothstep(.26,1.03,max(span.x,span.y)));
}
half4 _PassazhResponse92;
half _Shards126;
  // The standard premultiplied BRDF preserves grazing reflections even at
  // zero opacity. Apply geometric coverage to the entire lit fragment.
  void Edge104(Input i, SurfaceOutputStandard s, inout fixed4 c){
   // Standard premul retains the specular lobe even on a nearly clear pane.
   // Compress only bright radiance on unresolved or partially covered glass.
   // Leave the background transmission and resolved highlights unchanged.
   if(_PassazhResponse92.x>.5){
    float unresolved105=smoothstep(.005,.031,length(fwidth(i.worldPos)));
    float risk105=max(1.-s.Occlusion,unresolved105);
    float excess105=max(0.,dot(c.rgb,float3(.2126,.7152,.0722))-.24);
    c.rgb*=rcp(1.+.48*risk105*excess105);
    if(_Shards126>.5){
     // Keep the broken van edge visible under the same lamps as the body.
     // Compress the sum of the forward passes, including grazing specular.
     float peak=max(c.r,max(c.g,c.b));
     c.rgb*=.48/(1.+12.*peak);
    }
   }
   c*=s.Occlusion;
  }
  void surf(Input i,inout SurfaceOutputStandard o){
   half4 src=tex2D(_MainTex,i.uv_MainTex)*_Color;
   float3 w=i.worldPos;
   float2 p=float2(w.x+.768*w.z,w.y);
   // Broken bays seen from the courtyard and from inside the walkway.
   float2 offset78=w.xz-float2(-5.94,-6.475);
   float norm78=dot(offset78,float2(.858,.514));
   float along78=dot(offset78,float2(-.514,.858));
   // Glazing masks anchored to the real planes in both walkways, plus broken facade sashes.
   float near84=1.-step(.26,abs(norm78));
   float far84=1.-step(.26,abs(norm78+3.72));
   float2 corridor=w.xz-float2(-20.8746,-8.3881);
   float norm2=dot(corridor,float2(.857,-.515));
   float along2=dot(corridor,float2(.515,.857));
   float walk2=1.-step(.22,min(abs(norm2),abs(norm2+3.72)));
   float lane=(near84+far84)*step(-10.2,along78)*step(along78,6.1);
   float lane2=walk2*step(-10.,along2)*step(along2,6.6);
   float2 g=float2(lane2>.5?along2:along78,w.y);
   float2 span98=max(fwidth(p),.00001);
   float fade99=smoothstep(.006,.045,length(fwidth(w)));
float2 sw98=max(fwidth(g),.00001);
float blur98=clamp(.004+length(fwidth(w))*.65,.006,.058);
float gap78=0.,rim84=0.,coverage98=1.;
   if(w.y>4.72&&w.y<8.36&&lane+lane2>.5){
     float2 a=g-float2(-.83,6.12);
     float d=min(length(a/float2(.992,1.48)),length((g-float2(-4.42,6.52))/float2(.516,.839)));
     d=min(d,length((g-float2(-7.93,6.38))/float2(.713,1.12)));
     d=min(d,length((g-float2(2.98,5.84))/float2(.831,.817)));
     if(far84>.5)d=min(length((g-float2(-.17,6.055))/float2(1.34,1.42)),length((g-float2(-7.27,5.69))/float2(.88,.689)));
     if(lane2>.5)d=min(length((g-float2(-3.77,6.57))/float2(.72,1.093)),length((g-float2(-7.01,6.29))/float2(.469,.746)));
     if(lane2>.5 && norm2>-.3){
       float2 hit=g-float2(-7.474,6.52);
       d=min(d,length(hit/float2(.742,1.385)));
       a=hit;
     }
     float2 shard=g*float2(8.7,3.8);
     float torn=d+.29*(chips98(shard,sw98*float2(8.7,3.8))-.5)+.185*(runoff98(g,sw98,float2(11.4,11.4))-.5)+.079*(runoff98(g,sw98,float2(68.,68.))-.5);
     if(lane2>.5) torn+=.074*sin(atan2(a.y,a.x+.0001)*7.)+.054*sin(28.*a.y);
     // Spread coverage across the pixel footprint without moving the break line.
     float aa102=max(blur98,min(.23,.89*fwidth(torn)));
     coverage98=smoothstep(.89-aa102,.89+aa102,torn);
     float edgeSpan105=max(.0205+.5*blur98,aa102);
     gap78=1.-smoothstep(.9115+.5*blur98-edgeSpan105,.9115+.5*blur98+edgeSpan105,torn);
     float ang=atan2(a.y,a.x+.0001)/6.2831853;
     float phase=ang*13.+.24*n63(g*3.1)+.06*runoff98(g,sw98,float2(27.,27.));
     float crack=abs(frac(phase)-.5);
     // Unwrap the thirteen turns at atan2's branch cut. Integrate the narrow
     // line over one pixel instead of sampling a bright crest at its centre.
     float2 phaseStep105=float2(ddx(phase),ddy(phase));
     phaseStep105=abs(phaseStep105-13.*floor(phaseStep105/13.+.5));
     float width104=clamp(.5*(phaseStep105.x+phaseStep105.y),.008,.48);
     float hair104=saturate(min(.027,.0135+width104-crack)/(2.*width104));
     rim84=.39*(1.-smoothstep(.008,.035,blur98))*hair104*(1.-smoothstep(.94,1.36,torn));
   }else if(w.y>1.2 && (w.z< -29.||abs(w.x+7.)<.31&&w.z>19.)){
     // Fragmented glazing in three facade bays only.
     float2 f=float2(w.z< -29.?w.x:w.z,w.y);
     float dist=w.z< -29.?min(length((f-float2(-30.16,6.26))/float2(.42,.684)),length((f-float2(-20.33,6.11))/float2(.48,.75))):
       min(length((f-float2(22.716,6.12))/float2(.64,.776)),length((f-float2(33.49,5.98))/float2(.294,.39)));
     float edge=dist+.37*(runoff98(f,max(fwidth(f),.00001),float2(10.,10.))-.5)+.252*(chips98(f*21.,21.*max(fwidth(f),.00001))-.5);
     float aa102=max(blur98,min(.23,.89*fwidth(edge)));
     coverage98=smoothstep(.839-aa102,.839+aa102,edge);
     float edgeSpan105=max(.0355,aa102);
     gap78=1.-smoothstep(.8745-edgeSpan105,.8745+edgeSpan105,edge);
   }

   // Exterior triangle edges only. The internal diagonals have constant
   // coordinates, so a joined sheet never acquires a diagonal seam.
   // UV3 can be absent on panes without exposed edges. Its default w
   // may be one, but only the encoded triangles have xyz summing to >=1.
   if(i.edge116.w>.5 && dot(i.edge116.xyz,float3(1.,1.,1.))>.5 && lane+lane2>.5){
    // Measure coverage normal to each outer edge, independent of screen angle.
    float3 ex124=ddx(i.edge116.xyz),ey124=ddy(i.edge116.xyz);
    float3 dist116=i.edge116.xyz*rsqrt(max(ex124*ex124+ey124*ey124,1.e-10));
    float width116=min(dist116.x,min(dist116.y,dist116.z));
    coverage98*=lerp(.09,1.,smoothstep(.0,1.62,width116));
   }
   o.Occlusion=coverage98;
float runoff=.49*runoff98(p,span98,float2(5.,1.4))+.28*runoff98(p,span98,float2(49.,2.2))+.23*runoff98(p,span98,float2(136.,8.));
   float dust=smoothstep(.43,.749,runoff);
   float2 pane=abs(frac(i.uv_MainTex)-.5);
   float trail=smoothstep(.62,.85,runoff98(p,span98,float2(73.,2.11)))*smoothstep(.42,.75,runoff);
   // Avoid hard transitions on subpixel strips along the frame.
   float uv102=min(.08,.5*max(fwidth(i.uv_MainTex.x),fwidth(i.uv_MainTex.y)));
   float rim=smoothstep(.456-uv102,.5+uv102,max(pane.x,pane.y));
   dust=saturate(dust*.68+trail*.43+rim*.165);
   float face111=abs(dot(normalize(i.worldNormal),normalize(_WorldSpaceCameraPos-w)));
   float border=1.-smoothstep(.0,.32,face111);
   o.Albedo=lerp(src.rgb,half3(.236,.215,.173),.46*dust);
   o.Metallic=0;
   o.Smoothness=clamp(_Glossiness-.19*dust-.08*smoothstep(.01,.08,blur98),.22,.69);
   o.Emission=0;
   float lanes=saturate(lane+lane2);
   float grimed=lanes*smoothstep(.57,.84,runoff+.15*rim);
   o.Albedo=lerp(o.Albedo,half3(.35,.34,.316),grimed*.36);
   o.Alpha=saturate(.42*gap78+.39*rim84+.131*grimed+src.a*.55+.094*dust+.079*border);
  
   // Scene-local compensation for the EFT renderer. Unity preview leaves x at zero.
   if (_PassazhResponse92.x > .5){

    // Pane scatter must not track the diffuse bounce on opaque materials.
    // Keep facade grime readable while suppressing unresolved glints.
    o.Alpha=lerp(o.Alpha,src.a*.49+.048,fade99*.55);
    o.Albedo=lerp(o.Albedo,src.rgb,.25*fade99);
    o.Albedo *= .58;
    o.Smoothness *= lerp(.28,1.,coverage98);
    // Reduce specular peaks on grazing, nearly edge-on panes.
    float slow98=saturate(length(fwidth(w))*14.);
    // Let the local probe supply the moving highlight. Fade fine detail
    // across a pixel footprint and roughen the dirty rim of each shard.
    half view101=face111;
    half grazing101=1.-smoothstep(.06,.56,view101);
    half soft101=smoothstep(.006,.078,length(fwidth(w)));
    half clean101=(1.-dust)*(1.-grazing101)*(1.-soft101);
    half cap101=lerp(.47,.245,slow98)+.056*clean101;
    o.Smoothness=min(o.Smoothness,cap101)*lerp(.87,1.,coverage98);
    if(_Shards126>.5){o.Smoothness=min(.19,o.Smoothness);o.Albedo*=.41;o.Alpha*=.72;}
    o.Smoothness*=1.-.16*grazing101;
    half transition111=4.*coverage98*(1.-coverage98);
    o.Smoothness*=1.-.22*transition111;
    // No constant white outline on a bank of windows at a shallow angle.
    // Let the transmitted room dominate on a frontal view. Retain the
    // dirty edges, the grazing reflection and the vehicle windscreen.
    half normal121=smoothstep(.25,.87,view101)*(1.-.78*grimed)*(1.-.63*dust);
    // Keep dirt and glass opacity stable on lateral movement. Only the
    // highlight should turn with the eye, not the dirt on the pane.
    o.Alpha*=.84-.18*(1.-grimed)*(1.-dust);
    o.Albedo*=1.-.16*normal121;
    o.Occlusion*=1.-.18*normal121;
    // Limit milky grazing reflections in the two walkways. Preserve grit
    // and wide reflected highlights instead of filtering the background.
    o.Alpha*=1.-.07*lanes*(1.-grimed);
    // At a shallow view a moving one-pixel sliver can catch almost
    // the whole sky. Fade premultiplied reflection and opacity together.
    o.Occlusion*=1.-.19*lanes*grazing101*(.54+.46*soft101);
   }
  }
  ENDCG
 }
 FallBack "Transparent/Diffuse"
}
