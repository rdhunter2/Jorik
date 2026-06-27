using UnityEngine;

public class ParticleMovementController : MonoBehaviour
{
    private ParticleSystem particles;
    private Rigidbody2D rb; // Используйте Rigidbody2D, если у вас 2D игра
    private ParticleSystem.EmissionModule emission;
    
    [SerializeField] private float speedThreshold = 0.1f; // Минимальная скорость
    [SerializeField] private float maxEmission = 50f;     // Максимум частиц

    void Start()
    {
        particles = GetComponent<ParticleSystem>();
        rb = GetComponentInParent<Rigidbody2D>(); // Или GetComponent<Rigidbody2D>()
        emission = particles.emission;
    }

    void Update()
    {
        // Проверяем скорость (magnitude)
        if (rb.linearVelocity.magnitude > speedThreshold)
        {
            emission.rateOverTime = maxEmission; // Включаем
        }
        else
        {
            emission.rateOverTime = 0; // Выключаем
        }
    }
}