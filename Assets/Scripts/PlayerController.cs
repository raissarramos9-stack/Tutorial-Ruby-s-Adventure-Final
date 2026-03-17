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
    int currentHealth;

    void Start()
    {
        MoveAction.Enable();
        rigidbody2d = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;
    }

    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();

        // TESTE de dano
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ChangeHealth(-1);
        }
    }

    void FixedUpdate()
    {
        Vector2 position = rigidbody2d.position + move * speed * Time.fixedDeltaTime;
        rigidbody2d.MovePosition(position);
    }

    // FUNÇÃO DE VIDA
    void ChangeHealth(int amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        Debug.Log(currentHealth + "/" + maxHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Morreu!");
        }
    }
}