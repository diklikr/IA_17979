using UnityEngine;

public class Rifle : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] Transform muzzle;
    [SerializeField, Min(0.01f)] float fireInterval = 0.3f;
    [SerializeField, Min(0.01f)] float damage = 20f;

    float nextShotTime;

    public void Shoot(Transform owner)
    {
        if (!isActiveAndEnabled || Time.time < nextShotTime) return;

        if (bulletPrefab == null || muzzle == null)
        {
            Debug.LogError("Assign the bullet prefab and muzzle.", this);
            return;
        }

        Bullet bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        bullet.Initialize(owner, muzzle.forward, damage);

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