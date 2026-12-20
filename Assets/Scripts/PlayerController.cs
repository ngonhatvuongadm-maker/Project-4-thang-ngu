using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public InputSystem_Actions inputActions;
    public float speed = 5f;
    public Rigidbody2D rick;
    [Header("Animation")]
    public Animator animator;
    [Header("attack")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemy;
    [Header("Stat")]
    public float strength = 20f;
    public float maxHealth = 100f;
    public float health;
    public bool isDead = false;

    void Awake()
    {
        inputActions = new InputSystem_Actions();
        health = maxHealth;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rick = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
    }
    void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Attack.performed += attack;
    }
    void OnDisable()
    {
        inputActions.Disable();
        inputActions.Player.Attack.performed -= attack;
    }
    // Update is called once per frame
    void Update()
    {
        if (!isDead)
        {
            Vector2 movement = inputActions.Player.Move.ReadValue<Vector2>();
            rick.linearVelocity = new Vector2(movement.x * speed, movement.y * speed);
            float speednow = Mathf.Max(Mathf.Abs(movement.x), Mathf.Abs(movement.y));
            animator.SetFloat("walking", speednow);
            if (movement.x > 0)
            {
                SpriteRenderer spi = GetComponent<SpriteRenderer>();
                spi.flipX = false;
                attackPoint.localPosition = new Vector3(1f, 0, 0);
            }
            else if (movement.x < 0)
            {
                SpriteRenderer spi = GetComponent<SpriteRenderer>();
                spi.flipX = true;
                attackPoint.localPosition = new Vector3(-1f, 0, 0);
            }
        }

        
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
    void attack(InputAction.CallbackContext context)
    {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemy);
            foreach (Collider2D hit in enemies)
            {
                enemy enemyComponent = hit.GetComponent<enemy>();
                if (enemyComponent != null)
                {
                    enemyComponent.damged(strength);
                }
            }
    }

    public void TakeDamage(float damage)
    {
        health = Mathf.Max(0f, health - damage);

        if (health <= 0f)
        {
            Dead();
        }
    }
    void Dead()
    {
        isDead = true;
        Transform playerTransform = GetComponent<Transform>();
        playerTransform.rotation = Quaternion.Euler(0f, 0f, 90f);
    }
}
