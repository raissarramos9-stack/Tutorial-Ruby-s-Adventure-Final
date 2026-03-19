using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction MoveAction;

    Rigidbody2D rigidbody2d;
    Animator animator;

    Vector2 move;

    public float speed = 3.0f;

    public int maxHealth = 5;
    private int currentHealth = 1;

    public int health { get { return currentHealth; } }

    public float timeInvincible = 2.0f;
    bool isInvincible;
    float damageCooldown;

    void Start()
    {
        MoveAction.Enable();
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (UIHandler.instance != null)
        {
            UIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);
        }
    }

    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();

        animator.SetFloat("MoveX", move.x);
        animator.SetFloat("MoveY", move.y);

        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;

            if (damageCooldown <= 0)
            {
                isInvincible = false;
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 position = rigidbody2d.position + move * speed * Time.fixedDeltaTime;
        rigidbody2d.MovePosition(position);
    }

  public void ChangeHealth(int amount)
{
    // NÃO deixa aplicar dano se invencível
    if (amount < 0 && isInvincible)
        return;

    int oldHealth = currentHealth;

    currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

    // 🔥 SÓ SE PERDEU VIDA DE VERDADE
    if (amount < 0 && currentHealth < oldHealth)
    {
        isInvincible = true;
        damageCooldown = timeInvincible;

        animator.ResetTrigger("Hit");
        animator.SetTrigger("Hit");
    }

    if (UIHandler.instance != null)
    {
        UIHandler.instance.SetHealthValue(currentHealth / (float)maxHealth);
    }
}
}