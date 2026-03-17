using UnityEngine;

public class HealingZone : MonoBehaviour
{
    public int healingAmount = 1;
    public float interval = 1.0f;

    float timer;

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            timer += Time.deltaTime;

            if (timer >= interval)
            {
                if (controller.health < controller.maxHealth)
                {
                    controller.ChangeHealth(healingAmount);
                }

                timer = 0;
            }
        }
    }
}