using System;
using System.Collections.Generic;
using UnityEngine;
using EFT.Ballistics;
using V=UnityEngine.Vector3;

// Only these panes have the independent, 24-vertex lights understood by
// PassagePane99. Existing irregular fractures keep the original impact path.
internal sealed class SectionedGlass126 : MonoBehaviour { }

internal sealed partial class Windows126 : MonoBehaviour {
 readonly List<Mesh> owned=new List<Mesh>();
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);owned.Clear();}

 // Origins are the measured apertures, not renderer bounds. In particular
 // OK129 has a boarded half and OK027 meets an angled partition.
 enum State { Open, Glazed, Fixed }
 readonly struct Bay {
  internal readonly int id;
  internal readonly V p,n;
  internal readonly float width;
  internal readonly State state;
  internal bool Route=>state!=State.Fixed;
  internal bool Drop=>id==127||id==129||id==131;
  internal string Key=>"ОК"+id.ToString("D3");
  internal Bay(int i,float x,float y,float z,float nx,float nz,float w,State type){
   id=i;p=new V(x,y,z);n=new V(nx,0,nz).normalized;width=w;state=type;
  }
 }
 static readonly Bay[] bays={
  new Bay(1,11.54450f,1.89150f,0.08410f,0.98316f,-0.18275f,1.41599f,State.Glazed),
  new Bay(2,10.60245f,1.89150f,-3.56185f,0.94777f,-0.31897f,1.41706f,State.Fixed),
  new Bay(3,9.17900f,1.89150f,-7.01400f,0.89570f,-0.44466f,1.34599f,State.Open),
  new Bay(4,6.41600f,1.89150f,-11.43400f,0.79339f,-0.60872f,1.41501f,State.Fixed),
  new Bay(5,4.25840f,1.89150f,-13.91770f,0.71461f,-0.69953f,1.41606f,State.Glazed),
  new Bay(6,-5.98885f,1.89150f,-20.44755f,0.33049f,-0.94381f,1.42108f,State.Fixed),
  new Bay(7,-9.15900f,1.89150f,-21.35600f,0.21306f,-0.97704f,1.41510f,State.Open),
  new Bay(8,-12.41400f,1.89150f,-21.87200f,0.09239f,-0.99572f,1.41898f,State.Fixed),
  new Bay(9,-20.38105f,1.89150f,-21.45300f,-0.19981f,-0.97983f,1.40908f,State.Glazed),
  new Bay(10,-23.56200f,1.89150f,-20.60200f,-0.31895f,-0.94777f,1.41706f,State.Fixed),
  new Bay(11,-26.62180f,1.89150f,-19.36945f,-0.43050f,-0.90259f,1.42004f,State.Open),
  new Bay(12,-32.16600f,1.89150f,-15.83200f,-0.63606f,-0.77164f,1.41401f,State.Fixed),
  new Bay(13,-34.58000f,1.89150f,-13.58500f,-0.72381f,-0.69000f,1.41105f,State.Open),
  new Bay(14,-36.70200f,1.89150f,-11.05600f,-0.80282f,-0.59622f,1.40904f,State.Fixed),
  new Bay(15,-38.49500f,1.89150f,-8.29800f,-0.86949f,-0.49395f,1.41798f,State.Glazed),
  new Bay(16,-39.94000f,1.89150f,-5.33000f,-0.92320f,-0.38431f,1.40802f,State.Fixed),
  new Bay(18,-7.00000f,2.34150f,33.90000f,-1.00000f,0.00000f,2.20000f,State.Open),
  new Bay(19,-23.00000f,2.34150f,27.90000f,1.00000f,-0.00000f,2.20000f,State.Glazed),
  new Bay(22,-7.00000f,2.34150f,22.90000f,-1.00000f,0.00000f,2.20000f,State.Glazed),
  new Bay(24,26.53250f,1.89150f,-1.20590f,-0.98873f,0.14974f,2.19707f,State.Open),
  new Bay(25,25.83250f,1.89150f,-4.80190f,-0.97277f,0.23175f,2.20198f,State.Fixed),
  new Bay(26,24.82405f,1.89150f,-8.32100f,-0.94777f,0.31897f,2.19604f,State.Open),
  new Bay(27,23.51000f,1.89150f,-11.74400f,-0.91706f,0.39874f,2.20598f,State.Fixed),
  new Bay(28,17.86300f,1.89150f,-21.14600f,-0.78260f,0.62252f,2.20205f,State.Open),
  new Bay(29,15.46200f,1.89150f,-23.90700f,-0.72795f,0.68563f,2.20290f,State.Fixed),
  new Bay(30,12.82500f,1.89150f,-26.45000f,-0.66262f,0.74895f,2.19103f,State.Open),
  new Bay(32,-1.67900f,1.89150f,-34.82405f,-0.31897f,0.94777f,2.19604f,State.Glazed),
  new Bay(34,-30.39200f,1.89150f,-34.07100f,0.36981f,0.92911f,2.19709f,State.Open),
  new Bay(35,-41.14600f,1.89150f,-27.86300f,0.62251f,0.78261f,2.20205f,State.Glazed),
  new Bay(37,-46.45000f,1.89150f,-22.82500f,0.74912f,0.66244f,2.19103f,State.Open),
  new Bay(39,-52.58200f,1.89150f,-13.73800f,0.89336f,0.44933f,2.20706f,State.Glazed),
  new Bay(41,-55.26200f,1.89150f,-6.92700f,0.95829f,0.28579f,2.20404f,State.Open),
  new Bay(42,11.00000f,1.89150f,5.00000f,-0.00000f,1.00000f,3.20000f,State.Glazed),
  new Bay(44,21.00000f,1.89150f,5.00000f,-0.00000f,1.00000f,3.20000f,State.Open),
  new Bay(46,31.00000f,1.89150f,5.00000f,-0.00000f,1.00000f,3.20000f,State.Glazed),
  new Bay(48,12.00000f,1.89150f,18.00000f,0.00000f,-1.00000f,2.50000f,State.Open),
  new Bay(50,22.00000f,1.89150f,18.00000f,0.00000f,-1.00000f,2.50000f,State.Open),
  new Bay(52,32.00000f,1.89150f,18.00000f,0.00000f,-1.00000f,2.50000f,State.Open),
  new Bay(54,42.00000f,1.89150f,18.00000f,0.00000f,-1.00000f,2.50000f,State.Open),
  new Bay(123,26.00000f,6.09150f,5.00000f,-0.00000f,1.00000f,3.20000f,State.Open),
  new Bay(127,17.00000f,6.09150f,18.00000f,0.00000f,-1.00000f,2.50000f,State.Open),
  new Bay(129,26.36000f,6.09150f,18.00000f,0.00000f,-1.00000f,1.08000f,State.Open),
  new Bay(131,37.00000f,6.09150f,18.00000f,0.00000f,-1.00000f,2.50000f,State.Open),
 };

 // Coordinates in the window plane in metres, origin at centre of opening.
 // Faces use separate normals. The material and its own packed maps stay
 // on the original renderer. Each sheet uses exactly 24 consecutive indices
 // in the vertex buffer so it can fall as one even after earlier impacts.
 sealed class Sections {
  readonly List<V> positions=new List<V>();
  readonly List<Vector2> tex=new List<Vector2>();
  readonly List<Color32> colors=new List<Color32>();
  readonly List<int> indices=new List<int>();
  readonly Matrix4x4 toLocal;
  readonly bool glass;
  readonly float offset;
  internal Sections(Bay b,Transform t,bool plate){
   glass=plate;offset=b.id*.2731f;
   toLocal=t.worldToLocalMatrix*Matrix4x4.TRS(b.p,Quaternion.LookRotation(b.n,V.up),V.one);
  }
  void Face(V p,V a,V b,byte tone) {
   int j=positions.Count;
   void Point(V x){
    positions.Add(toLocal.MultiplyPoint3x4(x));
    if(glass)tex.Add(new Vector2(x.x*.57f+offset,x.y*.47f+.5f));
    else {
     V normal=V.Cross(a,b).normalized;
     Vector2 uv=Mathf.Abs(normal.z)>.65f?new Vector2(x.x,x.y):
      Mathf.Abs(normal.x)>.65f?new Vector2(x.z,x.y):new Vector2(x.x,x.z);
     tex.Add(uv*1.35f+new Vector2(offset,.28f));
    }
    colors.Add(glass?new Color32(255,255,255,255):new Color32(tone,(byte)(tone-3),(byte)(tone-9),255));
   }
   Point(p);Point(p+a);Point(p+a+b);Point(p+b);
   indices.Add(j);indices.Add(j+1);indices.Add(j+2);
   indices.Add(j);indices.Add(j+2);indices.Add(j+3);
  }
  internal void Bar(float l,float r,float low,float high,float back,float front,byte tone=104){
   if(r<=l||high<=low||front<=back)throw new ArgumentOutOfRangeException("Window joinery");
   V x=V.right*(r-l),y=V.up*(high-low),z=V.forward*(front-back);
   Block(new V(l,low,back),x,y,z,tone);
  }
  void Block(V p,V x,V y,V z,byte tone){
   Face(p+z,x,y,tone);Face(p,y,x,tone);
   Face(p+x,y,z,tone);Face(p,z,y,tone);
   Face(p+y,z,x,tone);Face(p,x,z,tone);
  }
  internal void Pane(float l,float r,float low,float high){
   // A narrow overlap under the retaining bead keeps every edge seated.
   Bar(l-.003f,r+.003f,low-.003f,high+.003f,-.003f,.003f);
  }
  internal Mesh Build(string name){
   var m=new Mesh{name=name};
   m.SetVertices(positions);m.SetUVs(0,tex);m.SetColors(colors);
   m.SetTriangles(indices,0);m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();
   return m;
  }
 }

 // Two ordinary lights with a meeting stile, not a bespoke square hole.
 // On narrow French windows the meeting stile belongs to the removed leaf.
 static void Joinery(Bay b,Sections steel,Sections glass,out float axis,out float half){
  float w=b.width*.5f;
  float left=-w+.058f,right=w-.058f;
  if(b.id==3){w-=.26f;right-=.26f;} // Return a plastered pier beside D085.
  if(b.id==25||b.id==27||b.id==28)right=.909f;
  if(b.id==29)left=-.909f;
  float lo=-b.width*.5f-.043f,hi=w+.043f;
  const float bottom=-.982f,head=.776f,top=.996f,bar=.044f;
  steel.Bar(lo,hi,-1.082f,bottom,-.126f,.13f,94);
  steel.Bar(lo-.008f,hi+.008f,-1.076f,-1.033f,-.152f,.149f,120);
  steel.Bar(lo,hi,top,1.055f,-.099f,.1f);
  steel.Bar(lo,left,bottom,top,-.084f,.078f);
  steel.Bar(right,hi,bottom,top,-.084f,.078f);
  steel.Bar(left,right,head,head+bar,-.041f,.043f);
  foreach(int s in new[]{-1,1}){
   float z=s*.084f;
   steel.Bar(left-.036f,left+.003f,bottom,top,z-.012f,z+.012f,123);
   steel.Bar(right-.003f,right+.036f,bottom,top,z-.012f,z+.012f,123);
   steel.Bar(left+.003f,right-.003f,bottom-.014f,bottom+.004f,s*.128f-.009f,s*.128f+.009f,112);
   steel.Bar(left+.003f,right-.003f,head+.002f,head+.016f,s*.042f-.005f,s*.042f+.005f,124);
  }
  bool french=b.width<1.6f;
  float middle=b.id==44?.53f:(left+right)*.5f;
  float post=b.id==42?.123f:.025f;
  float last=middle-post,first=middle+post;
  steel.Bar(last,first,head+bar,top,-.033f,.033f);
  glass.Pane(left,last,head+bar,top);glass.Pane(first,right,head+bar,top);
  void Retained(float x,float y){
   // The crossbar stays entirely within the fixed sash.
   steel.Bar(x,y,-.132f,-.09f,-.032f,.034f);
   glass.Pane(x,y,bottom,-.132f);
   glass.Pane(x,y,-.09f,head);
  }
  if(!french||!b.Route){
   steel.Bar(last,first,bottom,head,-.042f,.044f);
   foreach(int s in new[]{-1,1})
    steel.Bar(middle-.011f,middle+.011f,bottom,head,s*.043f-.005f,s*.043f+.005f,126);
  }
  axis=middle;half=0;
  if(!b.Route){Retained(left,last);Retained(first,right);return;}
  // At OK039 the right light faces the ironwork of s:29-12.
  bool second=b.id==22||b.id==26||b.id==28||b.id==35||b.id==46||b.id==52||b.id==127;
  float l=left,r=right;
  if(!french){
   if(second){Retained(left,last);l=first;}
   else{Retained(first,right);r=last;}
  }
  axis=(l+r)*.5f;half=(r-l)*.5f;
  // Paired hinge knuckles on the jambs locate the missing / glazed sash.
  foreach(int side in new[]{-1,1}){
   if(!french&&(side>0)!=second)continue;
   float x=side<0?l-.016f:r+.016f;
   foreach(float y in new[]{-.771f,.52f}){
    steel.Bar(x-.016f,x+.016f,y,y+.115f,.028f,.098f,80);
    steel.Bar(x-.009f,x+.009f,y-.007f,y+.122f,.092f,.111f,141);
   }
  }
  steel.Bar(l,r,-1.017f,bottom,-.21f,-.13f,154);
  steel.Bar(l,r,-1.017f,bottom,.13f,.21f,154);
  steel.Bar(l,r,-1.059f,-1.017f,-.21f,-.193f,132);
  steel.Bar(l,r,-1.059f,-1.017f,.193f,.21f,132);
  if(b.state==State.Glazed)glass.Pane(l,r,bottom,head);
 }

 static bool Ready(MeshFilter f){
  return f && f.sharedMesh && f.sharedMesh.isReadable && f.sharedMesh.subMeshCount==1 &&
   f.TryGetComponent<MeshRenderer>(out var r)&&r.enabled&&!r.forceRenderingOff&&!r.isPartOfStaticBatch&&r.sharedMaterial;
 }
 static bool Ballistic(MeshFilter f){
  return Ready(f)&&f.TryGetComponent<BallisticCollider>(out var bc)&&bc&&
    f.TryGetComponent<MeshCollider>(out var c)&&c.enabled&&c.sharedMesh==f.sharedMesh;
 }
 static string Check(Bay b,V foot,float half,Collider pane){
  int mask=(1<<11)|(1<<18)|(1<<9);
  var findings=new List<string>();
  var middle=Physics.OverlapBox(foot+V.up*1.785f,new V(half-.043f,.84f,.47f),
    Quaternion.LookRotation(b.n),mask,QueryTriggerInteraction.Ignore);
  bool covered=false;
  foreach(var c in middle){
   if(c==pane){covered=true;continue;}
   findings.Add("span="+c.name);
  }
  if(covered!=(b.state==State.Glazed))findings.Add("pane="+covered);
  foreach(int side in new[]{-1,1}){
   var pos=foot+side*.84f*b.n;
   var label=side<0?"outside":"inside";
   if(side<0&&b.Drop)continue; // Intentional open drop on the second floor.
   bool floor=false;
   foreach(var hit in Physics.RaycastAll(pos+V.up*.56f,V.down,1.06f,mask,QueryTriggerInteraction.Ignore)){
    if(hit.normal.y>.65f&&Mathf.Abs(hit.point.y-pos.y)<.22f){floor=true;break;}
   }
   if(!floor)findings.Add(label+"-floor");
   foreach(var c in Physics.OverlapCapsule(pos+V.up*.45f,pos+V.up*1.36f,.274f,mask,QueryTriggerInteraction.Ignore))
    findings.Add(label+"="+c.name);
  }
  return findings.Count==0?null:b.Key+":"+string.Join("+",findings);
 }

 readonly List<Func<string>> checks=new List<Func<string>>();
 static bool Loading(Bay b)=>b.id==18||b.id==19||b.id==22;
 void Landing(Bay b,MeshFilter frame,float axis,int layer){
  // The receiving rooms sit 45 cm above the apron. Three 15 cm
  // treads give the sill the same effective height on either side.
  var go=new GameObject("Loading steps "+b.Key){layer=layer};
  var tr=go.transform;
  tr.SetParent(transform,false);
  V origin=b.p+V.Cross(V.up,b.n)*axis;origin.y=0;
  tr.SetPositionAndRotation(origin,Quaternion.LookRotation(b.n));
  var deck=new Sections(b,tr,false);
  float offset=-b.p.y;
  for(int i=0;i<3;i++){
   float start=-1.52f-.31f*i,end=i==0?0:start+.31f;
   float h=.45f-.15f*i;
   deck.Bar(axis-.89f,axis+.89f,offset-.012f,offset+h,start,end,(byte)(139-5*i));
   deck.Bar(axis-.9f,axis+.9f,offset+h-.046f,offset+h-.002f,start-.014f,start,110);
   var c=go.AddComponent<BoxCollider>();c.center=new V(0,h*.5f,(start+end)*.5f);
   c.size=new V(1.78f,h,end-start);
  }
  for(int j=0;j<9;j++){
   float z=-1.4f+j*.14f;
   deck.Bar(axis-.84f,axis+.84f,offset+.449f,offset+.454f,z,z+.016f,104);
  }
  var m=deck.Build("Loading steps "+b.Key);
  owned.Add(m);go.AddComponent<MeshFilter>().sharedMesh=m;
  go.AddComponent<MeshRenderer>().sharedMaterial=frame.GetComponent<MeshRenderer>().sharedMaterial;
 }
 void Fit(Bay b,MeshFilter frame,MeshFilter original,MeshFilter template,int layer){
  bool courtyard=b.id<=16;
  if(!Ready(frame)||!Ready(original)||!Ballistic(courtyard?template:original))
   throw new InvalidOperationException("missing frame/pane or ballistic surface");
  var bounds=frame.GetComponent<MeshRenderer>().bounds;
  if(!bounds.Contains(b.p))throw new InvalidOperationException("frame outside expected coordinates");
  var parent=frame.transform.parent;
  var floor=b.p.y-1.8915f;
  var sill=parent.Find("Sill "+b.Key);
  var existing=sill?sill.GetComponent<BoxCollider>():null;
  var steel=new Sections(b,frame.transform,false);
  var glass=new Sections(b,original.transform,true);
  Joinery(b,steel,glass,out float axis,out float half);
  Mesh trim=steel.Build(frame.sharedMesh.name);
  owned.Add(trim);
  Mesh plate=glass.Build(original.sharedMesh.name);
  owned.Add(plate);
  MeshFilter sheet=original;
  if(courtyard){
   // The 16 old gallery gaps never had a ballistic glass component.
   // Duplicate an unmodified SDK pane with its glass surface settings,
   // detached from the source window and aligned to the actual recipient.
   var replica=Instantiate(template.gameObject,original.transform.parent,false);
   replica.name="Glazing126 "+b.Key;
   var t=replica.transform;
   t.localPosition=original.transform.localPosition;t.localRotation=original.transform.localRotation;
   t.localScale=original.transform.localScale;
   sheet=replica.GetComponent<MeshFilter>();
   sheet.GetComponent<MeshRenderer>().sharedMaterial=original.GetComponent<MeshRenderer>().sharedMaterial;
   original.gameObject.SetActive(false);
  }
  var plateShape=sheet.GetComponent<MeshCollider>();
  sheet.sharedMesh=plate;plateShape.sharedMesh=plate;
  sheet.gameObject.AddComponent<SectionedGlass126>();
  frame.sharedMesh=trim;
  frame.gameObject.layer=b.Route?layer:11;
  var old=frame.GetComponent<MeshCollider>();
  if(!old)old=frame.gameObject.AddComponent<MeshCollider>();
  old.sharedMesh=trim;
  // Bent rods from the original broken sashes otherwise float in the exit.
  var rod=parent.Find("rod09");
  if(rod)rod.gameObject.SetActive(false);
  if(b.id==123){
   var boards=parent.Find("trim");
   if(boards)boards.gameObject.SetActive(false);
  }
  if(!b.Route){
   if(existing)existing.enabled=false;
   return;
  }
  // Match the previously play-tested gallery sill layer and depth. The
  // physical ledge is always present, the centre pane has its own collider.
  if(!existing){
   var go=new GameObject("Sill "+b.Key);
   go.transform.SetParent(parent,false);
   existing=go.AddComponent<BoxCollider>();
  }
  existing.gameObject.layer=layer;
  var n=b.n;
  var foot=b.p+V.Cross(V.up,n)*axis;
  foot.y=floor+.455f;
  existing.transform.SetPositionAndRotation(foot,Quaternion.LookRotation(n));
  existing.center=V.zero;
  existing.size=new V(2f*half,.91f,.42f);
  if(Loading(b))Landing(b,frame,axis,layer);
  foot.y=floor;
  checks.Add(()=>Check(b,foot,half,plateShape));
 }
 internal static string Install(GameObject root){
  if(root.TryGetComponent<Windows126>(out _))return "Windows126 already installed";
  int layer=LayerMask.NameToLayer("LowPolyCollider");
  if(layer!=18)return "Windows126 missing EFT sill layer";
  var owner=root.AddComponent<Windows126>();
  var frames=new Dictionary<string,MeshFilter>(StringComparer.Ordinal);
  var panels=new Dictionary<string,MeshFilter>(StringComparer.Ordinal);
  foreach(var mf in root.GetComponentsInChildren<MeshFilter>(false)){
   var m=mf.sharedMesh;
   if(!m||!m.name.StartsWith("ОК",StringComparison.Ordinal)||m.name.Length<8||m.name[5]!='|')continue;
   string key=m.name.Substring(0,5);
   if(m.name.EndsWith("|window",StringComparison.Ordinal))frames[key]=mf;
   if(m.name.EndsWith("|glass",StringComparison.Ordinal))panels[key]=mf;
  }
  // The SDK export of OK051 is a single Glass ballistic collider, with
  // no editor-only source mesh component or nested objects to duplicate.
  panels.TryGetValue("ОК051",out var donor);
  if(!Ballistic(donor))panels.TryGetValue("ОК049",out donor);
  int placed=0,open=0,intact=0,inner=0;var misses=new List<string>();
  foreach(var b in bays){
   try{
    owner.Fit(b,frames[b.Key],panels[b.Key],donor,layer);
    placed++;if(b.id<=16)inner++;
    if(b.state==State.Open)open++;
    if(b.state==State.Glazed)intact++;
   }catch(Exception e){misses.Add(b.Key+":"+e.Message);}
  }
  string repairs=owner.Repair127(root,frames,panels,misses);
  Physics.SyncTransforms();
  var issues=new List<string>();
  foreach(var check in owner.checks){
   var item=check();
   if(item!=null)issues.Add(item);
  }
  owner.checks.Clear();
  return $"Windows126 fitted={placed}/{bays.Length} open={open} impact={intact} grid={placed-open-intact} courtyard={inner} drops=3 {repairs} skipped={misses.Count} "+string.Join(",",misses)+
   $" checks={issues.Count} "+string.Join(",",issues);
 }
}
