using ArenaClash.Core;
using UnityEngine;

namespace ArenaClash.Abilities
{
    [RequireComponent(typeof(Rigidbody))]
    public class Projectile : MonoBehaviour
    {
        private float damage;
        private GameObject owner;

        public void Launch(Vector3 direction, float speed, float damage, float range, GameObject owner)
        {
            this.damage = damage;
            this.owner = owner;
            var rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.linearVelocity = direction.normalized * speed;
            Destroy(gameObject, range / Mathf.Max(0.01f, speed));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == owner) return;
            if (other.TryGetComponent<Health>(out var health))
            {
                health.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
