using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Lumenwake {
 public enum RunState { Menu, Selection, Playing, Upgrade, Paused, End }
 public class GameManager : MonoBehaviour {
  public static GameManager I {get; private set;}
  public RunState State {get; private set;}
  public CharacterDefinition[] Heroes {get; private set;}
  public PlayerController Player {get; private set;}
  public EnemySpawner Spawner {get; private set;}
  public CombatSystem Combat {get; private set;}
  public UpgradeSystem Upgrades {get; private set;}
  public UIManager UI {get; private set;}
  public AudioManager Audio {get; private set;}
  public float Elapsed {get; private set;}
  public int Kills {get; private set;}
  public int Selected {get; private set;}
  public bool Won {get; private set;}
  public const float BossTime=300f;
  public bool IsPlaying => State==RunState.Playing;
  void Awake(){I=this; Time.timeScale=1; Application.targetFrameRate=60; Heroes=Resources.LoadAll<CharacterDefinition>("Characters"); Array.Sort(Heroes,(a,b)=>a.kind.CompareTo(b.kind));}
  void Start(){
   WorldBuilder.Build(); Audio=gameObject.AddComponent<AudioManager>(); Combat=gameObject.AddComponent<CombatSystem>();
   Spawner=gameObject.AddComponent<EnemySpawner>(); Upgrades=gameObject.AddComponent<UpgradeSystem>(); UI=gameObject.AddComponent<UIManager>();
   UI.Initialize(); SetState(RunState.Menu); gameObject.AddComponent<SmokeHarness>();
  }
  void Update(){
   bool pause=(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame)||(Gamepad.current!=null&&Gamepad.current.startButton.wasPressedThisFrame);
   if(pause){if(State==RunState.Playing)SetState(RunState.Paused); else if(State==RunState.Paused)SetState(RunState.Playing);}
   if(IsPlaying)Elapsed+=Time.deltaTime;
  }
  public void Select(int index){Selected=Mathf.Clamp(index,0,2); UI.RefreshSelection();}
  public void StartRun(){
   Time.timeScale=1; if(Player){Player.gameObject.SetActive(false);Destroy(Player.gameObject);} Combat.Clear(); Spawner.Clear(); Upgrades.ResetRun(); Elapsed=0; Kills=0; Won=false;
   var go=new GameObject("Player"); go.transform.position=new Vector3(0,.1f,-4); Player=go.AddComponent<PlayerController>(); Player.Initialize(Heroes[Selected]);
   Camera.main.GetComponent<FollowCamera>().target=Player.transform; Spawner.Begin(); SetState(RunState.Playing);
  }
  public void SetState(RunState value){State=value; Time.timeScale=value==RunState.Playing||value==RunState.Menu||value==RunState.Selection?1:0; UI.Show(value);}
  public void Menu(){Time.timeScale=1; if(Player)Destroy(Player.gameObject); Player=null; Combat.Clear(); Spawner.Clear(); SetState(RunState.Menu);}
  public void Kill(bool boss){Kills++; if(boss)Finish(true);}
  public void Finish(bool victory){if(State==RunState.End)return; Won=victory; SetState(RunState.End); Audio.Cue(victory?700:110,.45f);}
  public void Quit(){Application.Quit();
#if UNITY_EDITOR
   UnityEditor.EditorApplication.isPlaying=false;
#endif
  }
  void OnDestroy(){Time.timeScale=1;if(I==this)I=null;}
 }
}
