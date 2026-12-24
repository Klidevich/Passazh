using UnityEngine;

// Reduce the static colour split on the raid camera only. Never change a
// profile or a shared Prism preset. Leave later gameplay effects in control.
internal sealed class Lens116 {
 Camera camera;
 ChromaticAberration fringe;
 PrismEffects prism;
 float previous,reduced,priorPrism,localPrism;
 // Camera initialization can reapply its default preset after we attach.
 // Reconcile only an exact reset to that preset. Do not scale our own
 // value twice or override the variable effects of injury and medication.
 public void BeforeCull(Camera eye){
  if(eye!=camera)return;
  if(fringe && previous!=reduced && fringe.Shift==previous)fringe.Shift=reduced;
  if(prism && priorPrism!=localPrism && prism.chromaticIntensity==priorPrism)
   prism.chromaticIntensity=localPrism;
 }
 public string Apply(Camera current){
  if(current && (current.cameraType!=CameraType.Game || current.name!="FPS Camera"))current=null;
  if(current==camera && (!current || (fringe && current.GetComponent<ChromaticAberration>()==fringe)))return null;
  Clear();
  if(!current)return null;
  camera=current;
  fringe=current.GetComponent<ChromaticAberration>();
  prism=current.GetComponent<PrismEffects>();
  if(fringe){
   previous=fringe.Shift;
   reduced=previous*.08f;
   fringe.Shift=reduced;
  }
  if(prism && prism.useChromaticAberration){
   priorPrism=prism.chromaticIntensity;
   localPrism=priorPrism*.08f;
   prism.chromaticIntensity=localPrism;
  }else prism=null;
  return $"Passage116 lens {current.name} shift={previous:F6}->{reduced:F6} enabled={fringe&&fringe.enabled} prism={priorPrism:F6}->{localPrism:F6}";
 }
 public void Clear(){
  if(fringe && fringe.Shift==reduced)fringe.Shift=previous;
  if(prism && prism.chromaticIntensity==localPrism)prism.chromaticIntensity=priorPrism;
  previous=reduced=priorPrism=localPrism=0;
  fringe=null;prism=null;camera=null;
 }
}
