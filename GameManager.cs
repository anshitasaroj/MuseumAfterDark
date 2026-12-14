using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float timeRemaining = 900f;
    public int totalClues = 3;

    private int mission = 1;
    private bool gameWon;
    private bool gameLost;
    private bool journalOpen;
    private bool puzzleOpen;

    private string enteredCode = "";
    private string message = "";
    private float messageTimer;

    private Transform player;
    private PlayerMovement movement;

    private HashSet<string> discoveredClues = new HashSet<string>();
    private HashSet<string> discoveredPillars = new HashSet<string>();
    private List<string> journal = new List<string>();
    private Dictionary<Light, bool> museumLights =
        new Dictionary<Light, bool>();

    private bool noteFound;
    public AudioClip powerFailureSound;
public AudioClip correctAnswerSound;
public AudioClip wrongAnswerSound;

private AudioSource soundSource;
    private Color normalAmbient;
private float normalReflection;

    private Vector2 journalScroll;

    private Color gold = new Color(0.84f, 0.72f, 0.47f);

    void Awake()
    {
        Instance = this;
        soundSource = GetComponent<AudioSource>();
        normalAmbient = RenderSettings.ambientLight;
normalReflection = RenderSettings.reflectionIntensity;
        timeRemaining = 900f;

        GameObject p = GameObject.Find("Player");
        player = p.transform;
        movement = p.GetComponent<PlayerMovement>();

        foreach (Light light in FindObjectsByType<Light>(
            FindObjectsSortMode.None))
        {
            if (!light.transform.IsChildOf(player))
                museumLights.Add(light, light.enabled);
        }
    }

    void Start()
    {
        ShowMessage("MIDNIGHT: Investigate the unusual activity.");
    }

    void Update()
    {
        if (gameWon || gameLost) return;

        timeRemaining -= Time.deltaTime;

        if (messageTimer > 0)
            messageTimer -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            gameLost = true;
            EndGame();
            return;
        }

        if (Keyboard.current == null) return;

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            journalOpen = !journalOpen;
            UpdateCursor();
        }

        if (journalOpen || puzzleOpen) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (mission == 2 && Near("Coffin"))
            {
                AddJournal("COFFIN: The four digits must satisfy every artifact inscription.");
                mission = 3;
                ShowMessage("Find the security computer.");
            }
            else if (mission >= 3 && Near("CuratorNote") && !noteFound)
            {
                noteFound = true;

                AddJournal("CURATOR NOTE: When the clock strikes three, every letter must retreat as many places as the hour.");

                ShowMessage("Curator's note discovered. Press J to read.");
            }
            else if ((mission == 3 || mission == 4) && Near("Monitor"))
            {
                OpenPuzzle();
            }
            else if (mission == 5)
            {
                if (Near("SunPillar"))
                    DiscoverPillar("Sun", 13);

                else if (Near("MoonPillar"))
                    DiscoverPillar("Moon", 8);

                else if (Near("StarPillar"))
                    DiscoverPillar("Star", 21);

                else if (Near("EyePillar"))
                    DiscoverPillar("Eye", 5);

                else if (Near("RitualAltar"))
                {
                    if (discoveredPillars.Count == 4)
                        OpenPuzzle();
                    else
                        ShowMessage("Discover all four ceremonial inscriptions first.");
                }
            }
        }
    }

    bool Near(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj == null || player == null)
            return false;

        return Vector3.Distance(
            player.position,
            obj.transform.position
        ) < 2.8f;
    }

    void AddJournal(string entry)
    {
        if (!journal.Contains(entry))
            journal.Add(entry);
    }

    public void CollectClue(string artifactName)
    {
        if (!isActiveAndEnabled || gameWon ||
            gameLost || mission != 1 ||
            journalOpen || puzzleOpen)
            return;

        if (!discoveredClues.Add(artifactName))
            return;

        foreach (ArtifactInteraction artifact in
            FindObjectsByType<ArtifactInteraction>(
                FindObjectsSortMode.None))
        {
            if (artifact.artifactName == artifactName)
                AddJournal(artifactName + ": " + artifact.clue);
        }

        if (discoveredClues.Count >= totalClues)
        {
            mission = 2;
            soundSource.PlayOneShot(powerFailureSound);
            RenderSettings.ambientLight = new Color(0.025f, 0.025f, 0.025f);
RenderSettings.reflectionIntensity = 0f;

            foreach (var entry in museumLights)
            {
                if (entry.Key != null)
                    entry.Key.enabled = false;
            }

            foreach (ArtifactInteraction artifact in
                FindObjectsByType<ArtifactInteraction>(
                    FindObjectsSortMode.None))
            {
                artifact.enabled = false;
            }

            ShowMessage("POWER FAILURE! Investigate the Egyptian coffin.");
        }
    }

    void DiscoverPillar(string symbol, int number)
    {
        discoveredPillars.Add(symbol);

        AddJournal(symbol.ToUpper() +
            " INSCRIPTION: " + number);

        ShowMessage(symbol + " inscription: " +
            number + ". Recorded in journal.");
    }

    void ShowMessage(string text)
    {
        message = text;
        messageTimer = 10f;
    }

    void UpdateCursor()
    {
        bool open = journalOpen || puzzleOpen;

        movement.enabled = !open;

        Cursor.lockState = open
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = open;
    }

    void OpenPuzzle()
    {
        enteredCode = "";
        puzzleOpen = true;
        UpdateCursor();
    }

    void ClosePuzzle()
    {
        puzzleOpen = false;
        UpdateCursor();
    }

    void SubmitCode()
    {
        string answer = enteredCode.Trim().ToUpperInvariant();

        if (mission == 3 && answer == "6743")
        {
            foreach (var entry in museumLights)
            {
                if (entry.Key != null)
                    entry.Key.enabled = entry.Value;
            }

            mission = 4;
            soundSource.PlayOneShot(correctAnswerSound);
            RenderSettings.ambientLight = normalAmbient;
RenderSettings.reflectionIntensity = normalReflection;

            AddJournal("ENCRYPTED FILE 017: VKDGRZ");

            ClosePuzzle();

            ShowMessage("Power restored. An encrypted file has been discovered.");
        }
        else if (mission == 4 && answer == "SHADOW")
        {
            mission = 5;
            soundSource.PlayOneShot(correctAnswerSound);

            AddJournal("RITUAL: Subtract the watcher from the ruler of daylight.");

            AddJournal("RITUAL: Divide the guide of lost travellers by three.");

            AddJournal("RITUAL: Find the difference between the ruler of daylight and the guardian of night.");

            AddJournal("RITUAL: Add the guardian of night to the watcher, then retain only the final digit.");

            ClosePuzzle();

            ShowMessage("Forbidden Vault instructions unlocked.");
        }
        else if (mission == 5 && answer == "8753")
        {
            gameWon = true;
            soundSource.PlayOneShot(correctAnswerSound);
            EndGame();
        }
        else
        {
            timeRemaining = Mathf.Max(0, timeRemaining - 30f);
            soundSource.PlayOneShot(wrongAnswerSound);

            enteredCode = "";

            ShowMessage("INCORRECT ANSWER. 30 seconds lost.");
        }
    }

    string Objective()
    {
        switch (mission)
        {
            case 1:
                return "Investigate all three cursed artifacts.";

            case 2:
                return "Power failure: Investigate the Egyptian coffin.";

            case 3:
                return "Deduce the security code and restore power.";

            case 4:
                return "Find the curator's note and decrypt the hidden file.";

            case 5:
                return "Explore the Forbidden Vault and complete the ritual.";

            default:
                return "";
        }
    }

    string InteractionPrompt()
    {
        if (mission == 2 && Near("Coffin"))
            return "Press E to inspect coffin";

        if (mission >= 3 && Near("CuratorNote") && !noteFound)
            return "Press E to read mysterious note";

        if ((mission == 3 || mission == 4) && Near("Monitor"))
            return "Press E to access security computer";

        if (mission == 5)
        {
            if (Near("SunPillar") || Near("MoonPillar") ||
                Near("StarPillar") || Near("EyePillar"))
                return "Press E to inspect inscription";

            if (Near("RitualAltar"))
                return "Press E to initiate ritual";
        }

        return "";
    }

    void EndGame()
    {
        puzzleOpen = false;
        journalOpen = false;

        movement.enabled = false;

        foreach (ArtifactInteraction artifact in
            FindObjectsByType<ArtifactInteraction>(
                FindObjectsSortMode.None))
        {
            artifact.enabled = false;
        }

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Background(float w, float h)
    {
        GUI.color = new Color(0.025f, 0.025f, 0.03f, 0.98f);

        GUI.DrawTexture(
            new Rect(0, 0, w, h),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;
    }

    void OnGUI()
    {
        float w = Screen.width;
        float h = Screen.height;

        GUIStyle text = new GUIStyle(GUI.skin.label);
        text.fontSize = 18;
        text.normal.textColor = gold;
        text.wordWrap = true;

        GUIStyle center = new GUIStyle(text);
        center.alignment = TextAnchor.MiddleCenter;

        GUIStyle title = new GUIStyle(center);
        title.fontSize = Mathf.RoundToInt(h * 0.055f);
        title.fontStyle = FontStyle.Bold;

        GUIStyle button = new GUIStyle(GUI.skin.button);
        button.fontSize = 18;
        button.normal.textColor = gold;

        if (gameWon || gameLost)
        {
            Background(w, h);

            GUI.Label(new Rect(0, h * 0.18f, w, h * 0.15f),
                gameWon ? "CURSE SEALED" : "MISSION FAILED",
                title);

            GUI.Label(new Rect(0, h * 0.38f, w, 80),
                gameWon
                ? "The museum is safe. You survived the night."
                : "The curse has escaped the museum.",
                center);

            if (GUI.Button(new Rect(w / 2 - 150,
                h * 0.60f, 300, 50),
                "RETURN TO MAIN MENU", button))
            {
                Time.timeScale = 1f;

                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().name);
            }

            if (GUI.Button(new Rect(w / 2 - 150,
                h * 0.73f, 300, 50),
                "EXIT GAME", button))
                Application.Quit();

            return;
        }
GUI.color = new Color(0f, 0f, 0f, 0.8f);

GUI.DrawTexture(new Rect(10, 10, w * 0.67f, 145), Texture2D.whiteTexture);

GUI.DrawTexture(new Rect(w - 180, 10, 170, 85), Texture2D.whiteTexture);

GUI.color = Color.white;
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        GUI.Label(new Rect(20, 15, 250, 35),
            "MISSION " + mission + "/5", text);

        GUI.Label(new Rect(20, 50, w * 0.65f, 70),
            Objective(), text);

        GUI.Label(new Rect(w - 165, 15, 160, 35),
            "TIME: " + minutes.ToString("00") +
            ":" + seconds.ToString("00"), text);

        GUI.Label(new Rect(w - 165, 50, 160, 35),
            "[J] Journal", text);

        if (mission == 1)
            GUI.Label(new Rect(20, 115, 300, 35),
                "Clues: " + discoveredClues.Count +
                "/" + totalClues, text);

        if (mission == 5)
            GUI.Label(new Rect(20, 115, 300, 35),
                "Inscriptions: " +
                discoveredPillars.Count + "/4", text);

        if (!journalOpen && !puzzleOpen)
        {
            GUI.Label(new Rect(0, h * 0.73f, w, 50),
                InteractionPrompt(), center);

            if (messageTimer > 0)
            {
                GUI.Box(new Rect(w * 0.1f, h * 0.85f,
                    w * 0.8f, h * 0.12f), "");

                GUI.Label(new Rect(w * 0.12f, h * 0.85f,
                    w * 0.76f, h * 0.12f),
                    message, center);
            }
        }

        if (journalOpen)
        {
            GUI.depth = -20;
            Background(w, h);

            GUI.Label(new Rect(0, h * 0.04f,
                w, h * 0.12f),
                "INVESTIGATION JOURNAL", title);

            GUILayout.BeginArea(new Rect(w * 0.1f,
                h * 0.18f, w * 0.8f, h * 0.60f));

            journalScroll = GUILayout.BeginScrollView(journalScroll);

            if (journal.Count == 0)
                GUILayout.Label("No clues discovered yet.", text);

            foreach (string entry in journal)
            {
                GUILayout.Label(entry, text);
                GUILayout.Space(18);
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();

            if (GUI.Button(new Rect(w / 2 - 125,
                h * 0.85f, 250, 45),
                "CLOSE JOURNAL", button))
            {
                journalOpen = false;
                UpdateCursor();
            }

            return;
        }

        if (puzzleOpen)
        {
            Background(w, h);

            string heading = mission == 3
                ? "SECURITY SYSTEM"
                : mission == 4
                ? "ENCRYPTED FILE 017"
                : "THE FORBIDDEN RITUAL";

            string instructions = mission == 3
                ? "Enter the four-digit security code."
                : mission == 4
                ? "Decrypt the following message:\n\nV K D G R Z"
                : "Enter the four-digit ritual code.";

            GUI.Label(new Rect(0, h * 0.08f,
                w, h * 0.15f), heading, title);

            GUI.Label(new Rect(w * 0.1f, h * 0.25f,
                w * 0.8f, h * 0.18f),
                instructions, center);

            GUIStyle input = new GUIStyle(GUI.skin.textField);
            input.fontSize = 28;
            input.alignment = TextAnchor.MiddleCenter;

            enteredCode = GUI.TextField(
                new Rect(w / 2 - 125, h * 0.46f, 250, 50),
                enteredCode,
                mission == 4 ? 6 : 4,
                input);

            if (GUI.Button(new Rect(w / 2 - 125,
                h * 0.58f, 250, 45),
                "SUBMIT ANSWER", button))
                SubmitCode();

            if (GUI.Button(new Rect(w / 2 - 125,
                h * 0.69f, 250, 45),
                "VIEW JOURNAL", button))
            {
                journalOpen = true;
                UpdateCursor();
            }

            if (GUI.Button(new Rect(w / 2 - 125,
                h * 0.80f, 250, 40),
                "BACK", button))
                ClosePuzzle();

            if (messageTimer > 0 &&
                message.StartsWith("INCORRECT"))
                GUI.Label(new Rect(0, h * 0.90f,
                    w, 40), message, center);
        }
    }
}