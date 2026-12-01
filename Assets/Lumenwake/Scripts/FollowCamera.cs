using UnityEngine;
namespace Lumenwake {
 public class FollowCamera:MonoBehaviour {
  public Transform target;Vector3 focus;float trauma;
  public void Shake(float amount){trauma=Mathf.Max(trauma,amount);}
  void LateUpdate(){var g=GameManager.I;Vector3 desired=target?target.position:new Vector3(3,0,3);focus=Vector3.Lerp(focus,desired,1-Mathf.Exp(-7*Time.unscaledDeltaTime));float shake=PlayerPrefs.GetFloat("Shake",.5f)*trauma;transform.position=focus+new Vector3(0,20,-17)+Random.insideUnitSphere*shake;transform.rotation=Quaternion.Euler(50,0,0);trauma=Mathf.Max(0,trauma-Time.unscaledDeltaTime);}
 }
}
