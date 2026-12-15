using UnityEngine;

[RequireComponent(typeof(EnemyTacticalAgent), typeof(Hp))]
public class FuzzyEnemyCtrl : MonoBehaviour, IEnemy
{
    public Transform player;
    [Min(0.1f)] public float detectionRange = 10f;

    EnemyTacticalAgent tactical;
    bool takingCover;

    void Start()
    {
        tactical = GetComponent<EnemyTacticalAgent>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject != null ? playerObject.transform : null;
        tactical.tactics = FindFirstObjectByType<TTactics>();

        if (player == null || tactical.tactics == null)
        {
            Debug.LogError("Missing Player or Coberturas in Level.", this);
            enabled = false;
            return;
        }

        Configure();
    }

    void OnEnable()
    {
        if (tactical != null) Configure();
    }

    void Configure()
    {
        tactical.detectionRange = detectionRange;
        if (!tactical.Initialize(player)) enabled = false;
    }

    void Update()
    {
        if (!tactical.isActiveAndEnabled) return;
        if (player == null)
        {
            takingCover = false;
            tactical.Idle();
            return;
        }

        if (tactical.Health01 < 0.5f)
        {
            takingCover = true;
            tactical.TakeCover(true);
            return;
        }

        if (!tactical.PlayerInRange)
        {
            takingCover = false;
            tactical.Idle();
            return;
        }

        float risk = tactical.EvaluateRisk();
        float attack = Mathf.Clamp01((0.7f - risk) / 0.4f);
        float cover = Mathf.Clamp01((risk - 0.3f) / 0.4f);

        if (cover > attack) takingCover = true;
        else if (attack > cover) takingCover = false;

        if (takingCover) tactical.TakeCover();
        else tactical.AttackPlayer();
    }

    public void setHealth(float damage)
    {
        GetComponent<Hp>().TakeDamage(damage);
    }

    void OnDisable()
    {
        if (tactical != null) tactical.Idle();
    }
}