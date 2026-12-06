using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public InputAction inputAction;
    public float speed = 5f;
    public Rigidbody2D rick;
    [Header("Animation")]
    public Animator animator;
    [Header("attack")]
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rick = GetComponent<Rigidbody2D>();
        inputAction.Enable();
        animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = inputAction.ReadValue<Vector2>();
        rick.linearVelocity = new Vector2(movement.x * speed, movement.y * speed);
        float speednow = Mathf.Max(Mathf.Abs(movement.x), Mathf.Abs(movement.y));
        animator.SetFloat("walking", speednow);
        if(movement.x > 0)
        {
            SpriteRenderer spi = GetComponent<SpriteRenderer>();
            spi.flipX = false;
        }
        else if(movement.x < 0)
        {
            SpriteRenderer spi = GetComponent<SpriteRenderer>();
            spi.flipX = true;
        }
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            attackPoint.position = attackPoint.position + new Vector3(0.5f, 0, 0);
            Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemy);
            foreach (Collider2D hit in enemies)
            {
                Debug.Log("Hit " + hit.name);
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
}
