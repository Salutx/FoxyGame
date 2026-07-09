using UnityEngine;

public class Inimigo : MonoBehaviour
{
    public float velocity = 2f;
    public float patrolDistance = 3f;

    private Vector2 initialPosition;
    private int direction = 1;
    private float currentScaleX;

    private float currentScaleY;

    void Start()
    {
        initialPosition = transform.position;
        currentScaleX = transform.localScale.x;
        currentScaleY = transform.localScale.y;
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * velocity * Time.deltaTime);

        float distancia = transform.position.x - initialPosition.x;

        if (distancia >= patrolDistance)
            direction = -1;
        else if (distancia <= -patrolDistance)
            direction = 1;

        transform.localScale = new Vector3(direction * Mathf.Abs(currentScaleX), currentScaleY, 1);
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.instance.LoseLife();
        }
    }
}