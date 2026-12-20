using UnityEngine;

public class BotMove : MonoBehaviour
{
    [Header("AI")]
    public AiState currentState;
    public Rigidbody2D rb;
    public int change = 1;
    public float distanceToPlayer;
    public GameObject player;

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 1f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float patrolMinX = -8f;
    [SerializeField] private float patrolMaxX = 8f;

    [Header("Combat")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float attackRange = 0.75f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private float nextAttackTime;

    void Start()
    {
        currentState = AiState.patrol;
        rb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
    }

    void Update()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        if (player == null || rb == null)
        {
            return;
        }

        distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        switch (currentState)
        {
            case AiState.patrol:
                Patrol();
                if (distanceToPlayer <= detectionRange)
                {
                    currentState = AiState.chase;
                }
                break;

            case AiState.chase:
                if (distanceToPlayer <= attackRange)
                {
                    currentState = AiState.attack;
                }
                else if (distanceToPlayer > detectionRange * 1.5f)
                {
                    currentState = AiState.patrol;
                }
                else
                {
                    Chase();
                }
                break;

            case AiState.attack:
                Attack();

                if (distanceToPlayer > attackRange)
                {
                    currentState = AiState.chase;
                }
                break;
        }
    }

    private void Patrol()
    {
        switch (change)
        {
            case 1:
                rb.linearVelocity = new Vector2(patrolSpeed, 0f);
                if (transform.position.x >= patrolMaxX)
                {
                    change = 2;
                }
                break;

            case 2:
                rb.linearVelocity = new Vector2(-patrolSpeed, 0f);
                if (transform.position.x <= patrolMinX)
                {
                    change = 1;
                }
                break;
        }
    }

    private void Chase()
    {
        Vector2 direction = (player.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * chaseSpeed;

        FaceDirection(direction.x);
    }

    private void Attack()
    {
        rb.linearVelocity = Vector2.zero;

        Vector2 direction = player.transform.position - transform.position;
        FaceDirection(direction.x);

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.TakeDamage(attackDamage);
            }
        }
    }

    private void FaceDirection(float horizontalDirection)
    {
        if (Mathf.Abs(horizontalDirection) < 0.01f)
        {
            return;
        }

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = horizontalDirection < 0f;
        }
    }
}
