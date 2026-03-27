using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 5f;

    // 🔥 EXPLOSÃO
    public GameObject explosionEffectPrefab;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, 2f);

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
        direction = direction.normalized;
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyController enemy = collision.GetComponent<EnemyController>();

        if (enemy != null)
        {
            // 🔥 CRIA EXPLOSÃO NO IMPACTO
            if (explosionEffectPrefab != null)
            {
                Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            }

            enemy.Fix();
            Destroy(gameObject);
        }
    }
}