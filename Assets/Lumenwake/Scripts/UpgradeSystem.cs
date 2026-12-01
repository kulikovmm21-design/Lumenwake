using System.Collections.Generic;
using UnityEngine;
namespace Lumenwake {
 public class UpgradeSystem : MonoBehaviour {
  public readonly Dictionary<UpgradeKind,int> Ranks=new Dictionary<UpgradeKind,int>();
  public UpgradeDefinition[] Choices {get;private set;}
  UpgradeDefinition[] all;
  void Awake(){all=Resources.LoadAll<UpgradeDefinition>("Upgrades");}
  public void ResetRun(){Ranks.Clear();Choices=null;}
  public void Offer(){var available=new List<UpgradeDefinition>(); foreach(var u in all)if(Rank(u.kind)<u.maxRank)available.Add(u);
   if(available.Count==0){GameManager.I.Player.Health.Heal(25);GameManager.I.Player.Experience.CheckLevel();return;}
   int count=Mathf.Min(3,available.Count);Choices=new UpgradeDefinition[count]; for(int i=0;i<count;i++){int j=Random.Range(0,available.Count);Choices[i]=available[j];available.RemoveAt(j);}GameManager.I.SetState(RunState.Upgrade);GameManager.I.Audio.Cue(880,.2f);
  }
  public int Rank(UpgradeKind kind)=>Ranks.TryGetValue(kind,out int value)?value:0;
  public void Choose(int index){if(GameManager.I.State!=RunState.Upgrade||index<0||index>=Choices.Length)return; Apply(Choices[index]); Choices=null;GameManager.I.SetState(RunState.Playing);GameManager.I.Player.Experience.CheckLevel();}
  public void Apply(UpgradeDefinition upgrade){if(Rank(upgrade.kind)>=upgrade.maxRank)return;Ranks[upgrade.kind]=Rank(upgrade.kind)+1;var p=GameManager.I.Player;var s=p.Stats;
   switch(upgrade.kind){
    case UpgradeKind.Might:s.damage+=.2f;break;case UpgradeKind.Tempo:s.attackSpeed+=.15f;break;case UpgradeKind.Vitality:p.Health.IncreaseMax(25);break;
    case UpgradeKind.Stride:s.speed+=.1f;break;case UpgradeKind.Magnet:s.pickup+=1.2f;break;case UpgradeKind.Reach:s.area+=.15f;break;
    case UpgradeKind.Precision:s.crit=Mathf.Min(.85f,s.crit+.08f);break;case UpgradeKind.Renewal:s.regen+=.6f;break;
    case UpgradeKind.Echo:s.extraShots++;if(s.Definition.kind==HeroKind.Orin)s.damage+=.12f;break;
    case UpgradeKind.Aftershock:s.shock++;break;case UpgradeKind.Satellites:s.satellites++;break;case UpgradeKind.Focus:s.cooldown-=.1f;break;
   }
  }
 }
}
