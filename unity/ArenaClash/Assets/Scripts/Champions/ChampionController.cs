using System;
using ArenaClash.Abilities;
using ArenaClash.Core;
using UnityEngine;

namespace ArenaClash.Champions
{
    [RequireComponent(typeof(CharacterController), typeof(Health))]
    public class ChampionController : MonoBehaviour
    {
        [SerializeField] private ChampionData data;
        [SerializeField] private LayerMask enemyMask = ~0;

        private CharacterController cc;
        private Health health;
        private readonly float[] cooldownEnds = new float[5]; // 0 = Basis, 1-4 = Fähigkeiten
        private float basicEnd;
        private Vector2 moveInput;
        private Vector3 dashVelocity;
        private float dashEnd;

        public ChampionData Data => data;

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            health = GetComponent<Health>();
        }

        private void Start()
        {
            if (data != null) health.SetMax(data.maxHealth);
        }

        public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);

        private void Update()
        {
            if (health.IsDead || data == null) return;

            Vector3 velocity = new Vector3(moveInput.x, 0f, moveInput.y) * data.moveSpeed;
            if (Time.time < dashEnd) velocity = dashVelocity;
            velocity.y = -2f; // einfache Bodenhaftung
            cc.Move(velocity * Time.deltaTime);

            if (moveInput.sqrMagnitude > 0.01f && Time.time >= dashEnd)
            {
                var look = new Vector3(moveInput.x, 0f, moveInput.y);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 15f * Time.deltaTime);
            }

            TryAutoAttack();
        }

        private void TryAutoAttack()
        {
            if (Time.time < basicEnd || data.basicAttack == null) return;
            var target = FindNearestEnemy(data.attackRange);
            if (target == null) return;
            basicEnd = Time.time + data.attackCooldown;
            Execute(data.basicAttack, (target.position - transform.position).normalized);
        }

        /// <summary>slot 0..3 = Fähigkeit 1..4 (Slot 3 = Ultimate)</summary>
        public bool TryCast(int slot)
        {
            if (health.IsDead || data == null || slot < 0 || slot >= data.abilities.Length) return false;
            var ability = data.abilities[slot];
            if (ability == null || Time.time < cooldownEnds[slot]) return false;

            cooldownEnds[slot] = Time.time + ability.cooldown;
            var target = FindNearestEnemy(ability.range);
            Vector3 dir = target != null
                ? (target.position - transform.position).normalized
                : transform.forward;
            dir.y = 0f;
            Execute(ability, dir);
            return true;
        }

        public float CooldownRemaining(int slot) => Mathf.Max(0f, cooldownEnds[slot] - Time.time);

        private void Execute(AbilityData ability, Vector3 dir)
        {
            switch (ability.kind)
            {
                case AbilityKind.Projectile:
                    if (ability.projectilePrefab == null) return;
                    var go = Instantiate(ability.projectilePrefab, transform.position + Vector3.up + dir, Quaternion.LookRotation(dir));
                    go.GetComponent<Projectile>().Launch(dir, ability.projectileSpeed, ability.damage, ability.range, gameObject);
                    break;

                case AbilityKind.AreaAroundSelf:
                    foreach (var hit in Physics.OverlapSphere(transform.position, ability.range, enemyMask))
                    {
                        if (hit.gameObject == gameObject) continue;
                        if (hit.TryGetComponent<Health>(out var h)) h.TakeDamage(ability.damage);
                    }
                    break;

                case AbilityKind.Dash:
                    const float dashTime = 0.2f;
                    dashVelocity = dir * (ability.range / dashTime);
                    dashEnd = Time.time + dashTime;
                    break;
            }
        }

        private Transform FindNearestEnemy(float range)
        {
            Transform best = null;
            float bestDist = float.MaxValue;
            foreach (var hit in Physics.OverlapSphere(transform.position, range, enemyMask))
            {
                if (hit.gameObject == gameObject || !hit.TryGetComponent<Health>(out var h) || h.IsDead) continue;
                float d = (hit.transform.position - transform.position).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = hit.transform; }
            }
            return best;
        }
    }
}
