using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Step-by-step "how to" panel for a lesson scene. Builds a world-space board next to the
/// lesson board with Back / Next buttons. Add it to any lesson scene and pick a preset
/// (Court, Serving, Wall) or choose Custom and type your own steps in the Inspector.
/// </summary>
public class LessonTutorialPanel : MonoBehaviour
{
    public enum Preset { Court, Serving, Wall, Custom }

    [Header("Content")]
    public Preset preset = Preset.Court;
    public string customTitle = "HOW IT WORKS";
    [Tooltip("Used when Preset = Custom. Format: \"Step title|Step description\"")]
    public string[] customSteps;

    [Header("Placement")]
    [Tooltip("Leave empty to use the canvas of the LessonBoard in this scene.")]
    public Canvas referenceCanvas;
    public Vector2 panelSize = new Vector2(900f, 680f);
    [Tooltip("Gap between the lesson board and this panel, in canvas units.")]
    public float gap = 60f;
    [Tooltip("Extra offset from the default spot beside the board (canvas units).")]
    public Vector2 extraOffset = Vector2.zero;

    [Header("Optional")]
    [Tooltip("Right controller: A = Next, B = Back.")]
    public bool useControllerButtons = false;

    private static readonly Color PanelColor = new Color32(20, 28, 40, 235);
    private static readonly Color AccentColor = new Color32(74, 222, 128, 255);
    private static readonly Color ButtonColor = new Color32(100, 139, 76, 255);
    private static readonly Color ButtonDisabled = new Color32(90, 90, 90, 255);

    private string title;
    private string[] stepTitles;
    private string[] stepBodies;

    private int index;
    private TMP_Text headerText, counterText, stepTitleText, stepBodyText, backLabel, nextLabel;
    private Button backButton, nextButton;
    private TMP_Text fontSource;

    private void Start()
    {
        LoadContent();

        if (stepTitles.Length == 0)
        {
            Debug.LogWarning("LessonTutorialPanel: no steps to show.", this);
            return;
        }

        if (!BuildPanel())
            return;

        ShowStep(0);
    }

