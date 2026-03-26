using UnityEngine;

public class NonPlayerCharacter : MonoBehaviour
{
    [TextArea]
    public string dialogueText = "Olá! Eu sou um NPC.";

    public float interactionDistance = 2f;

    private Transform player;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player NÃO encontrado!");
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < interactionDistance)
        {
            if (UIHandler.instance != null)
            {
                UIHandler.instance.DisplayDialogue(dialogueText);
            }
        }
    }
}