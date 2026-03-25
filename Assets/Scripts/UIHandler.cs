using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIHandler : MonoBehaviour
{
    private VisualElement m_Healthbar;
    private VisualElement m_Container;

    public static UIHandler instance { get; private set; }

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        m_Healthbar = root.Q<VisualElement>("HealthBar");
        m_Container = root.Q<VisualElement>("HealthBarContainer");

        // 🔥 espera layout ficar pronto
        m_Container.RegisterCallback<GeometryChangedEvent>(OnGeometryReady);
    }

    void OnGeometryReady(GeometryChangedEvent evt)
    {
        SetHealthValue(0.4f); // 🔥 começa cheia
    }

    public void SetHealthValue(float percentage)
    {
        if (m_Healthbar == null || m_Container == null)
            return;

        float containerWidth = m_Container.resolvedStyle.width;

        float width = containerWidth * Mathf.Clamp01(percentage);

        // 🔥 LIMITE REAL (não deixa passar nunca)
     width = Mathf.Min(width, containerWidth - 6f);

        m_Healthbar.style.width = Mathf.Max(0, width);
    }
}