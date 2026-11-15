using ArenaClash.Abilities;
using UnityEngine;

namespace ArenaClash.Champions
{
    public enum ChampionRole { Tank, Fighter, Mage, Marksman, Assassin, Support }

    [CreateAssetMenu(menuName = "ArenaClash/Champion", fileName = "NewChampion")]
    public class ChampionData : ScriptableObject
    {
        public string displayName = "Champion";
        public ChampionRole role = ChampionRole.Fighter;
        public float maxHealth = 600f;
        public float moveSpeed = 5f;
        public float attackDamage = 20f;
        public float attackRange = 6f;
        public float attackCooldown = 0.8f;

        [Tooltip("0 = Basisangriff, 1-3 = Fähigkeiten, 4 = Ultimate")]
        public AbilityData basicAttack;
        public AbilityData[] abilities = new AbilityData[4];
    }
}
