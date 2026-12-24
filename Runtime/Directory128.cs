using UnityEngine;
using System.IO;
using System.Linq;
using V=UnityEngine.Vector3;

internal sealed partial class Models126 {
 Paper enamel128;
 Material metal128;
 Material lens128;
 int placed128;
 internal static string Directory128(GameObject root){
  var owner=root.GetComponent<Models126>();
  if(!owner||owner.printed?.mat==null)return "P128 missing print stock";
  using var stream=typeof(Models126).Assembly.GetManifestResourceStream("Passage.Plates128");
  using var reader=new BinaryReader(stream);
  var tex=owner.Own(new Texture2D(2,2,TextureFormat.RGBA32,true,false));
  if(!ImageConversion.LoadImage(tex,reader.ReadBytes((int)stream.Length),true))return "P128 missing directory";
  tex.wrapMode=TextureWrapMode.Clamp;tex.anisoLevel=8;tex.filterMode=FilterMode.Trilinear;
  var m=owner.Own(new Material(owner.printed.mat));
  m.name="Passage 128 • эмаль";m.mainTexture=tex;
  m.SetColor("_Tint",new Color(.98f,.97f,.92f));m.SetFloat("_Wet",.025f);
  owner.enamel128=new Paper{mat=m};
  owner.lens128=root.GetComponentsInChildren<MeshRenderer>().Select(x=>x.sharedMaterial).FirstOrDefault(x=>x&&x.name=="Glow");
  owner.metal128=root.GetComponentsInChildren<MeshRenderer>().Select(x=>x.sharedMaterial).FirstOrDefault(x=>x&&x.name=="iron"&&x.shader.name=="Passage/Faceted");
  if(!owner.metal128)owner.metal128=owner.Own(new Material(m){mainTexture=Texture2D.whiteTexture});
  Physics.SyncTransforms();
  owner.Sites128();
  return $"P128 directory mounted={owner.placed128}/24 lenses={owner.lit128}";
 }
 int lit128;
 void Light128(Transform sign){
  var glass=GameObject.CreatePrimitive(PrimitiveType.Cube);
  glass.name="Рассеиватель";
  var c=glass.GetComponent<Collider>();c.enabled=false;Destroy(c);
  glass.transform.SetParent(sign,false);
  glass.transform.localPosition=new V(0,.274f,-.218f);
  glass.transform.localScale=new V(.366f,.013f,.058f);
  var mr=glass.GetComponent<MeshRenderer>();mr.sharedMaterial=lens128;
  mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  var spot=new GameObject("Подсветка номера");
  spot.transform.SetParent(sign,false);
  spot.transform.localPosition=new V(0,.248f,-.218f);
  spot.transform.localRotation=Quaternion.LookRotation(new V(0,-.235f,.218f));
  var light=spot.AddComponent<Light>();
  light.type=LightType.Spot;light.range=.97f;light.intensity=2.2f;
  light.spotAngle=132;light.innerSpotAngle=76;
  light.color=new Color(.94f,.95f,.84f);
  light.cullingMask&=~(1<<19);
  lit128++;
 }
 void Mount128(int i,int id,float x,float y,float z,float nx,float nz,float width){
  V n=new V(nx,0,nz),centre=new V(x,y,z),right=V.Cross(n,V.up);
  // Hit the actual wall, including the curved stair core. Test both anchors.
  bool Anchor(float dx,out RaycastHit hit)=>Physics.Raycast(centre+n*.55f+right*dx,-n,out hit,.96f,(1<<9)|(1<<11)|(1<<18),QueryTriggerInteraction.Ignore)&&V.Dot(n,hit.normal)>.9f;
  if(!Anchor(-width*.412f,out var l)||!Anchor(width*.412f,out var r)||Mathf.Abs(l.distance-r.distance)>.09f)return;
  var mount=centre+n*(.55f-Mathf.Min(l.distance,r.distance)+.042f);
  var go=new GameObject("Указатель Д"+id.ToString("000")){layer=l.collider.gameObject.layer};
  go.transform.SetParent(transform,false);
  go.transform.SetPositionAndRotation(mount,Quaternion.LookRotation(-n));
  var f=go.AddComponent<MeshFilter>();var mr=go.AddComponent<MeshRenderer>();
  mr.sharedMaterial=metal128;
  var b=new Builder(enamel128);
  b.Begin(f,mount,go.transform.rotation);
  bool lamp=i>=12&&lens128;
  b.Enamel128(i,width*1000f,(l.distance-r.distance)*1000,lamp);
  f.sharedMesh=b.Make(this,Own(new Mesh{name=go.name}));b.Bind(mr);
  if(lamp)Light128(go.transform);
  placed128++;
 }
 internal sealed partial class Builder {
  internal void Enamel128(int index,float w,float delta,bool lit){
   if(lit){
    Box(Black,0,305,-218,412,49,94);
    Box(Steel,0,311,-97,31,24,230);
    Box(Steel,0,282,3,48,125,23);
    Box(Black,0,219,0,34,152,19);
   }
   float h=w*.295f;
   Box(Black,0,0,0,w+14,h+14,21);
   foreach(int s in new[]{-1,1}){
    float len=42+Mathf.Max(0,-s*delta);
    Box(Steel,s*w*.412f,0,len*.5f,33,h*.78f,len+10);
    Box(Steel,0,s*(h*.5f+3),-10,w+4,7,9);
    foreach(int t in new[]{-1,1})Rod(Edge,new V(s*w*.471f,t*h*.39f,-12),new V(s*w*.471f,t*h*.39f,-17),7,6,8);
   }
   int x=index%4*512,y=index/4*170;
   int k=positions.Count;
   void Corner(int a,int b)=>Point(new V(a*w*.5f,b*h*.5f,-12),Color.white,
    new Vector2((x+256+249*a)/2048f,1f-(y+85-78*b)/1024f));
   Corner(-1,-1);Corner(-1,1);Corner(1,1);Corner(1,-1);
   current=form;Quad(print,k);
  }
 }
}
