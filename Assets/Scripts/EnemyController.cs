using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 2.0f;
    public bool broken = true;

    private Rigidbody2D rigidbody2d;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource; // 🔥 áudio

    private Vector2 direction = Vector2.right;

    private float timer = 0f;
    private float changeTime = 3f;

    // pausa ao descer
    private bool isPaused = false;
    private float pauseTimer = 0f;
    public float pauseDuration = 2f;

    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>(); // 🔥
    }

    void FixedUpdate()
    {
        // 🔥 CONSERTADO → PARADO PRA SEMPRE
        if (!broken)
        {
            StopEnemy();
            return;
        }

        // 🔥 PAUSADO TEMPORÁRIO
        if (isPaused)
        {
            StopEnemy();
            return;
        }

        // 🔥 MOVIMENTO NORMAL
        rigidbody2d.linearVelocity = direction * speed;

        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
        animator.SetBool("Fixed", false);

        if (direction.x != 0)
        {
            spriteRenderer.flipX = direction.x < 0;
        }
    }

    void Update()
    {
        if (!broken)
            return;

        // 🔥 CONTROLE DA PAUSA
        if (isPaused)
        {
            pauseTimer -= Time.deltaTime;

            if (pauseTimer <= 0)
            {
                isPaused = false;
            }

            return;
        }

        timer += Time.deltaTime;

        if (timer > changeTime)
        {
            timer = 0;

            int rand = Random.Range(0, 4);

            switch (rand)
            {
                case 0: direction = Vector2.right; break;
                case 1: direction = Vector2.left; break;
                case 2: direction = Vector2.up; break;

                case 3:
                    direction = Vector2.down;

                    // 🔥 PAUSA QUANDO DESCE
                    isPaused = true;
                    pauseTimer = pauseDuration;
                    break;
            }
        }
    }

    // 🔥 COLISÃO COM PAREDES / TILEMAP
    void OnCollisionEnter2D(Collision2D collision)
    {
        direction = -direction;
        rigidbody2d.linearVelocity = direction * speed;
    }

    // 🔥 FUNÇÃO PADRÃO PRA PARAR
    void StopEnemy()
    {
        rigidbody2d.linearVelocity = Vector2.zero;

        animator.SetFloat("MoveX", 0);
        animator.SetFloat("MoveY", 0);
        animator.SetBool("Fixed", true);
    }

    public void Fix()
    {
        broken = false;

        StopEnemy();

        // 🔥 PARA O SOM
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}