    private void Update()
    {
        if (!useControllerButtons || stepTitles == null || stepTitles.Length == 0)
            return;

        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch))
            Next();
        else if (OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.RTouch))
            Back();
    }

    // ------------------------------------------------------------ content
    private void LoadContent()
    {
        string[] raw;

        switch (preset)
        {
            case Preset.Serving:
                title = "HOW TO: SERVING";
                raw = new[]
                {
                    "Get your equipment|Pick up a paddle and a ball from the equipment table. Press Start Lesson on the lesson board.",
                    "Enter the serving zone|Walk into the yellow serving zone behind the baseline. You need both the paddle and the ball in your hands, and you must be standing in the zone to start.",
                    "Know the target|A highlighted target area shows where your serve must land: the diagonal service court on the far side of the net.",
                    "Hit a practice serve|Drop the ball and hit it with your paddle so it crosses the net and bounces inside the target. The first one is a practice serve.",
                    "Land 5 good serves|Keep serving from the zone. Each serve that bounces inside the target counts. A serve that misses, or a second paddle touch, is invalid and does not count.",
                    "Finish|After 5 successful serves the lesson is complete and your time is shown on the board. Press Reset to try again."
                };
                break;

            case Preset.Wall:
                title = "HOW TO: WALL PRACTICE";
                raw = new[]
                {
                    "Get your equipment|Press Start Lesson. A training ball appears at the equipment table. Grab it and a paddle.",
                    "Stand facing the wall|Stand on the court facing the practice wall with room to swing.",
                    "Hit the wall 5 times|Hit the ball so it reaches the wall. Each wall hit counts toward your first goal.",
                    "Keep a rally going|Now keep the ball in play: wall, bounce, return it again, without letting it get away. Reach 5 in a row.",
                    "Advanced rally|Do the same for 10 in a row. If the rally breaks, the streak resets to zero. Try again.",
                    "Lost the ball?|If the ball rolls away, use the respawn option to get a fresh one at the equipment table."
                };
                break;

            case Preset.Custom:
                title = string.IsNullOrEmpty(customTitle) ? "HOW IT WORKS" : customTitle;
                raw = customSteps ?? new string[0];
                break;

            default: // Court
                title = "HOW TO: COURT POSITIONING";
                raw = new[]
                {
                    "Start the lesson|Press Start Lesson on the lesson board. One area of the court lights up at a time.",
                    "Baseline|Walk to the highlighted baseline, the back boundary of the court, and stay there for a moment.",
                    "Sideline|Move to the highlighted sideline, the side boundary. Balls that land outside it are out.",
                    "The kitchen|Enter the kitchen, the zone next to the net. You may step in, but you cannot volley the ball while standing in it.",
                    "Right and left service courts|Visit the right service court, then the left one. These are where serves must land.",
                    "Finish|When all five areas are done the lesson is complete. Press Reset to practice again."
                };
                break;
        }

        stepTitles = new string[raw.Length];
        stepBodies = new string[raw.Length];

        for (int i = 0; i < raw.Length; i++)
        {
            string[] parts = raw[i].Split(new[] { '|' }, 2);
            stepTitles[i] = parts[0].Trim();
            stepBodies[i] = parts.Length > 1 ? parts[1].Trim() : "";
        }
    }

    // ------------------------------------------------------------ UI
    private bool BuildPanel()
    {
        if (referenceCanvas == null)
        {
            LessonBoard board = FindFirstObjectByType<LessonBoard>(FindObjectsInactive.Include);

            if (board != null)
                referenceCanvas = board.GetComponentInChildren<Canvas>(true);
        }

        if (referenceCanvas == null)
        {
            Debug.LogWarning("LessonTutorialPanel: no lesson board canvas found. Assign Reference Canvas.", this);
            return false;
        }

        RectTransform refRect = referenceCanvas.GetComponent<RectTransform>();
        fontSource = referenceCanvas.GetComponentInChildren<TMP_Text>(true);

        // Sibling of the lesson canvas so it shares its parent's space and works the same way.
        GameObject root = new GameObject("LessonTutorialCanvas", typeof(RectTransform));
        Transform rootT = root.transform;
        rootT.SetParent(refRect.parent, false);
        rootT.localRotation = refRect.localRotation;
        rootT.localScale = refRect.localScale;

        float dx = (refRect.rect.width + panelSize.x) * 0.5f + gap + extraOffset.x;
        float dy = extraOffset.y;

        Vector3 localOffset = refRect.localRotation * new Vector3(
            dx * refRect.localScale.x,
            dy * refRect.localScale.y,
            0f);

        rootT.localPosition = refRect.localPosition + localOffset;

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = referenceCanvas.worldCamera;

        CanvasScaler refScaler = referenceCanvas.GetComponent<CanvasScaler>();
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();

        if (refScaler != null)
        {
            scaler.dynamicPixelsPerUnit = refScaler.dynamicPixelsPerUnit;
            scaler.referencePixelsPerUnit = refScaler.referencePixelsPerUnit;
        }

        root.AddComponent<GraphicRaycaster>();

        RectTransform rect = (RectTransform)rootT;
        rect.sizeDelta = panelSize;

        // Background
        Image bg = new GameObject("Background", typeof(RectTransform)).AddComponent<Image>();
        bg.transform.SetParent(rootT, false);
        bg.color = PanelColor;
        bg.raycastTarget = false;
        Stretch(bg.rectTransform);

        float w = panelSize.x;
        float h = panelSize.y;

        headerText = MakeText("Header", rootT, new Vector2(0f, h * 0.5f - 60f),
            new Vector2(w - 80f, 60f), 40f, FontStyles.Bold, AccentColor);
        headerText.text = title;

        counterText = MakeText("Counter", rootT, new Vector2(0f, h * 0.5f - 115f),
            new Vector2(w - 80f, 40f), 28f, FontStyles.Normal, new Color32(170, 180, 195, 255));

        stepTitleText = MakeText("StepTitle", rootT, new Vector2(0f, h * 0.5f - 190f),
            new Vector2(w - 100f, 70f), 46f, FontStyles.Bold, Color.white);

        stepBodyText = MakeText("StepBody", rootT, new Vector2(0f, 10f),
            new Vector2(w - 120f, 280f), 34f, FontStyles.Normal, Color.white);
        stepBodyText.alignment = TextAlignmentOptions.Top;

        backButton = MakeButton("BackButton", rootT, new Vector2(-w * 0.25f, -h * 0.5f + 70f),
            new Vector2(w * 0.4f, 80f), "< Back", out backLabel);
        nextButton = MakeButton("NextButton", rootT, new Vector2(w * 0.25f, -h * 0.5f + 70f),
            new Vector2(w * 0.4f, 80f), "Next >", out nextLabel);

        backButton.onClick.AddListener(Back);
        nextButton.onClick.AddListener(Next);

        return true;
    }

    private TMP_Text MakeText(string name, Transform parent, Vector2 pos, Vector2 size,
        float fontSize, FontStyles style, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();

        if (fontSource != null)
        {
            t.font = fontSource.font;
            t.fontSharedMaterial = fontSource.fontSharedMaterial;
        }

        t.fontSize = fontSize;
        t.fontStyle = style;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;

        RectTransform r = t.rectTransform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;

        return t;
    }

    private Button MakeButton(string name, Transform parent, Vector2 pos, Vector2 size,
        string label, out TMP_Text labelText)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        Image img = go.AddComponent<Image>();
        img.color = Color.white;

        Button b = go.AddComponent<Button>();
        b.targetGraphic = img;

        ColorBlock c = b.colors;
        c.normalColor = ButtonColor;
        c.highlightedColor = new Color32(124, 167, 96, 255);
        c.pressedColor = new Color32(73, 102, 55, 255);
        c.selectedColor = ButtonColor;
        c.disabledColor = ButtonDisabled;
        b.colors = c;

        RectTransform r = (RectTransform)go.transform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;

        labelText = MakeText("Label", go.transform, Vector2.zero, size, 36f, FontStyles.Bold, Color.white);
        labelText.text = label;
        Stretch(labelText.rectTransform);

        return b;
    }

    private static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    // ------------------------------------------------------------ navigation
    public void Next()
    {
        if (stepTitles == null || stepTitles.Length == 0)
            return;

        // On the last step, Next becomes "Start over".
        ShowStep(index >= stepTitles.Length - 1 ? 0 : index + 1);
    }

    public void Back()
    {
        if (stepTitles == null || stepTitles.Length == 0)
            return;

        ShowStep(Mathf.Max(0, index - 1));
    }

    private void ShowStep(int i)
    {
        index = Mathf.Clamp(i, 0, stepTitles.Length - 1);

        counterText.text = $"Step {index + 1} of {stepTitles.Length}";
        stepTitleText.text = stepTitles[index];
        stepBodyText.text = stepBodies[index];

        backButton.interactable = index > 0;
        nextLabel.text = index >= stepTitles.Length - 1 ? "Start over" : "Next >";
    }
}