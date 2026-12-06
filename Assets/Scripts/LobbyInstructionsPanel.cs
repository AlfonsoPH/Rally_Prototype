using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Floating "Welcome to Rally" controls panel for the lobby. Built entirely from code at
/// runtime as a world-space canvas, coloured from the Lobby materials. A "Got it" button hides
/// it and a small "?" button brings it back.
/// </summary>
public class LobbyInstructionsPanel : MonoBehaviour
{
    [Header("Placement (world space)")]
    public Vector3 position = new Vector3(0f, 1.5f, -1.2f);
    [Tooltip("Rotation around Y in degrees. 0 faces a player standing at -Z looking toward +Z.")]
    public float yaw = 0f;
    [Tooltip("Metres per canvas unit. 0.001 = 0.9 m wide panel.")]
    public float scale = 0.001f;

    [Header("Colors (Lobby materials)")]
    public Material backgroundMat;   // Lobby_Black
    public Material tileMat;         // Lobby_DarkGray
    public Material titleMat;        // Lobby_White
    public Material bodyMat;         // Lobby_LightGray
    public Material accentMat;       // Lobby_LimeGreen
    public Material buttonMat;       // Lobby_CourtGreen
    public Material dividerMat;      // Lobby_DarkGray

    [Header("Behaviour")]
    [Tooltip("Stay hidden when returning to the lobby from a lesson after pressing Got it.")]
    public bool rememberDismissed = true;

    private static bool dismissed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { dismissed = false; }

    private const float W = 900f;
    private const float H = 680f;

    private GameObject panel;
    private GameObject helpButton;
    private Sprite roundedSprite;
    private Sprite circleSprite;
    private TMP_Text fontSource;

    private Color black, darkGray, white, lightGray, lime, green;

    private void Start()
    {
        ResolveColors();
        roundedSprite = MakeRoundedSprite(64, 14);
        circleSprite = MakeCircleSprite(64);
        Build();

        bool hide = rememberDismissed && dismissed;
        panel.SetActive(!hide);
        helpButton.SetActive(hide);
    }

    // ------------------------------------------------------------ colors
    private static Color FromMat(Material m, Color fallback)
    {
        if (m == null) return fallback;
        if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
        if (m.HasProperty("_Color")) return m.GetColor("_Color");
        return fallback;
    }

    private void ResolveColors()
    {
        black = FromMat(backgroundMat, new Color(0.125f, 0.129f, 0.141f));
        darkGray = FromMat(tileMat, new Color(0.204f, 0.212f, 0.220f));
        white = FromMat(titleMat, Color.white);
        lightGray = FromMat(bodyMat, new Color(0.820f, 0.835f, 0.859f));
        lime = FromMat(accentMat, new Color(0.639f, 0.902f, 0.208f));
        green = FromMat(buttonMat, new Color(0.392f, 0.545f, 0.298f));
    }

    // ------------------------------------------------------------ build
    private void Build()
    {
        GameObject root = new GameObject("LobbyInstructionsCanvas", typeof(RectTransform));
        root.transform.SetParent(transform, false);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        root.transform.localScale = Vector3.one * scale;

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;

        root.AddComponent<GraphicRaycaster>();

        ((RectTransform)root.transform).sizeDelta = new Vector2(W, H);

        // Reuse the font of any existing TMP text in the scene so it matches the lesson boards.
        fontSource = FindFirstObjectByType<TMP_Text>(FindObjectsInactive.Include);

        // ---- main panel
        panel = new GameObject("Panel", typeof(RectTransform));
        panel.transform.SetParent(root.transform, false);
        Stretch((RectTransform)panel.transform);

        Image border = MakeImage("Border", panel.transform, roundedSprite, darkGray, Vector2.zero, new Vector2(W, H));
        Image bg = MakeImage("Background", panel.transform, roundedSprite, black, Vector2.zero, new Vector2(W - 8f, H - 8f));
        border.raycastTarget = false;
        bg.raycastTarget = false;

        string accentHex = ColorUtility.ToHtmlStringRGB(lime);
        TMP_Text title = MakeText("Title", panel.transform, new Vector2(0f, 275f), new Vector2(W - 80f, 70f),
            52f, FontStyles.Bold, white, TextAlignmentOptions.Center);
        title.text = $"WELCOME TO <color=#{accentHex}>RALLY</color>";

        TMP_Text sub = MakeText("Subtitle", panel.transform, new Vector2(0f, 222f), new Vector2(W - 80f, 40f),
            28f, FontStyles.Normal, lightGray, TextAlignmentOptions.Center);
        sub.text = "Learn the controls before entering the court.";

        MakeDivider(panel.transform, 182f);

        string[,] rows =
        {
            { "Grab paddle", "Press either controller's grip button near the paddle." },
            { "Release paddle", "Press the grip button again." },
            { "Grab ball", "Pick up a ball from the table with the grip button." },
            { "Move around", "Use the joysticks to move." },
            { "Interact with buttons", "Point your controller ray and press the trigger." },
        };

        for (int i = 0; i < rows.GetLength(0); i++)
            MakeRow(panel.transform, i, 135f - i * 72f, rows[i, 0], rows[i, 1]);

        MakeDivider(panel.transform, -232f);

        TMP_Text footer = MakeText("Footer", panel.transform, new Vector2(0f, -268f), new Vector2(W - 80f, 44f),
            32f, FontStyles.Bold, lime, TextAlignmentOptions.Center);
        footer.text = "Choose a lesson to begin.";

        Button gotIt = MakeButton("GotItButton", panel.transform, new Vector2(0f, -314f), new Vector2(260f, 50f),
            "Got it", 30f);
        gotIt.onClick.AddListener(Hide);

        // ---- small help button, shown while the panel is hidden
        helpButton = new GameObject("HelpButton", typeof(RectTransform));
        helpButton.transform.SetParent(root.transform, false);
        Stretch((RectTransform)helpButton.transform);

        Button help = MakeButton("Help", helpButton.transform, new Vector2(0f, -250f), new Vector2(110f, 110f),
            "?", 64f);
        help.GetComponent<Image>().sprite = circleSprite;
        help.GetComponent<Image>().type = Image.Type.Simple;
        help.onClick.AddListener(Show);
    }

