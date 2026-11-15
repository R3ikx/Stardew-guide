using UnityEngine;

namespace ArenaClash.Abilities
{
    public enum AbilityKind { Projectile, AreaAroundSelf, Dash }

    [CreateAssetMenu(menuName = "ArenaClash/Ability", fileName = "NewAbility")]
    public class AbilityData : ScriptableObject
    {
        public string displayName = "Ability";
        public AbilityKind kind = AbilityKind.Projectile;
        public float cooldown = 5f;
        public float damage = 30f;
        [Tooltip("Reichweite bzw. Radius bzw. Dash-Distanz")]
        public float range = 8f;
        [Tooltip("Nur Projectile: Geschwindigkeit")]
        public float projectileSpeed = 15f;
        public GameObject projectilePrefab;
        public Sprite icon;
    }
}
