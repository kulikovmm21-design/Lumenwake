using UnityEngine;
using UnityEngine.InputSystem;
namespace Lumenwake {
 public class PlayerController : MonoBehaviour {
  public CharacterStats Stats {get;private set;} public Health Health {get;private set;} public ExperienceSystem Experience {get;private set;}
  public Vector3 Heading {get;private set;}=Vector3.forward; public float AbilityReadyAt {get;private set;}
  CharacterController controller; Transform model; Animator animator; InputAction move, ability; float dashUntil;
  public void Initialize(CharacterDefinition hero){
   Stats=new CharacterStats(hero); Health=gameObject.AddComponent<Health>(); Health.ResetHealth(hero.health); Health.armor=hero.armor;
   Health.Died+=()=>GameManager.I.Finish(false); Health.Damaged+=amount=>{Health.invulnerableUntil=Time.time+.45f; GameManager.I.Audio.Cue(110,.1f); Camera.main.GetComponent<FollowCamera>().Shake(.18f);};
   Experience=gameObject.AddComponent<ExperienceSystem>(); controller=gameObject.AddComponent<CharacterController>(); controller.height=1.6f;controller.radius=.42f;controller.center=new Vector3(0,.8f,0);controller.stepOffset=.4f;
   model=Instantiate(hero.model,transform).transform; animator=model.GetComponent<Animator>();
   move=new InputAction("Move",InputActionType.Value);move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
   move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow").With("Down","<Keyboard>/downArrow").With("Left","<Keyboard>/leftArrow").With("Right","<Keyboard>/rightArrow");move.AddBinding("<Gamepad>/leftStick");
   ability=new InputAction("Ability",InputActionType.Button,"<Keyboard>/space");ability.AddBinding("<Gamepad>/buttonSouth");move.Enable();ability.Enable(); gameObject.AddComponent<WeaponSystem>().Initialize(this);
  }
  void Update(){if(!GameManager.I.IsPlaying)return;
   Vector2 input=move.ReadValue<Vector2>(); Vector3 direction=Vector3.ClampMagnitude(new Vector3(input.x,0,input.y),1);
   if(direction.sqrMagnitude>.01f)Heading=direction.normalized;
   if(ability.WasPressedThisFrame())UseAbility();
   Vector3 velocity=Time.time<dashUntil?Heading*22:direction*Stats.Speed;
   controller.Move((velocity+Vector3.down*8)*Time.deltaTime);
   Vector3 p=transform.position; Vector2 flat=Vector2.ClampMagnitude(new Vector2(p.x,p.z),WorldBuilder.Radius-1);transform.position=new Vector3(flat.x,p.y,flat.y);
   model.rotation=Quaternion.Slerp(model.rotation,Quaternion.LookRotation(Heading),Time.deltaTime*14);
   if(animator)animator.SetFloat("Speed",direction.magnitude);
   Health.Heal(Stats.regen*Time.deltaTime);
  }
  public bool UseAbility(){if(!GameManager.I.IsPlaying||Time.time<AbilityReadyAt)return false; AbilityReadyAt=Time.time+Stats.Cooldown;
   var combat=GameManager.I.Combat;
   switch(Stats.Definition.kind){
    case HeroKind.Orin: Health.invulnerableUntil=Time.time+2;combat.Blast(transform.position,5*Stats.area,Stats.Damage*2.7f,0,Stats.Definition.color);break;
    case HeroKind.Vela: combat.Blast(transform.position,8*Stats.area,Stats.Damage*2.4f,4,Stats.Definition.color);break;
    case HeroKind.Kest: dashUntil=Time.time+.24f;Health.invulnerableUntil=Time.time+.5f;combat.Ring(transform.position,2,Stats.Definition.color,.4f);break;
   }
   GameManager.I.Audio.Cue(420,.18f); return true;
  }
  void OnDestroy(){move?.Dispose();ability?.Dispose();}
 }
}
