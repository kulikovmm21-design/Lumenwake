using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Lumenwake {
 public static class WorldBuilder {
  public const float Radius=29;
  public static readonly Color Mint=new Color(.27f,.92f,.77f),Gold=new Color(1,.72f,.28f),Coral=new Color(1,.3f,.35f),Navy=new Color(.045f,.085f,.15f),Stone=new Color(.13f,.32f,.35f);
  static readonly Dictionary<Color,Material> materials=new Dictionary<Color,Material>();
  public static Material Material(Color color){if(materials.TryGetValue(color,out var mat)&&mat)return mat;mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));mat.color=color;mat.SetFloat("_Smoothness",.25f);materials[color]=mat;return mat;}
  public static GameObject Part(string name,Transform parent,PrimitiveType type,Vector3 position,Vector3 scale,Color color,bool collider=false){var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=Material(color);if(!collider){var c=go.GetComponent<Collider>();c.enabled=false;if(Application.isPlaying)Object.Destroy(c);else Object.DestroyImmediate(c);}else {go.layer=8;if(type==PrimitiveType.Cylinder){var c=go.GetComponent<Collider>();c.enabled=false;if(Application.isPlaying)Object.Destroy(c);else Object.DestroyImmediate(c);go.AddComponent<MeshCollider>().sharedMesh=go.GetComponent<MeshFilter>().sharedMesh;}}return go;}
  public static void Tint(GameObject obj,Color color){var renderer=obj.GetComponent<Renderer>();var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",color);renderer.SetPropertyBlock(block);}
  public static void Build(){
   Random.InitState(7142);var root=new GameObject("Garden of the Last Beacon").transform;
   RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.42f,.57f,.65f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.04f,.09f,.16f);RenderSettings.fogMode=FogMode.Exponential;RenderSettings.fogDensity=.009f;
   Part("Floating island",root,PrimitiveType.Cylinder,new Vector3(0,-1.7f,0),new Vector3(60,1.5f,60),Navy);
   Part("Garden floor",root,PrimitiveType.Cylinder,new Vector3(0,-.3f,0),new Vector3(58,.3f,58),Stone,true);
   Part("Ancient foundation",root,PrimitiveType.Cylinder,new Vector3(0,-.05f,0),new Vector3(12,.07f,12),new Color(.2f,.41f,.42f));
   for(int i=0;i<24;i++){float angle=i*Mathf.PI/12;Vector3 p=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*27;Part("Edge stone",root,PrimitiveType.Cube,p+Vector3.up*.25f,new Vector3(2,.5f,1),new Color(.2f,.4f,.42f)).transform.rotation=Quaternion.Euler(0,-angle*Mathf.Rad2Deg,0);}
   for(int i=0;i<85;i++){Vector2 v=Random.insideUnitCircle*27;var tile=Part("Inlaid tile",root,PrimitiveType.Cube,new Vector3(v.x,.025f,v.y),new Vector3(Random.Range(1.2f,3.8f),.055f,Random.Range(.7f,2f)),i%3==0?new Color(.21f,.4f,.4f):new Color(.16f,.35f,.37f));tile.transform.rotation=Quaternion.Euler(0,Random.Range(-20,20),0);}
   for(int i=0;i<10;i++){float a=i*Mathf.PI/5+.15f;float r=i%2==0?18:24;Vector3 p=new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);Part("Ruin plinth",root,PrimitiveType.Cube,p+Vector3.up*.35f,new Vector3(2,.7f,2),Navy,true);Part("Ruin column",root,PrimitiveType.Cube,p+Vector3.up*1.6f,new Vector3(.9f,2,1),new Color(.26f,.48f,.47f),true);Part("Amber inset",root,PrimitiveType.Cube,p+new Vector3(0,1.8f,-.53f),new Vector3(.22f,.75f,.08f),Gold);
    for(int j=0;j<3;j++){Vector3 q=p+new Vector3(Random.Range(-2f,2f),.5f,Random.Range(-2f,2f));var crystal=Part("Coral crystal",root,PrimitiveType.Cube,q,new Vector3(.32f,Random.Range(.7f,1.7f),.32f),i%2==0?Coral:Mint);crystal.transform.rotation=Quaternion.Euler(15,35,25);}
   }
   var beacon=new GameObject("Last beacon").transform;beacon.SetParent(root);Part("Beacon pedestal",beacon,PrimitiveType.Cylinder,new Vector3(0,.35f,0),new Vector3(3,.35f,3),Navy,true);Part("Beacon stem",beacon,PrimitiveType.Cylinder,new Vector3(0,1.4f,0),new Vector3(.8f,1,.8f),Stone,true);var heart=Part("Lighthouse heart",beacon,PrimitiveType.Cube,new Vector3(0,3.1f,0),Vector3.one*.85f,Gold);heart.transform.rotation=Quaternion.Euler(35,0,45);heart.AddComponent<SpinDecoration>();
   for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var rune=Part("Radial rune",root,PrimitiveType.Cube,new Vector3(Mathf.Cos(a)*4,.05f,Mathf.Sin(a)*4),new Vector3(.2f,.06f,1.2f),Gold);rune.transform.rotation=Quaternion.Euler(0,90-a*Mathf.Rad2Deg,0);}
   var sun=new GameObject("Warm directional light").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.6f;sun.color=new Color(1,.88f,.72f);sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(48,-35,0);
   var fill=new GameObject("Sky fill").AddComponent<Light>();fill.type=LightType.Directional;fill.intensity=.45f;fill.color=Mint;fill.transform.rotation=Quaternion.Euler(30,145,0);fill.shadows=LightShadows.None;
   var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.035f,.07f,.13f);camera.orthographic=true;camera.orthographicSize=12;camera.nearClipPlane=.1f;camera.farClipPlane=150;camera.gameObject.AddComponent<AudioListener>();camera.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;camera.gameObject.AddComponent<FollowCamera>();
   var volume=new GameObject("Atmosphere").AddComponent<Volume>();volume.isGlobal=true;volume.profile=ScriptableObject.CreateInstance<VolumeProfile>();var vignette=volume.profile.Add<Vignette>();vignette.intensity.Override(.24f);vignette.smoothness.Override(.55f);var bloom=volume.profile.Add<Bloom>();bloom.intensity.Override(.22f);bloom.threshold.Override(.95f);var colors=volume.profile.Add<ColorAdjustments>();colors.postExposure.Override(.2f);colors.contrast.Override(10);colors.saturation.Override(8);
   Physics.IgnoreLayerCollision(9,9,true);
  }
 }
}
