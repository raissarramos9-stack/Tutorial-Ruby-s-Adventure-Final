using UnityEngine;
using UnityEngine.UIElements;

public class UIHandler : MonoBehaviour
{
    public static UIHandler instance { get; private set; }

    public PlayerController player;

    private VisualElement healthBar;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        if (uiDocument != null)
        {
            healthBar = uiDocument.rootVisualElement.Q<VisualElement>("HealthBar");
        }

        // inicializa a barra
        if (player != null && healthBar != null)
        {
            SetHealthValue((float)player.health / player.maxHealth);
        }
    }

    // ❌ REMOVIDO Update (não precisa mais)

    public void SetHealthValue(float percentage)
    {
        if (healthBar != null)
        {
            healthBar.style.width = Length.Percent(percentage * 100f);
        }
    }
}