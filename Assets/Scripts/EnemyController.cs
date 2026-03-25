using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed = 2.0f;
    public bool broken = true;

    private Rigidbody2D rigidbody2d;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float directionX = 1;
    private float directionY = 0;

    private float timer = 0f;
    private float changeTime = 3f;

    // LIMITES DA ÁREA
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -3f;
    public float maxY = 3f;

    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (!broken)
        {
            return;
        }

        Vector2 direcao = new Vector2(directionX, directionY);

        if (direcao.magnitude > 1)
        {
            direcao = direcao.normalized;
        }

        Vector2 position = rigidbody2d.position + direcao * speed * Time.fixedDeltaTime;

        // LIMITA A ÁREA
        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        animator.SetFloat("MoveX", direcao.x);
        animator.SetFloat("MoveY", direcao.y);

        if (direcao.x != 0)
        {
            spriteRenderer.flipX = direcao.x < 0;
        }

        rigidbody2d.MovePosition(position);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > changeTime)
        {
            timer = 0;

            int direcao = Random.Range(0, 4);

            switch (direcao)
            {
                case 0: // direita
                    directionX = 1;
                    directionY = 0;
                    break;

                case 1: // esquerda
                    directionX = -1;
                    directionY = 0;
                    break;

                case 2: // cima
                    directionX = 0;
                    directionY = 1;
                    break;

                case 3: // baixo
                    directionX = 0;
                    directionY = -1;
                    break;
            }
        }

        // BATE NO LIMITE E VOLTA (mais natural)
        if (transform.position.x <= minX || transform.position.x >= maxX)
        {
            directionX *= -1;
        }

        if (transform.position.y <= minY || transform.position.y >= maxY)
        {
            directionY *= -1;
        }
    }
}