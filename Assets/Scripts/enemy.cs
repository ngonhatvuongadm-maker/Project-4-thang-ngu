using Unity.VisualScripting;
using UnityEngine;

public class enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float health;
    public float maxhealth = 100f;
    private void Awake() {
       health = maxhealth; 
    }
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void damged(float dame)
    {
        health -= dame;
        if(health <= 0)
        {
            Debug.Log("im dead");
            health = maxhealth;
            transform.position = new Vector3(0,0,0);
        }
    }
}
