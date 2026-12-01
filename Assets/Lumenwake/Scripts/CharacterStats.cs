using UnityEngine;
namespace Lumenwake {
 public class CharacterStats {
  public CharacterDefinition Definition {get; private set;}
  public float damage=1, attackSpeed=1, speed=1, area=1, pickup=2.8f, crit, regen, cooldown=1;
  public int extraShots, satellites, shock;
  public CharacterStats(CharacterDefinition definition) {Definition=definition; crit=definition.crit;}
  public float Damage => Definition.damage*damage;
  public float Speed => Definition.speed*speed;
  public float Interval => Definition.interval/attackSpeed;
  public float Range => Definition.range*area;
  public float Cooldown => Definition.cooldown*Mathf.Max(.35f,cooldown);
 }
}
