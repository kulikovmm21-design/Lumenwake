using UnityEngine;
namespace Lumenwake {
 public enum HeroKind { Orin, Vela, Kest }
 [CreateAssetMenu(menuName="Lumenwake/Character")]
 public class CharacterDefinition : ScriptableObject {
  public HeroKind kind; public string displayName, role, weapon, ability, passive;
  [TextArea] public string story, description;
  public Color color; public float health, speed, damage, interval, range, cooldown, armor, crit;
  public GameObject model; public Sprite portrait;
 }
}
