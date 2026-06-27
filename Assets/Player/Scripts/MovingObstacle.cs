using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speedX = 0.1f;
    public float speedY = 0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    [System.Obsolete]
    void FixedUpdate()
    {
        rb.velocity = new Vector2(speedX, speedY);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        Debug.Log("Столкновение!");
    }
}