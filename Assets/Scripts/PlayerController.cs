using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction MoveAction;

    Rigidbody2D rigidbody2d;
    Vector2 move;

    // MOVIMENTO
    public float speed = 3.0f;

    // VIDA
    public int maxHealth = 5;
    private int currentHealth = 1;

    public int health { get { return currentHealth; } }

    // 👇 NOVO (invencibilidade)
    public float timeInvincible = 2.0f;
    bool isInvincible;
    float damageCooldown;

void Start()
{
    MoveAction.Enable();
    rigidbody2d = GetComponent<Rigidbody2D>();

    Debug.Log(currentHealth + "/" + maxHealth);

    // currentHealth = maxHealth;
}
    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();

        // 👇 controla o tempo de invencibilidade
        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;

            if (damageCooldown < 0)
            {
                isInvincible = false;
            }
        }
    }

    void FixedUpdate()
    {
        Vector2 position = (Vector2)rigidbody2d.position + move * speed * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }

    public void ChangeHealth(int amount)
    {
        // 👇 só aplica invencibilidade quando leva dano
        if (amount < 0)
        {
            if (isInvincible)
            {
                return;
            }

            isInvincible = true;
            damageCooldown = timeInvincible;
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log(currentHealth + "/" + maxHealth);
    }
}