using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class MonsterAI : MonoBehaviour
{
    [Header("Основные настройки")]
    public float health = 100f;
    public Transform player;

    [Header("Обнаружение игрока")]
    public float viewRadius = 12f;

    public float viewAngle = 120f;
    public LayerMask obstacleMask;

    [Header("Передвижение")]
    public float patrolDistance = 4f;
    public float idleMinTime = 10f;
    public float idleMaxTime = 15f;
    public float stoppingDistance = 2f;

    [Header("Атака")]
    public float attackDistance = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

    [Header("Ссылки")]
    public NavMeshAgent agent;
    public Animator animator;
    public AudioSource audioSource;

    public List<AudioClip> clips;

    [Header("Анимация")]
    [Tooltip("Минимальная скорость, с которой включается Walk")]
    public float walkThreshold = 0.1f;

    [Tooltip("Через сколько секунд после смерти удалить объект (по длине анимации Dead)")]
    public float destroyDelay = 3f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int DeadHash = Animator.StringToHash("Dead");

    private bool chasing;
    private bool dead;
    private bool playerDead;

    private float idleTimer;
    private float nextIdleTime;
    private float attackTimer;

    private Vector3 startPosition;

    private void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        startPosition = transform.position;

        nextIdleTime = Random.Range(idleMinTime, idleMaxTime);

        agent.stoppingDistance = stoppingDistance;
    }

    private void Update()
    {
        UpdateAnimation();

        if (dead || playerDead || player == null)
            return;

        if (chasing)
        {
            ChasePlayer();
            return;
        }

        if (CanSeePlayer())
        {
            chasing = true;
            idleTimer = 0f;
            return;
        }

        IdleBehaviour();
    }

    // Обновление анимации: Idle <-> Walk по скорости агента
    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        float speed = 0f;

        if (agent != null && agent.enabled && !agent.isStopped)
            speed = agent.velocity.magnitude;

        // Если скорость ниже порога — считаем, что монстр стоит
        if (speed < walkThreshold)
            speed = 0f;

        animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
    }

    // Проверка видимости игрока
    private bool CanSeePlayer()
    {
        Vector3 direction = player.position - transform.position;

        float distance = direction.magnitude;

        if (distance > viewRadius)
            return false;

        float angle = Vector3.Angle(
            transform.forward,
            direction
        );

        if (angle > viewAngle / 2f)
            return false;

        Vector3 origin = transform.position + Vector3.up;

        Vector3 target = player.position + Vector3.up;

        if (Physics.Raycast(
            origin,
            (target - origin).normalized,
            out RaycastHit hit,
            viewRadius,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == player ||
                hit.transform.IsChildOf(player))
            {
                return true;
            }

            return false;
        }

        return false;
    }

    // Преследование игрока
    private void ChasePlayer()
    {
        agent.isStopped = false;

        agent.SetDestination(player.position);

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackDistance)
        {
            agent.isStopped = true;

            LookAtPlayer();

            Attack();
        }
    }

    // Поворот к игроку
    private void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                Time.deltaTime * 8f
            );
        }
    }

    // Атака
    private void Attack()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            if (animator != null)
                animator.SetTrigger(AttackHash);

            PlayerHealth playerHealth =
                player.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                
                playerHealth.TakeDamage(attackDamage);
            }

            attackTimer = attackCooldown;
        }
    }

    // Поведение без игрока
    private void IdleBehaviour()
    {
        agent.isStopped = false;

        idleTimer += Time.deltaTime;

        if (idleTimer >= nextIdleTime)
        {
            MoveRandomly();

            idleTimer = 0f;

            nextIdleTime = Random.Range(
                idleMinTime,
                idleMaxTime
            );
        }
    }

    // Случайное безопасное перемещение
    private void MoveRandomly()
    {
        Vector3 randomDirection =
            Random.insideUnitSphere * patrolDistance;

        randomDirection += transform.position;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            randomDirection,
            out hit,
            patrolDistance,
            NavMesh.AllAreas))
        {
            // Дополнительная проверка препятствий
            Vector3 direction = hit.position - transform.position;

            if (!Physics.CheckSphere(
                hit.position + Vector3.up * 0.5f,
                0.4f,
                obstacleMask,
                QueryTriggerInteraction.Ignore))
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    // Получение урона
    public void TakeDamage(float damage)
    {
        if (dead)
            return;

        health -= damage;

        RandomizeHitSound(); 

        if (health <= 0)
        {
            Die();
        }
    }

    // Смерть врага
    private void Die()
    {
        dead = true;

        agent.isStopped = true;

        agent.enabled = false;

        if (animator != null)
        {
            // Сбрасываем незавершённый триггер атаки, иначе он может прервать смерть
            animator.ResetTrigger(AttackHash);
            animator.CrossFade(DeadHash, 0.1f, 0);
        }

        Destroy(gameObject, destroyDelay);
    }
    private void RandomizeHitSound()
    {
        audioSource.clip = clips[Random.Range(0, clips.Count)];
        audioSource.Play();
    }
    // Смерть игрока
    public void OnPlayerDeath()
    {
        playerDead = true;

        chasing = false;

        if (agent != null && agent.enabled)
            agent.isStopped = true;
    }

    // Отображение радиуса видимости
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(transform.position, viewRadius);

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}