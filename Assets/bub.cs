using UnityEngine;

public class bub : MonoBehaviour
{
    private Animator anim;
    private Rigidbody rb;
    public float speed = 5f;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Получаем ввод с клавиатуры/джойстика
        float move = Input.GetAxis("Vertical");

        // Передаем скорость в аниматор (берем модуль, чтобы бежать назад с той же анимацией)
        anim.SetFloat("Speed", Mathf.Abs(move));

        // Движение персонажа
        Vector3 movement = transform.forward * move * speed * Time.deltaTime;
        rb.MovePosition(rb.position + movement);
    }
}