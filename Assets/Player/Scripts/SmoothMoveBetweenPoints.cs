using UnityEngine;

public class SmoothMoveBetweenPoints : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    [SerializeField] private float smoothTime = 0.3f;
    [SerializeField] private float maxSpeed = 10f;

    private Vector2 velocity = Vector2.zero;
    private bool movingToB = true;

    void Update()
    {
        Vector2 targetPosition = movingToB ? (Vector2)pointB.position : (Vector2)pointA.position;
        transform.position = Vector2.SmoothDamp(
            (Vector2)transform.position,
            targetPosition,
            ref velocity,
            smoothTime,
            maxSpeed
        );

        if (Vector2.Distance((Vector2)transform.position, targetPosition) < 0.1f)
        {
            movingToB = !movingToB;
        }
    }
}