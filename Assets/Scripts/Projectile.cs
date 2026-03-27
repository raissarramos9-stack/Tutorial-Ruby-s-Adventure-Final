using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // destrói depois de 2 segundos
        Destroy(gameObject, 2f);

        // 🔥 ignora colisão com player
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            Collider2D playerCol = player.GetComponent<Collider2D>();
            Collider2D myCol = GetComponent<Collider2D>();

            if (playerCol != null && myCol != null)
            {
                Physics2D.IgnoreCollision(myCol, playerCol);
            }
        }
    }

    public void Launch(Vector2 direction)
    {
        // 🔥 garante direção correta
        direction = direction.normalized;

        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 🔥 só reage com inimigo
        EnemyController enemy = collision.GetComponent<EnemyController>();

        if (enemy != null)
        {
            enemy.Fix();
            Destroy(gameObject);
        }
    }
}