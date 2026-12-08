using UnityEngine;

public class Rifle : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] Transform muzzle;
    [SerializeField, Min(0.01f)] float fireInterval = 0.3f;
    [SerializeField, Min(0.01f)] float damage = 20f;

    float nextShotTime;

    public void Shoot(Vector3 direction)
    {
        if (!isActiveAndEnabled || Time.time < nextShotTime) return;

        if (bulletPrefab == null)
        {
            return;
        }

        if (direction.sqrMagnitude < 0.0001f) return;

        Vector3 position = muzzle != null ? muzzle.position : transform.position;

        Bullet bullet = Instantiate(
            bulletPrefab,
            position,
            Quaternion.LookRotation(direction)
        );

        bullet.Initialize(transform, direction, damage);
        nextShotTime = Time.time + fireInterval;
    }
    private void OnDrawGizmos()
    {
        if (muzzle != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(muzzle.position, muzzle.position + muzzle.forward);
        }
    }
}