using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movement
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;
    Vector2 move;
    public float speed = 3.0f;

    // Health
    public int maxHealth = 5;
    int currentHealth;
    public int health { get { return currentHealth; } }

    // Invincibility
    public float timeInvincible = 2.0f;
    bool isInvincible;
    float damageCooldown;

    // Animation
    Animator animator;
    Vector2 moveDirection = new Vector2(1, 0);

    // Projectile
    public GameObject projectilePrefab;
    public InputAction LaunchAction;

    // Raycast (NPC)
    public InputAction TalkAction;

    void Start()
    {
        MoveAction.Enable();
        LaunchAction.Enable();
        TalkAction.Enable();

        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        currentHealth = maxHealth;

        UIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);
    }

    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();

        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            moveDirection = move.normalized;
        }

        animator.SetFloat("MoveX", move.x);
        animator.SetFloat("MoveY", move.y);
        animator.SetFloat("Speed", move.magnitude);

        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;
            if (damageCooldown < 0)
                isInvincible = false;
        }

        if (LaunchAction.WasPressedThisFrame())
        {
            Launch();
        }

        // INTERAÇÃO COM NPC
        if (TalkAction.WasPressedThisFrame())
        {
            FindFriend();
        }
    }

    void FixedUpdate()
    {
        Vector2 position = rigidbody2d.position + move * speed * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }

    // 🔥 RAYCAST MELHORADO
    void FindFriend()
    {
        Vector2 origem = rigidbody2d.position + Vector2.up * 0.2f;

        // 🔴 linha vermelha pra ver o raycast
        Debug.DrawRay(origem, moveDirection * 3f, Color.red, 1f);

        RaycastHit2D hit = Physics2D.Raycast(origem, moveDirection, 3f);

        if (hit.collider != null)
        {
            Debug.Log("Achou: " + hit.collider.gameObject.name);
        }
        else
        {
            Debug.Log("Nada encontrado");
        }
    }

    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible)
                return;

            isInvincible = true;
            damageCooldown = timeInvincible;
            animator.SetTrigger("Hit");
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        UIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);
    }

    void Launch()
    {
        GameObject projectileObject = Instantiate(
            projectilePrefab,
            rigidbody2d.position + moveDirection * 0.5f,
            Quaternion.identity
        );

        Projectile projectile = projectileObject.GetComponent<Projectile>();
        projectile.Launch(moveDirection);

        animator.SetTrigger("Launch");
    }
}