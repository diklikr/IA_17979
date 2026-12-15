using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Hp))]
public class EnemyTacticalAgent : MonoBehaviour
{
    [Header("Referencias")]
    public TTactics tactics;
    public EnemyAttackHitbox attackHitbox;

    [Header("Riesgo y movimiento")]
    [Min(0.1f)] public float detectionRange = 10f;
    [Min(0.1f)] public float attackRange = 2f;
    [Min(0.1f)] public float formationRadius = 1.4f;
    [Min(0.1f)] public float retreatDistance = 5f;
    [Min(0f)] public float eyeHeight = 1f;
    public LayerMask obstacleLayers = Physics.DefaultRaycastLayers;

    static readonly List<EnemyTacticalAgent> agents = new List<EnemyTacticalAgent>();
    static readonly Dictionary<Transform, EnemyTacticalAgent> reservations =
        new Dictionary<Transform, EnemyTacticalAgent>();

    NavMeshAgent agent;
    Hp hp;
    Transform player;
    Transform playerRoot;
    Transform cover;
    float nextCoverSearch;
    bool warnedOffMesh;
    bool fleeing;
    float speedBeforeFlee;
    float recoveryStartedAt = -1f;
    bool warnedNoCover;

    public float Health01 => Mathf.Clamp01(hp.CurrentHealth / hp.MaxHealth);
    public float DistanceToPlayer => Vector3.Distance(transform.position, player.position);
    public bool PlayerInRange => DistanceToPlayer <= detectionRange;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        hp = GetComponent<Hp>();
        var tactics = FindFirstObjectByType<TTactics>();
    }

    void OnEnable()
    {
        if (!agents.Contains(this)) agents.Add(this);
    }

    void OnDisable()
    {
        agents.Remove(this);
        ReleaseCover();
        SetFleeing(false);
        if (attackHitbox != null) attackHitbox.StopAttack();
        if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
    }

    public bool Initialize(Transform target)
    {
        if (target == null)
        {
            Debug.LogError("Enemy has no Player assigned.", this);
            return false;
        }
        Debug.Log($"Enemy target: {target.name}, root: {target.root.name}, scene: {target.gameObject.scene.name}", target);
        Hp playerHp = target.GetComponentInParent<Hp>();
        if (playerHp == null)
        {
            Debug.LogError("Player needs an Hp component.", target);
            return false;
        }

        if (tactics == null || !tactics.gameObject.scene.IsValid())
        {
            Debug.LogError("Enemy needs the Level's Coberturas object.", this);
            return false;
        }

        if (attackHitbox == null)
            attackHitbox = GetComponentInChildren<EnemyAttackHitbox>();

        player = target;
        playerRoot = playerHp.transform;
        attackHitbox.Initialize(player, transform);
        return true;
    }

    public float EvaluateRisk()
    {
        float lowHealth = 1f - Health01;
        float proximity = 1f - Mathf.Clamp01(DistanceToPlayer / Mathf.Max(0.1f, detectionRange));
        float exposed = IsCovered(transform.position) ? 0f : 1f;
        return Mathf.Clamp01(lowHealth * 0.55f + proximity * 0.25f + exposed * 0.2f);
    }

    bool IsCovered(Vector3 position)
    {
        Vector3 origin = position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * eyeHeight;
        Vector3 delta = target - origin;
        if (delta.sqrMagnitude < 0.0001f) return false;

        RaycastHit[] hits = Physics.RaycastAll(origin, delta.normalized, delta.magnitude,
            obstacleLayers, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            Transform t = hit.transform;
            if (t == transform || t.IsChildOf(transform) ||
                t == playerRoot || t.IsChildOf(playerRoot) ||
                t.GetComponentInParent<EnemyTacticalAgent>() != null)
                continue;
            return true;
        }
        return false;
    }

    bool ReadyToMove()
    {
        bool ready = agent != null && agent.enabled && agent.isOnNavMesh;
        if (!ready && !warnedOffMesh)
        {
            warnedOffMesh = true;
        }
        if (ready) warnedOffMesh = false;
        return ready;
    }

    bool TryGetReachable(Vector3 target, out Vector3 destination)
    {
        destination = target;
        if (!NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, agent.areaMask))
            return false;
        NavMeshPath path = new NavMeshPath();
        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
            return false;
        destination = hit.position;
        return true;
    }

    void SetDestination(Vector3 destination)
    {
        agent.isStopped = false;
        if (!agent.SetDestination(destination))
            Debug.LogWarning("No se pudo establecer el destino del enemigo.", this);
    }

    void SetFleeing(bool value)
    {
        if (fleeing == value) return;
        if (value)
        {
            speedBeforeFlee = agent.speed;
            agent.speed = speedBeforeFlee * 2f;
        }
        else if (agent != null)
        {
            agent.speed = speedBeforeFlee;
        }
        fleeing = value;
        nextCoverSearch = 0f;
        recoveryStartedAt = -1f;
        warnedNoCover = false;
    }

    public void TakeCover(bool emergencyFlee = false)
    {
        attackHitbox.StopAttack();
        if (!emergencyFlee) SetFleeing(false);
        if (!ReadyToMove()) return;
        SetFleeing(emergencyFlee);

        if (recoveryStartedAt < 0f && Time.time >= nextCoverSearch)
        {
            nextCoverSearch = Time.time + 0.75f;
            SelectCover(emergencyFlee);
        }

        if (cover != null && TryGetReachable(cover.position, out Vector3 destination))
        {
            warnedNoCover = false;
            Vector3 offset = transform.position - destination;
            offset.y = 0f;
            if (offset.magnitude > agent.stoppingDistance + 0.15f)
            {
                recoveryStartedAt = -1f;
                SetDestination(destination);
            }
            else
            {
                agent.ResetPath();
                if (emergencyFlee)
                {
                    if (recoveryStartedAt < 0f) recoveryStartedAt = Time.time;
                    if (Time.time - recoveryStartedAt >= 5f)
                    {
                        hp.HpRestart();
                        ReleaseCover();
                        SetFleeing(false);
                    }
                }
            }
            return;
        }

        recoveryStartedAt = -1f;
        ReleaseCover();
        if (emergencyFlee && !warnedNoCover)
        {
            Debug.LogWarning("No hay cobertura accesible y disponible dentro de retreatDistance.", this);
            warnedNoCover = true;
        }
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.001f) away = -transform.forward;
        if (TryGetReachable(transform.position + away.normalized * retreatDistance, out Vector3 retreat))
            SetDestination(retreat);
        else
            agent.ResetPath();
    }

    void SelectCover(bool emergencyFlee)
    {
        Transform best = null;
        float bestScore = float.NegativeInfinity;
        if (tactics.points != null)
        {
            foreach (Transform point in tactics.points)
            {
                if (point == null) continue;
                if (reservations.TryGetValue(point, out EnemyTacticalAgent owner) &&
                    owner != null && owner != this)
                    continue;
                if (!TryGetReachable(point.position, out Vector3 reachable) || !IsCovered(reachable))
                    continue;

                float travel = Vector3.Distance(transform.position, reachable);
                if (emergencyFlee && travel > retreatDistance) continue;

                float distanceFromPlayer = Vector3.Distance(reachable, player.position);
                float score = emergencyFlee ? -travel : distanceFromPlayer - travel * 0.5f;
                if (score > bestScore)
                {
                    best = point;
                    bestScore = score;
                }
            }
        }

        if (best == cover) return;
        ReleaseCover();
        if (best != null)
        {
            cover = best;
            reservations[cover] = this;
        }
    }

    void ReleaseCover()
    {
        if (!ReferenceEquals(cover, null) && reservations.TryGetValue(cover, out EnemyTacticalAgent owner) &&
            owner == this)
            reservations.Remove(cover);
        cover = null;
    }

    public void AttackPlayer()
    {
        SetFleeing(false);
        ReleaseCover();
        if (!ReadyToMove())
        {
            if (attackHitbox != null) attackHitbox.StopAttack();
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(toPlayer);

        if (DistanceToPlayer <= attackHitbox.AttackRange && !IsCovered(transform.position))
        {
            agent.ResetPath();
            attackHitbox.TryAttack();
            return;
        }

        attackHitbox.StopAttack();
        int index = 0;
        int count = 0;
        foreach (EnemyTacticalAgent other in agents)
        {
            if (other == null || other.player != player) continue;
            count++;
            if (other.GetInstanceID() < GetInstanceID()) index++;
        }
        float angle = 2f * Mathf.PI * index / Mathf.Max(1, count);
        float radius = Mathf.Min(formationRadius, attackHitbox.AttackRange * 0.8f);
        Vector3 formation = player.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
        if (TryGetReachable(formation, out Vector3 destination))
            SetDestination(destination);
        else
            agent.ResetPath();
    }

    public void Idle()
    {
        SetFleeing(false);
        ReleaseCover();
        if (attackHitbox != null) attackHitbox.StopAttack();
        if (ReadyToMove()) agent.ResetPath();
    }
}