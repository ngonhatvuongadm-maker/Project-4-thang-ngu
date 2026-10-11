using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public InputAction inputAction;
    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = inputAction.ReadValue<Vector2>();
        transform.Translate(movement * speed * Time.deltaTime);
    }
}
