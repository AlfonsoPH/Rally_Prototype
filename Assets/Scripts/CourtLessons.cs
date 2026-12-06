
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CourtLesson : MonoBehaviour
{
    [Header("Player")]
    public Transform playerHead;

    [Header("Court Zones")]
    public BoxCollider baselineZone;
    public BoxCollider sidelineZone;
    public BoxCollider kitchenZone;
    public BoxCollider rightServiceZone;
    public BoxCollider leftServiceZone;

    [Header("Lesson Board")]
    public TMP_Text objective1;
    public TMP_Text objective2;
    public TMP_Text objective3;
    public TMP_Text feedbackText;
    public TMP_Text progressText;
    public Slider progressBar;

    [Header("Audio")]
    public AudioSource objectiveCompleteSound;

    public AudioSource lessonCompleteSound;
    public float completionSoundDelay = 1f;

    [Header("Settings")]
    public float requiredStayTime = 1.5f;
    public Color pendingColor = Color.white;
    public Color completedColor = Color.green;

    private BoxCollider[] zones;
    private int currentStep;
    private bool lessonActive;
    private float stayTimer;

    private string[] instructions =
    {
        "Move to the highlighted baseline.",
        "Move to the highlighted sideline.",
        "Enter the kitchen. Volleying is not allowed here.",
        "Move to the right service court.",
        "Move to the left service court."
    };

    private string[] explanations =
    {
        "The baseline marks the back boundary.",
        "The sideline marks the side boundary.",
        "You may enter the kitchen, but cannot volley here.",
        "This is the right service court.",
        "This is the left service court."
    };

    void Start()
    {
        zones = new BoxCollider[]
        {
            baselineZone,
            sidelineZone,
            kitchenZone,
            rightServiceZone,
            leftServiceZone
        };

        ResetLesson();
    }

    void Update()
    {
        if (!lessonActive || currentStep >= zones.Length)
            return;

        Bounds bounds = zones[currentStep].bounds;
        Vector3 position = playerHead.position;

        bool insideZone =
            position.x >= bounds.min.x &&
            position.x <= bounds.max.x &&
            position.z >= bounds.min.z &&
            position.z <= bounds.max.z;

        if (insideZone)
        {
            stayTimer += Time.deltaTime;

            feedbackText.text =
                explanations[currentStep] +
                "\nStay in the zone...";

            if (stayTimer >= requiredStayTime)
                CompleteStep();
        }
        else
        {
            stayTimer = 0f;
            feedbackText.text = instructions[currentStep];
        }
    }

    public void StartLesson()
    {
        ResetLesson();

        lessonActive = true;
        ShowCurrentZone();

        feedbackText.text = instructions[currentStep];
    }

    public void ResetLesson()
    {
        if (lessonCompleteSound != null)
        {
            lessonCompleteSound.Stop();
        }

        StopAllCoroutines();

        lessonActive = false;
        currentStep = 0;
        stayTimer = 0f;

        HideAllZones();

        objective1.text = "Identify court boundaries (0/2)";
        objective2.text = "Identify the kitchen";
        objective3.text = "Learn court positioning (0/2)";

        objective1.color = pendingColor;
        objective2.color = pendingColor;
        objective3.color = pendingColor;

        progressBar.minValue = 0;
        progressBar.maxValue = 3;
        progressBar.value = 0;

        progressText.text = "0%";
        feedbackText.text = "Press Start to begin.";
    }


    void CompleteStep()
    {
        zones[currentStep].gameObject.SetActive(false);

        string explanation = explanations[currentStep];

        currentStep++;
        stayTimer = 0f;

        UpdateObjectives();

        // Play only when a full objective is completed.
        if (currentStep == 2 ||
            currentStep == 3 ||
            currentStep == 5)
        {
            if (objectiveCompleteSound != null)
            {
                objectiveCompleteSound.Play();
            }
        }

        lessonActive = false;

        if (currentStep >= zones.Length)
        {
            CompleteLesson();
            return;
        }

        feedbackText.text = explanation;

        StartCoroutine(NextZone());
    }


    System.Collections.IEnumerator NextZone()
    {
        yield return new WaitForSeconds(2f);

        ShowCurrentZone();

        feedbackText.text = instructions[currentStep];
        lessonActive = true;
    }

    void UpdateObjectives()
    {
        int completedObjectives = 0;

        objective1.text =
            "Identify court boundaries (" +
            Mathf.Min(currentStep, 2) + "/2)";

        if (currentStep >= 2)
        {
            objective1.color = completedColor;
            completedObjectives++;
        }

        if (currentStep >= 3)
        {
            objective2.color = completedColor;
            completedObjectives++;
        }

        objective3.text =
            "Learn court positioning (" +
            Mathf.Clamp(currentStep - 3, 0, 2) + "/2)";

        if (currentStep >= 5)
        {
            objective3.color = completedColor;
            completedObjectives++;
        }

        progressBar.value = completedObjectives;

        progressText.text =
            Mathf.RoundToInt(
                completedObjectives / 3f * 100f
            ) + "%";
    }

    void ShowCurrentZone()
    {
        HideAllZones();

        if (currentStep < zones.Length)
            zones[currentStep].gameObject.SetActive(true);
    }

    void HideAllZones()
    {
        foreach (BoxCollider zone in zones)
            zone.gameObject.SetActive(false);
    }


    void CompleteLesson()
    {
        lessonActive = false;

        HideAllZones();

        feedbackText.text =
            "Lesson Complete!\n" +
            "You have learned the court fundamentals.";

        if (lessonCompleteSound != null)
        {
            lessonCompleteSound.PlayDelayed(
                completionSoundDelay
            );
        }
    }

}
