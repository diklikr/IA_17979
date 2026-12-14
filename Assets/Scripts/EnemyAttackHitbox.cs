using UnityEngine;

public class EnemyAttackHitbox : MonoBehaviour
{
    [SerializeField, Min(0.01f)] float damage = 15f;
    [SerializeField, Min(0.1f)] float attackRange = 1.5f;
    [SerializeField, Min(0.01f)] float activeTime = 0.25f;
    [SerializeField, Min(0.01f)] float cooldown = 1f;

    Hp targetHealth;
    Transform attacker;
    float endsAt;
    float nextAttackAt;
    bool active;
    bool hit;

    public float AttackRange => attackRange;

    public void Initialize(Transform player, Transform enemy)
    {
        targetHealth = player != null ? player.GetComponentInParent<Hp>() : null;
        attacker = enemy;
        if (targetHealth == null)
            Debug.LogError("El jugador necesita un componente Hp.", this);
        if (attacker == null)
            Debug.LogError("No se asignó el Transform del enemigo.", this);
    }

    public void TryAttack()
    {
        if (active || Time.time < nextAttackAt || targetHealth == null || attacker == null) return;

        hit = false;
        active = true;
        endsAt = Time.time + activeTime;
        nextAttackAt = Time.time + Mathf.Max(cooldown, activeTime);
    }

    void Update()
    {
        if (!active) return;

        if (Time.time >= endsAt)
        {
            StopAttack();
            return;
        }

        if (hit || targetHealth == null || attacker == null) return;
        if (Vector3.Distance(attacker.position, targetHealth.transform.position) > attackRange) return;

        hit = true;
        targetHealth.TakeDamage(damage);
    }

    public void StopAttack()
    {
        active = false;
    }

    void OnDrawGizmosSelected()
    {
        if (!active || attacker == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attacker.position, attackRange);
    }
}