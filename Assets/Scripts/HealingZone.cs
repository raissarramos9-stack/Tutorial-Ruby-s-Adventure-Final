using UnityEngine;

public class HealingZone : MonoBehaviour
{
    public int healingAmount = 1;
    public float interval = 1.0f;

    float timer;

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller == null)
            return;

        // ⏱️ acumula tempo
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            // ❤️ só cura se não estiver full
            if (controller.health < controller.maxHealth)
            {
                controller.ChangeHealth(healingAmount);
            }

            timer = 0f;
        }
    }

    // 🔥 RESETA quando sai da zona
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            timer = 0f;
        }
    }
}