using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private bool menuOpen = true;
    private bool showInstructions = false;

    private Color gold = new Color(0.84f, 0.72f, 0.47f);
    private Color cream = new Color(0.85f, 0.82f, 0.75f);

    private PlayerMovement movement;
    private GameManager gameManager;

    void Start()
    {
        movement = FindFirstObjectByType<PlayerMovement>();
        gameManager = FindFirstObjectByType<GameManager>();

        if (movement != null)
            movement.enabled = false;

        if (gameManager != null)
            gameManager.enabled = false;

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void BeginShift()
    {
        menuOpen = false;

        Time.timeScale = 1f;

        if (movement != null)
            movement.enabled = true;

        if (gameManager != null)
            gameManager.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void DrawRectangle(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void OnGUI()
    {
        if (!menuOpen)
            return;

        float w = Screen.width;
        float h = Screen.height;
        float center = w / 2f;

        DrawRectangle(
            new Rect(0, 0, w, h),
            new Color(0.025f, 0.025f, 0.03f, 0.94f)
        );

        DrawRectangle(new Rect(20, 20, w - 40, 1), gold);
        DrawRectangle(new Rect(20, h - 20, w - 40, 1), gold);
        DrawRectangle(new Rect(20, 20, 1, h - 40), gold);
        DrawRectangle(new Rect(w - 20, 20, 1, h - 40), gold);

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = Mathf.RoundToInt(h * 0.10f);
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.normal.textColor = gold;

        GUIStyle subtitle = new GUIStyle(title);
        subtitle.fontSize = Mathf.RoundToInt(h * 0.055f);

        GUIStyle small = new GUIStyle(GUI.skin.label);
        small.fontSize = Mathf.RoundToInt(h * 0.025f);
        small.alignment = TextAnchor.MiddleCenter;
        small.normal.textColor = cream;

        GUIStyle button = new GUIStyle(GUI.skin.button);
        button.fontSize = Mathf.RoundToInt(h * 0.032f);
        button.fontStyle = FontStyle.Bold;
        button.normal.textColor = gold;
        button.hover.textColor = Color.white;

        GUI.Label(
            new Rect(0, h * 0.08f, w, h * 0.05f),
            "A  S U P E R N A T U R A L  M Y S T E R Y",
            small
        );

        GUI.Label(
            new Rect(0, h * 0.16f, w, h * 0.13f),
            "MUSEUM",
            title
        );

        GUI.Label(
            new Rect(0, h * 0.29f, w, h * 0.08f),
            "A F T E R  D A R K",
            subtitle
        );

        DrawRectangle(
            new Rect(center - 150, h * 0.40f, 300, 1),
            gold
        );

        float bw = Mathf.Min(320, w * 0.65f);
        float bh = h * 0.075f;
        float bx = center - bw / 2f;

        if (!showInstructions)
        {
            if (GUI.Button(
                new Rect(bx, h * 0.48f, bw, bh),
                "BEGIN SHIFT", button))
            {
                BeginShift();
            }

            if (GUI.Button(
                new Rect(bx, h * 0.59f, bw, bh),
                "HOW TO PLAY", button))
            {
                showInstructions = true;
            }

            if (GUI.Button(
                new Rect(bx, h * 0.70f, bw, bh),
                "EXIT GAME", button))
            {
                Application.Quit();
            }
        }
        else
        {
            GUIStyle instructions = new GUIStyle(small);
            instructions.wordWrap = true;
            instructions.fontSize =
                Mathf.RoundToInt(h * 0.029f);

            GUI.Label(
                new Rect(w * 0.12f, h * 0.43f,
                w * 0.76f, h * 0.34f),

                "You are a night security guard trapped inside a cursed museum.\n\nComplete all five missions and seal the curse within 15 minutes.\n\nWASD - Move\nMouse - Look around\nE - Interact and investigate\nF - Toggle flashlight\nJ - Open investigation journal\nESC - Release cursor\n\nCollect clues, solve puzzles and uncover the museum's secrets.\nIncorrect answers deduct 30 seconds.\n" +
                "Investigate all three cursed artifacts " +
                "before time runs out.\n\n" +
                "WASD - Move\n" +
                "Mouse - Look around\n" +
                "E - Investigate artifacts\n" +
                "F - Toggle flashlight\n" +
                "ESC - Release cursor",

                instructions
            );

            if (GUI.Button(
                new Rect(bx, h * 0.80f, bw, bh),
                "BACK", button))
            {
                showInstructions = false;
            }
        }

        GUI.Label(
            new Rect(0, h * 0.89f, w, h * 0.06f),
            "T H E  M I D N I G H T  C O L L E C T I O N",
            small
        );
    }
}
