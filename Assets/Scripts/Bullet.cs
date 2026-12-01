using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField, Min(0.01f)] float speed = 25f;
    [SerializeField, Min(0.01f)] float lifetime = 3f;

    Transform owner;
    Vector3 direction;
    float damage;
    public void Initialize(Transform shooter, Vector3 shotDirection, float shotDamage)
    {
        owner = shooter;
        direction = shotDirection.normalized;
        damage = shotDamage;

        Destroy(gameObject, lifetime);
    }

    void FixedUpdate()
    {
        float distance = speed * Time.fixedDeltaTime;

        RaycastHit[] hits = Physics.RaycastAll(
            transform.position,
            direction,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (owner != null &&
                (hit.transform == owner || hit.transform.IsChildOf(owner)))
            {
                continue;
            }

            Hp health = hit.collider.GetComponentInParent<Hp>();

            if (health != null)
                health.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        transform.position += direction * distance;
    }
}
