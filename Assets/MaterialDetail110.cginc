// Restore local contrast in a single diffuse texture. Coarser mip values
// never cross a silhouette, window edge or HUD pixel in screen space.
half3 Detail110(half3 base110, half3 low110, half active110) {
 const half3 weights110=half3(.2126,.7152,.0722);
 half light110=dot(base110,weights110);
 half delta110=dot(base110-low110,weights110);
 half gain110=clamp(delta110*1.23/max(light110,.033),-.255,.255);
 half band110=smoothstep(.003,.018,light110)*(1.-smoothstep(.42,.85,light110));
 return base110*(1.+gain110*band110*active110);
}
