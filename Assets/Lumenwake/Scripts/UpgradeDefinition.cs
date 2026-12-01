using UnityEngine;
namespace Lumenwake {
 public enum UpgradeKind { Might, Tempo, Vitality, Stride, Magnet, Reach, Precision, Renewal, Echo, Aftershock, Satellites, Focus }
 [CreateAssetMenu(menuName="Lumenwake/Upgrade")]
 public class UpgradeDefinition : ScriptableObject { public UpgradeKind kind; public string title; [TextArea] public string description; public int maxRank=5; public Color color; }
}
