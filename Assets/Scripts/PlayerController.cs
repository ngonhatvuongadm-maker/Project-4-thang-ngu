using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public InputAction inputAction;
    public float speed = 5f;
    public Rigidbody2D rick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rick = GetComponent<Rigidbody2D>();
        inputAction.Enable();

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = inputAction.ReadValue<Vector2>();
        rick.linearVelocity = new Vector2(movement.x * speed, movement.y * speed);
    }
}
