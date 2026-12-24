// Sky visibility darkens indirect diffuse and specular only. No added light.
sampler2D _PassazhDepth104;
half Indoor120(float2 uv,float y,float ceiling){
 half depth=tex2D(_PassazhDepth104,uv).r*13.28125;
 half indoor=smoothstep(.04,2.4,depth)*smoothstep(.07,.22,ceiling-y);
 half basement=smoothstep(.025,.20,-y);
 return lerp(1.-.68*indoor,.18,basement);
}
