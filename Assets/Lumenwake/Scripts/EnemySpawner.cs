using System.Collections.Generic;
using UnityEngine;
namespace Lumenwake {
 public class EnemySpawner : MonoBehaviour {
  public readonly List<EnemyAI> Active=new List<EnemyAI>(); readonly List<EnemyAI>[] pools={new List<EnemyAI>(),new List<EnemyAI>(),new List<EnemyAI>(),new List<EnemyAI>()};
  GameObject[] prefabs; float next; bool bossSpawned; public EnemyAI Boss {get;private set;}
  void Awake(){prefabs=new GameObject[4];for(int i=0;i<4;i++)prefabs[i]=Resources.Load<GameObject>("Enemies/Enemy"+i);}
  public void Begin(){next=Time.time+.8f;bossSpawned=false;Boss=null;}
  public void Clear(){foreach(var pool in pools)foreach(var e in pool)e.gameObject.SetActive(false);Active.Clear();Boss=null;bossSpawned=false;}
  void Update(){if(!GameManager.I.IsPlaying)return;Active.RemoveAll(e=>!e.Alive);float elapsed=GameManager.I.Elapsed;
   if(!bossSpawned&&elapsed>=GameManager.BossTime){Boss=Spawn(3);bossSpawned=true;GameManager.I.Audio.Cue(70,.7f);}
   if(Time.time<next||Active.Count>=110)return;next=Time.time+Mathf.Max(.22f,1.1f-elapsed*.0027f)*(bossSpawned?2.5f:1);int count=1+Mathf.FloorToInt(elapsed/90);for(int i=0;i<count&&Active.Count<110;i++){int kind=elapsed<20?0:elapsed<45?Random.Range(0,2):Random.Range(0,3);Spawn(kind);}
  }
  public EnemyAI Spawn(int kind,Vector3? at=null){EnemyAI enemy=null;foreach(var e in pools[kind])if(!e.gameObject.activeSelf){enemy=e;break;}
   if(!enemy){if(pools[kind].Count>=110)return null;var obj=Instantiate(prefabs[kind]);obj.name="Enemy_"+kind;enemy=obj.AddComponent<EnemyAI>();pools[kind].Add(enemy);}
   Vector3 player=GameManager.I.Player.transform.position;Vector3 point=Vector3.zero;
   for(int i=0;i<20;i++){float angle=Random.value*Mathf.PI*2;point=player+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*Random.Range(15f,21f);Vector2 flat=Vector2.ClampMagnitude(new Vector2(point.x,point.z),WorldBuilder.Radius-2);point=new Vector3(flat.x,.1f,flat.y);if(Vector3.Distance(point,player)>10&&!Physics.CheckSphere(point+Vector3.up,.9f,1<<8))break;}
   enemy.Spawn(kind,at??point,kind==3?1:1+GameManager.I.Elapsed/240);if(!Active.Contains(enemy))Active.Add(enemy);return enemy;
  }
  public EnemyAI Nearest(Vector3 position,float range){EnemyAI found=null;float best=range*range;foreach(var e in Active){if(!e.Alive)continue;float d=(e.transform.position-position).sqrMagnitude;if(d<best){best=d;found=e;}}return found;}
 }
}
