using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    public int healthAmount = 1;

    // 🔊 SOM
    public AudioClip collectedClip;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            // só pega se não estiver cheio
            if (controller.health < controller.maxHealth)
            {
                controller.ChangeHealth(healthAmount);

                // 🔊 TOCA SOM
                controller.PlaySound(collectedClip);

                Destroy(gameObject);
            }
        }
    }
}