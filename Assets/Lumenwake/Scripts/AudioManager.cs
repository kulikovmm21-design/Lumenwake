using System.Collections.Generic;
using UnityEngine;
namespace Lumenwake {
 public class AudioManager:MonoBehaviour {
  AudioSource source;readonly Dictionary<int,AudioClip> cache=new Dictionary<int,AudioClip>();float last;
  void Awake(){source=gameObject.AddComponent<AudioSource>();source.spatialBlend=0;AudioListener.volume=PlayerPrefs.GetFloat("Volume",.5f);}
  public void Cue(float frequency,float duration,float volume=.18f){if(Time.unscaledTime-last<.03f)return;last=Time.unscaledTime;int key=Mathf.RoundToInt(frequency)*1000+Mathf.RoundToInt(duration*1000);if(!cache.TryGetValue(key,out var clip)){int count=Mathf.RoundToInt(22050*duration);var samples=new float[count];for(int i=0;i<count;i++){float t=(float)i/count;samples[i]=Mathf.Sin(i*frequency*Mathf.PI*2/22050)*Mathf.Sin(t*Mathf.PI)*Mathf.Exp(-t*3);}clip=AudioClip.Create("Lumen tone",count,1,22050,false);clip.SetData(samples,0);cache[key]=clip;}source.PlayOneShot(clip,volume);}
  void OnDestroy(){foreach(var clip in cache.Values)Destroy(clip);}
 }
}
