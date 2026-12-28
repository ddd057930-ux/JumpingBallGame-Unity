using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum State
    {
        Patrol,
        Chase,
        Attack
    }

    public State currentState = State.Patrol;

    [Header("Patrol")]
    public Transform[] waypoints;
    public float fallbackMoveSpeed = 3.5f;
    private int currentWaypoint = 0;
    private NavMeshAgent agent;

    [Header("Chase")]
    public float chaseRange = 10f;
    private Transform player;

    [Header("Attack")]
    public float attackRange = 2.2f;
    public int damage = 15;
    public float attackCooldown = 1.2f;
    public bool shootPooledOrbs = false;
    private float lastAttackTime = -10f;

    private bool UseNavMesh => agent != null && agent.enabled && agent.isOnNavMesh;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        currentState = State.Patrol;
        if (UseNavMesh && waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            agent.SetDestination(waypoints[0].position);
        }
    }

    private void Update()
    {
        if (player == null)
        {
            GameObject pObj = GameObject.FindGameObjectWithTag("Player");
            if (pObj != null) player = pObj.transform;
            else return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                if (distance <= chaseRange)
                    currentState = State.Chase;
                break;

            case State.Chase:
                Chase();
                if (distance > chaseRange * 1.2f)
                    currentState = State.Patrol;
                else if (distance <= attackRange)
                    currentState = State.Attack;
                break;

            case State.Attack:
                Attack();
                if (distance > attackRange * 1.15f)
                    currentState = State.Chase;
                break;
        }
    }

    private void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Transform wp = waypoints[currentWaypoint];
        if (wp == null) return;

        if (UseNavMesh)
        {
            agent.isStopped = false;
            if (!agent.pathPending && agent.remainingDistance <= Mathf.Max(0.4f, agent.stoppingDistance))
            {
                currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
                agent.SetDestination(waypoints[currentWaypoint].position);
            }
        }
        else
        {
            MoveDirectlyTowards(wp.position);
            if (Vector3.Distance(transform.position, wp.position) < 0.45f)
            {
                currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
            }
        }
    }

    private void Chase()
    {
        if (UseNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            MoveDirectlyTowards(player.position);
        }

        if (shootPooledOrbs && BulletPool.Instance != null && Time.time >= lastAttackTime + attackCooldown * 1.6f)
        {
            GameObject orb = BulletPool.Instance.GetBullet();
            PooledProjectile proj = orb.GetComponent<PooledProjectile>();
            if (proj != null)
            {
                Vector3 dir = (player.position - transform.position).normalized;
                proj.Launch(transform.position + dir * 0.8f + Vector3.up * 0.3f, dir, damage / 2);
                lastAttackTime = Time.time;
            }
        }
    }

    private void Attack()
    {
        if (UseNavMesh) agent.isStopped = true;

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            // Проверка прямой видимости (Raycast), чтобы не атаковать сквозь стены
            Vector3 origin = transform.position + Vector3.up * 0.4f;
            Vector3 targetPos = player.position + Vector3.up * 0.2f;
            Vector3 dir = (targetPos - origin).normalized;
            float dist = Vector3.Distance(origin, targetPos);

            if (!Physics.Raycast(origin, dir, out RaycastHit hit, dist) || hit.collider.CompareTag("Player"))
            {
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
                lastAttackTime = Time.time;
            }
        }

        Vector3 lookTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(lookTarget);
    }

    private void MoveDirectlyTowards(Vector3 targetPos)
    {
        Vector3 flatTarget = new Vector3(targetPos.x, transform.position.y, targetPos.z);
        transform.position = Vector3.MoveTowards(transform.position, flatTarget, fallbackMoveSpeed * Time.deltaTime);
        if ((flatTarget - transform.position).sqrMagnitude > 0.001f)
        {
            transform.LookAt(flatTarget);
        }
    }
}