    private void MakeRow(Transform parent, int index, float y, string heading, string body)
    {
        // Icon tile
        Image tile = MakeImage("IconTile" + index, parent, roundedSprite, darkGray, new Vector2(-380f, y), new Vector2(60f, 60f));
        tile.raycastTarget = false;
        BuildIcon(index, tile.transform);

        TMP_Text h = MakeText("RowTitle" + index, parent, new Vector2(35f, y + 15f), new Vector2(740f, 36f),
            32f, FontStyles.Bold, white, TextAlignmentOptions.Left);
        h.text = heading;

        TMP_Text b = MakeText("RowBody" + index, parent, new Vector2(35f, y - 16f), new Vector2(740f, 32f),
            24f, FontStyles.Normal, lightGray, TextAlignmentOptions.Left);
        b.text = body;
    }

    // Simple shape icons (no image files needed).
    private void BuildIcon(int index, Transform tile)
    {
        switch (index)
        {
            case 0: // paddle
                Paddle(tile, lime, 0f);
                break;
            case 1: // paddle tilted, lighter = let go
                Paddle(tile, lightGray, -40f);
                break;
            case 2: // ball
                Shape(tile, circleSprite, lime, Vector2.zero, new Vector2(30f, 30f), 0f);
                break;
            case 3: // plus / move
                Shape(tile, null, lime, Vector2.zero, new Vector2(34f, 8f), 0f);
                Shape(tile, null, lime, Vector2.zero, new Vector2(8f, 34f), 0f);
                break;
            default: // pointer ring + dot
                Shape(tile, circleSprite, lime, Vector2.zero, new Vector2(34f, 34f), 0f);
                Shape(tile, circleSprite, darkGray, Vector2.zero, new Vector2(22f, 22f), 0f);
                Shape(tile, circleSprite, lime, Vector2.zero, new Vector2(10f, 10f), 0f);
                break;
        }
    }

    private void Paddle(Transform tile, Color c, float angle)
    {
        GameObject holder = new GameObject("Paddle", typeof(RectTransform));
        holder.transform.SetParent(tile, false);
        RectTransform r = (RectTransform)holder.transform;
        r.sizeDelta = new Vector2(60f, 60f);
        r.localRotation = Quaternion.Euler(0f, 0f, angle);

        Shape(holder.transform, circleSprite, c, new Vector2(0f, 7f), new Vector2(26f, 26f), 0f);
        Shape(holder.transform, null, c, new Vector2(0f, -14f), new Vector2(8f, 18f), 0f);
    }

    private Image Shape(Transform parent, Sprite sprite, Color c, Vector2 pos, Vector2 size, float angle)
    {
        Image img = MakeImage("Shape", parent, sprite, c, pos, size);
        img.raycastTarget = false;
        img.rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);
        return img;
    }

    private void MakeDivider(Transform parent, float y)
    {
        Image d = MakeImage("Divider", parent, null, darkGray, new Vector2(0f, y), new Vector2(W - 70f, 3f));
        d.raycastTarget = false;
    }

    // ------------------------------------------------------------ UI helpers
    private static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    private Image MakeImage(string name, Transform parent, Sprite sprite, Color color, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        Image img = go.AddComponent<Image>();
        img.color = color;

        if (sprite != null)
        {
            img.sprite = sprite;
            img.type = sprite == roundedSprite ? Image.Type.Sliced : Image.Type.Simple;
        }

        RectTransform r = img.rectTransform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        return img;
    }

    private TMP_Text MakeText(string name, Transform parent, Vector2 pos, Vector2 size, float fontSize,
        FontStyles style, Color color, TextAlignmentOptions align)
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
        t.alignment = align;
        t.richText = true;
        t.raycastTarget = false;
        t.overflowMode = TextOverflowModes.Overflow;

        RectTransform r = t.rectTransform;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        return t;
    }

    private Button MakeButton(string name, Transform parent, Vector2 pos, Vector2 size, string label, float fontSize)
    {
        Image img = MakeImage(name, parent, roundedSprite, Color.white, pos, size);

        Button b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;

        ColorBlock c = b.colors;
        c.normalColor = green;
        c.highlightedColor = Color.Lerp(green, lime, 0.35f);
        c.pressedColor = Color.Lerp(green, black, 0.35f);
        c.selectedColor = green;
        c.colorMultiplier = 1f;
        b.colors = c;

        TMP_Text t = MakeText("Label", img.transform, Vector2.zero, size, fontSize, FontStyles.Bold, white,
            TextAlignmentOptions.Center);
        t.text = label;
        Stretch(t.rectTransform);

        return b;
    }

    // ------------------------------------------------------------ actions
    public void Hide()
    {
        dismissed = true;
        panel.SetActive(false);
        helpButton.SetActive(true);
    }

    public void Show()
    {
        dismissed = false;
        panel.SetActive(true);
        helpButton.SetActive(false);
    }

    // ------------------------------------------------------------ procedural sprites
    private static Sprite MakeCircleSprite(int size)
    {
        Texture2D tex = NewTexture(size);
        float r = size * 0.5f;

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
            }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite MakeRoundedSprite(int size, int radius)
    {
        Texture2D tex = NewTexture(size);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(radius - d)));
            }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    private static Texture2D NewTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        return tex;
    }
}