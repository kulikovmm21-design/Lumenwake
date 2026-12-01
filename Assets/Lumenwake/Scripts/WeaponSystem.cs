using UnityEngine;
namespace Lumenwake {
 public class WeaponSystem : MonoBehaviour {
  PlayerController player; float nextAttack,nextShock,nextOrbit; Transform[] orbs=new Transform[3];
  public void Initialize(PlayerController owner){player=owner;}
  void Update(){if(!player||!GameManager.I.IsPlaying)return;var s=player.Stats;var combat=GameManager.I.Combat;
   if(Time.time>=nextAttack){var enemy=GameManager.I.Spawner.Nearest(transform.position,s.Range); if(enemy){nextAttack=Time.time+s.Interval;float damage=s.Damage*(Random.value<s.crit?2:1);
    if(s.Definition.kind==HeroKind.Orin)combat.Blast(transform.position,s.Range,damage,0,s.Definition.color);
    else{Vector3 dir=(enemy.transform.position-transform.position);dir.y=0;dir.Normalize();int count=1+s.extraShots;for(int i=0;i<count;i++){Vector3 aim=Quaternion.Euler(0,(i-(count-1)*.5f)*9,0)*dir; combat.Fire(transform.position+Vector3.up*.8f,aim,s.Definition.kind==HeroKind.Kest?22:14,damage,false,s.Definition.kind==HeroKind.Vela?1.8f*s.area:0,s.Definition.kind==HeroKind.Kest?2:1,s.Definition.color);}}
    GameManager.I.Audio.Cue(s.Definition.kind==HeroKind.Orin?150:540,.045f,.06f);
   }}
   if(s.shock>0&&Time.time>=nextShock){nextShock=Time.time+4;combat.Blast(transform.position,(3+s.shock)*s.area,s.Damage*.65f*s.shock,0,new Color(1,.75f,.3f));}
   for(int i=0;i<orbs.Length;i++){bool active=i<s.satellites;if(!orbs[i]&&active){orbs[i]=WorldBuilder.Part("Satellite",transform,PrimitiveType.Sphere,Vector3.zero,Vector3.one*.32f,WorldBuilder.Gold).transform;}if(!orbs[i])continue;orbs[i].gameObject.SetActive(active);if(active){float a=Time.time*2.7f+i*Mathf.PI*2/Mathf.Max(1,s.satellites);orbs[i].position=transform.position+new Vector3(Mathf.Cos(a)*2.5f*s.area,.8f,Mathf.Sin(a)*2.5f*s.area);}}
   if(s.satellites>0&&Time.time>=nextOrbit){nextOrbit=Time.time+.25f;for(int i=0;i<Mathf.Min(s.satellites,3);i++)combat.DamageArea(orbs[i].position, .65f,s.Damage*.4f,0);}
  }
 }
}
