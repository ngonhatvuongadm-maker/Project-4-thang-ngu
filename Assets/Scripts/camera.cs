using UnityEngine;

public class camera : MonoBehaviour
{
    public Transform players;
    public Vector3 offset= new Vector3(0, 2, -10);
    public float smoothSpeed = 0.2f;
    public float minX,maxX;
    public Vector3 velocity = Vector3.zero; 
    public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void LateUpdate()
    {
        Vector3 targetPosition = players.position + offset;
        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = transform.position.y; 
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothSpeed);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
