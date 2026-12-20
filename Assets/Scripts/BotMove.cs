using UnityEngine;

public class BotMove : MonoBehaviour
{
    public AiState currentState;
    public Rigidbody2D rb;
    public int change = 1;
    public float distanceToPlayer;
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentState = AiState.patrol;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        switch (currentState)
        {
            case AiState.patrol:
                patrol();
                if(distanceToPlayer <= 1)
                {
                    currentState = AiState.chase;
                }
                break;
            case AiState.chase:
                Debug.Log("Chasing!");
                rb.linearVelocity = Vector2.zero;
                if(distanceToPlayer >1)
                {
                    currentState = AiState.patrol;
                }
                break;
            case AiState.attack:
                
            default:
                break;
        }
    }
    private void patrol()
    {
       switch (change)
       {
            case 1:
            rb.linearVelocity = new Vector2(1, 0);
            if(transform.position.x >= 8)
            {
                change = 2;
            }
            break;
            case 2:
            rb.linearVelocity = new Vector2(-1, 0);
            if(transform.position.x <= -8)
            {
                change = 1;
            }
            break;
       }
    }
}
