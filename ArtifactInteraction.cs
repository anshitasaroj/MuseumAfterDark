using UnityEngine;
using UnityEngine.InputSystem;

public class ArtifactInteraction : MonoBehaviour
{
    public float interactionDistance = 3f;
    public string artifactName = "Ancient Artifact";
    public string clue = "Something mysterious happened here...";

    private Transform player;
    private bool isNear = false;
    private bool investigated = false;

    void Start()
    {
        player = GameObject.Find("Player").transform;
    }

    void Update()
    {
        float distance = Vector3.Distance(
            player.position, transform.position
        );

        isNear = distance <= interactionDistance;

        if (isNear && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                investigated = true;
                if (GameManager.Instance != null)
{
    GameManager.Instance.CollectClue(artifactName);
}
            }
        }

        if (!isNear)
        {
            investigated = false;
        }
    }

    void OnGUI()
    {
        if (isNear)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleCenter;
            style.wordWrap = true;

            Rect box = new Rect(
                Screen.width * 0.1f,
                Screen.height - 150,
                Screen.width * 0.8f,
                100
            );

            if (investigated)
            {
                GUI.Box(box, "");
                GUI.Label(box, artifactName + "\n" + clue, style);
            }
            else
            {
                GUI.Box(box, "");
                GUI.Label(box, "Press E to investigate " + artifactName, style);
            }
        }
    }
}
