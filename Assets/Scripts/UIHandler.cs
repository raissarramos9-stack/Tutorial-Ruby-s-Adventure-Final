using UnityEngine;
using UnityEngine.UIElements;

public class UIHandler : MonoBehaviour
{
    public static UIHandler instance;

    private UIDocument uiDocument;

    public float displayTime = 4.0f;

    private VisualElement m_NonPlayerDialogue;
    private Label dialogueText;
    private float m_TimerDisplay;

    private ProgressBar healthBar;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();

        var root = uiDocument.rootVisualElement;

        m_NonPlayerDialogue = root.Q<VisualElement>("NPCDialogue");
        dialogueText = root.Q<Label>();

        if (m_NonPlayerDialogue != null)
            m_NonPlayerDialogue.style.display = DisplayStyle.None;

        healthBar = root.Q<ProgressBar>("HealthBar");

        m_TimerDisplay = -1f;
    }

    void Update()
    {
        if (m_TimerDisplay > 0f)
        {
            m_TimerDisplay -= Time.deltaTime;

            if (m_TimerDisplay <= 0f)
            {
                if (m_NonPlayerDialogue != null)
                    m_NonPlayerDialogue.style.display = DisplayStyle.None;
            }
        }
    }

    public void DisplayDialogue(string text)
    {
        if (m_NonPlayerDialogue == null) return;

        m_NonPlayerDialogue.style.display = DisplayStyle.Flex;

        if (dialogueText != null)
            dialogueText.text = text;

        m_TimerDisplay = displayTime;
    }

    public void SetHealthValue(float value)
    {
        if (healthBar != null)
            healthBar.value = value * 100;
    }
}