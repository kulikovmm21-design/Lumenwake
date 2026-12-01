using System;
using UnityEngine;
namespace Lumenwake {
 public class Health : MonoBehaviour {
  public float Current {get; private set;} public float Max {get; private set;}
  public float armor, invulnerableUntil; public event Action Died; public event Action<float> Damaged;
  public void ResetHealth(float amount) {Max=Current=amount; invulnerableUntil=0;}
  public bool Damage(float amount) {if(Current<=0 || Time.time<invulnerableUntil)return false; float actual=Mathf.Max(0,amount*(1-armor)); Current=Mathf.Max(0,Current-actual); Damaged?.Invoke(actual); if(Current<=0)Died?.Invoke(); return true;}
  public void Heal(float amount) {if(Current>0)Current=Mathf.Min(Max,Current+amount);}
  public void IncreaseMax(float amount){Max+=amount; Heal(amount);}
 }
}
