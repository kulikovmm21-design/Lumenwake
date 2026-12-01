using UnityEngine;
namespace Lumenwake {
 public class EnemyAI : MonoBehaviour {
  public int Kind {get;private set;} public int Generation {get;private set;} public Health Health {get;private set;} public bool Alive=>gameObject.activeSelf&&Health.Current>0;
  public float Radius=>Kind==3?1.7f:Kind==1?.7f:.5f;
  public float slowUntil; float speed,damage,nextAttack,chargeAt,chargeEnd,telegraphAt; Vector3 chargeDirection; CharacterController body; Transform visual; Animator animator;
  void Awake(){Health=gameObject.AddComponent<Health>();Health.Died+=Die;body=gameObject.AddComponent<CharacterController>();body.radius=.5f;body.height=1.5f;body.center=Vector3.up*.75f;body.stepOffset=.35f;visual=transform.GetChild(0);animator=visual.GetComponent<Animator>();}
  public void Spawn(int kind,Vector3 position,float scale){Generation++;Kind=kind;body.enabled=false;transform.position=position;body.radius=Radius;body.height=kind==3?3.6f:1.6f;body.center=Vector3.up*body.height*.5f;body.enabled=true;slowUntil=0;chargeAt=Time.time+2;chargeEnd=0;nextAttack=Time.time+1.5f;telegraphAt=0;
   Health.armor=kind==1?.18f:0;Health.ResetHealth((kind==0?22:kind==1?70:kind==2?38:2200)*scale);speed=kind==0?2.45f:kind==1?1.7f:kind==2?2.2f:1.55f;damage=(kind==3?22:kind==1?18:9)*Mathf.Sqrt(scale);gameObject.SetActive(true);
  }
  void Update(){var game=GameManager.I;if(!game.IsPlaying||!game.Player||!Alive)return; Vector3 delta=game.Player.transform.position-transform.position;delta.y=0;float distance=delta.magnitude;Vector3 dir=distance>.01f?delta/distance:Vector3.forward;Vector3 velocity=dir*speed;
   if(Kind==1){
    if(Time.time>chargeAt&&Time.time>chargeEnd){chargeAt=Time.time+5;chargeEnd=Time.time+1.55f;telegraphAt=Time.time+.8f;chargeDirection=dir;game.Combat.Ring(transform.position,1.3f,WorldBuilder.Coral,.8f);}
    if(Time.time<chargeEnd)velocity=Time.time<telegraphAt?Vector3.zero:chargeDirection*9;
   }
   if(Kind==2){velocity=dir*(distance>9?speed:distance<6?-speed:0);if(Time.time>nextAttack){nextAttack=Time.time+2.6f;game.Combat.Fire(transform.position+Vector3.up*.8f,dir,6,damage,true,0,1,WorldBuilder.Coral);}}
   if(Kind==3&&Time.time>nextAttack){bool enraged=Health.Current<Health.Max*.5f;nextAttack=Time.time+(enraged?2.4f:3.4f);int count=enraged?20:14;for(int i=0;i<count;i++){float angle=i*Mathf.PI*2/count+Time.time*.2f;game.Combat.Fire(transform.position+Vector3.up*.8f,new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle)),enraged?6.5f:5,damage,true,0,1,WorldBuilder.Coral);}game.Combat.Hazard(game.Player.transform.position,2.4f,damage*1.3f,1.3f);if(enraged)game.Combat.Hazard(game.Player.transform.position+game.Player.Heading*4,2.1f,damage,1.6f);}
   if(Physics.Raycast(transform.position+Vector3.up*.8f,velocity.normalized,1.3f,1<<8)){Vector3 tangent=Vector3.Cross(Vector3.up,dir);velocity=tangent*speed;}
   Vector3 separation=Vector3.zero; foreach(var other in game.Spawner.Active){if(other==this||!other.Alive)continue;Vector3 away=transform.position-other.transform.position;away.y=0;float sq=away.sqrMagnitude;float min=Radius+other.Radius;if(sq>.001f&&sq<min*min)separation+=away.normalized*(min-Mathf.Sqrt(sq))*3;}
   velocity=velocity*(Time.time<slowUntil?.4f:1)+separation; body.Move((velocity+Vector3.down*8)*Time.deltaTime);
   Vector3 p=transform.position;Vector2 flat=Vector2.ClampMagnitude(new Vector2(p.x,p.z),WorldBuilder.Radius-.7f);transform.position=new Vector3(flat.x,p.y,flat.y);
   visual.rotation=Quaternion.Slerp(visual.rotation,Quaternion.LookRotation(dir),Time.deltaTime*6);if(animator)animator.SetFloat("Speed",velocity.magnitude>.2f?1:0);
   if(distance<Radius+.48f)game.Player.Health.Damage(damage);
  }
  void Die(){GameManager.I.Combat.Ring(transform.position,Radius*1.7f,WorldBuilder.Coral,.25f);GameManager.I.Combat.Drop(transform.position,Kind==3?100:Kind==1?7:Kind==2?5:3,Random.value<.07f);gameObject.SetActive(false);GameManager.I.Kill(Kind==3);}
 }
}
