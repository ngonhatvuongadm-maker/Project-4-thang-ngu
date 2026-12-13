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
    void Awake()
    {
        inputActions = new InputSystem_Actions();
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
        Vector2 movement = inputActions.Player.Move.ReadValue<Vector2>();
        rick.linearVelocity = new Vector2(movement.x * speed, movement.y * speed);
        float speednow = Mathf.Max(Mathf.Abs(movement.x), Mathf.Abs(movement.y));
        animator.SetFloat("walking", speednow);
        if(movement.x > 0)
        {
            SpriteRenderer spi = GetComponent<SpriteRenderer>();
            spi.flipX = false;
            attackPoint.localPosition = new Vector3(1f,0,0);
        }
        else if(movement.x < 0)
        {
            SpriteRenderer spi = GetComponent<SpriteRenderer>();
            spi.flipX = true;
            attackPoint.localPosition = new Vector3(-1f,0,0);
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
                hit.GetComponent<enemy>().damged(20f);
            }
    }
}
