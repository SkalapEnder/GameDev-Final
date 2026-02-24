using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    [Header("Target")]
    [SerializeField] private Transform target;          // assign or auto-find by tag "Player"

    [Header("Ranges")]
    [SerializeField] private float aggroRange = 12f;    // start chasing
    [SerializeField] private float attackRange = 1.8f;  // start attacking
    [SerializeField] private float stopDistance = 1.4f; // how close to stop when attacking

    [Header("Attack")]
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private float attackDamage = 10f;

    [Header("Movement")]
    [SerializeField] private float chaseSpeed = 2.4f;
    [SerializeField] private float rotateToTargetSpeed = 12f;

    [Header("Animator Params")]
    [SerializeField] private string speedParam = "Speed";     // float
    [SerializeField] private string attackTrigger = "Attack"; // trigger
    [SerializeField] private EnemyHealth health;

    private NavMeshAgent agent;
    private Animator anim;
    private State state = State.Idle;
    private float nextAttackTime;

    void OnEnable()
    {
        if (health != null)
            health.OnDied += HandleDeath;
    }

    void OnDisable()
    {
        if (health != null)
            health.OnDied -= HandleDeath;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        health = GetComponent<EnemyHealth>();

        if (agent != null)
        {
            agent.speed = chaseSpeed;
            agent.stoppingDistance = stopDistance;
            agent.updateRotation = false; // we rotate manually for smoother aiming
        }
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    private void Update()
    {
        if (target == null || agent == null) return;
        if (health.IsDead) return;
        float dist = Vector3.Distance(transform.position, target.position);

        // Decide state
        if (dist <= attackRange) state = State.Attack;
        else if (dist <= aggroRange) state = State.Chase;
        else state = State.Idle;

        // Run state
        switch (state)
        {
            case State.Idle:
                DoIdle();
                break;
            case State.Chase:
                DoChase();
                break;
            case State.Attack:
                Attack();
                break;
        }

        // Animator speed (0 idle, >0 walking)
        if (anim != null)
        {
            float speed01 = agent.velocity.magnitude / Mathf.Max(0.01f, agent.speed);
            anim.SetFloat(speedParam, speed01);
        }
    }

    private void DoIdle()
    {
        if (!agent.isStopped) agent.isStopped = true;
        agent.ResetPath();
    }

    private void DoChase()
    {
        if (agent.isStopped) agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(target.position);

        RotateTowardsTarget();
    }

    private void Attack() => anim.SetTrigger("Attack");

    private void DoAttack()
    {
        // stop moving, face the player
        if (!agent.isStopped) agent.isStopped = true;
        agent.ResetPath();
        RotateTowardsTarget();

        float sqrDist = (target.position - transform.position).sqrMagnitude;
        if (sqrDist > attackRange * attackRange)
            return;

        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        // Apply damage (simple: call on target if it has IHealth)
        var hp = target.GetComponentInParent<IHealth>();
        if (hp != null)
            hp.TakeDamage(attackDamage);
    }

    private void RotateTowardsTarget()
    {
        Vector3 to = target.position - transform.position;
        to.y = 0f;
        if (to.sqrMagnitude < 0.0001f) return;

        Quaternion desired = Quaternion.LookRotation(to.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired, rotateToTargetSpeed * Time.deltaTime);
    }

    void HandleDeath()
    {
        if (agent) agent.enabled = false;

        enabled = false;
    }



#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
#endif
}
