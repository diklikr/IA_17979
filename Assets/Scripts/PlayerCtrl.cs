using UnityEngine;

using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    [SerializeField] Rifle rifle;

    void Awake()
    {
        if(rifle == null) rifle = GetComponent<Rifle>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0))
            Shoot();
    }

    public void Shoot()
    {
        rifle.Shoot(transform);
    }
}
