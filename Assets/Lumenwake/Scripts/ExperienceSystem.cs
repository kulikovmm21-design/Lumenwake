using UnityEngine;
namespace Lumenwake {
 public class ExperienceSystem : MonoBehaviour {
  public int Level {get;private set;}=1; public int XP {get;private set;} public int Needed=>12+(Level-1)*7;
  public void Add(int amount){XP+=amount;CheckLevel();}
  public void CheckLevel(){if(XP<Needed||!GameManager.I.IsPlaying)return; XP-=Needed;Level++;GameManager.I.Upgrades.Offer();}
 }
}
