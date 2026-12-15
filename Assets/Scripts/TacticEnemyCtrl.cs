using Panda;
using UnityEngine;

[RequireComponent(typeof(EnemyTacticalAgent), typeof(Hp))]
public class TacticEnemyCtrl : MonoBehaviour, IEnemy
{
    public Transform player;
    [Min(0.1f)] public float detectionRange = 10f;
    [Range(0f, 1f)] public float riskToCover = 0.55f;
    [Range(0f, 1f)] public float riskToLeaveCover = 0.4f;

    EnemyTacticalAgent tactical;
    bool takingCover;
    bool ready;

    void Start()
    {
        tactical = GetComponent<EnemyTacticalAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        tactical.tactics = FindFirstObjectByType<TTactics>();

        if (player == null || tactical.tactics == null)
        {
            Debug.LogError("Missing tagged Player or Coberturas in the scene.", this);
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
        ready = tactical.Initialize(player);
        if (!ready) enabled = false;
    }

    [Task]
    public bool SaludCritica()
    {
        return ready && isActiveAndEnabled && tactical.isActiveAndEnabled &&
            player != null && tactical.Health01 < 0.5f;
    }

    [Task]
    public void Huir()
    {
        if (!ready || !isActiveAndEnabled || !tactical.isActiveAndEnabled || player == null)
        {
            Panda.Task.current.Fail();
            return;
        }
        takingCover = true;
        tactical.TakeCover(true);
        Panda.Task.current.Succeed();
    }

    [Task]
    public bool JugadorDetectado()
    {
        return ready && isActiveAndEnabled && tactical.isActiveAndEnabled &&
            player != null && tactical.PlayerInRange;
    }

    [Task]
    public bool RiesgoAlto()
    {
        if (!ready || !isActiveAndEnabled || !tactical.isActiveAndEnabled) return false;
        float risk = tactical.EvaluateRisk();
        float leaveThreshold = Mathf.Min(riskToLeaveCover, riskToCover);
        takingCover = takingCover ? risk >= leaveThreshold : risk >= riskToCover;
        return takingCover;
    }

    [Task]
    public void BuscarCobertura()
    {
        if (!ready || !isActiveAndEnabled || !tactical.isActiveAndEnabled) { Panda.Task.current.Fail(); return; }
        tactical.TakeCover();
        Panda.Task.current.Succeed();
    }

    [Task]
    public void AtacarJugador()
    {
        if (!ready || !isActiveAndEnabled || !tactical.isActiveAndEnabled) { Panda.Task.current.Fail(); return; }
        takingCover = false;
        tactical.AttackPlayer();
        Panda.Task.current.Succeed();
    }

    [Task]
    public void EsperarJugador()
    {
        if (!ready || !isActiveAndEnabled || !tactical.isActiveAndEnabled) { Panda.Task.current.Fail(); return; }
        takingCover = false;
        tactical.Idle();
        Panda.Task.current.Succeed();
    }

    public void setHealth(float damage)
    {
        GetComponent<Hp>().TakeDamage(damage);
    }

    void OnDisable()
    {
        ready = false;
        if (tactical != null) tactical.Idle();
    }
}
