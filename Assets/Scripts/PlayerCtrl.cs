using UnityEngine;

using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    Rifle rifle;

    void Awake()
    {
        rifle = GetComponent<Rifle>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
            Shoot();
    }

    public void Shoot()
    {
        rifle.Shoot(transform.forward);
    }
}
