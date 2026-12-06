using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LessonBoard : MonoBehaviour
{
    [Header("Lesson Information")]
    public int lessonNumber = 0;
    public string lessonTitle = "Lesson Title";

    [TextArea(2, 5)]
    public string lessonDescription = "Lesson description";

    public string[] objectives =
    {
        "Objective 1",
        "Objective 2",
        "Objective 3"
    };

    [Header("UI References")]
    public TMP_Text lessonNumberText;
    public TMP_Text lessonTitleText;
    public TMP_Text lessonDescriptionText;
    public TMP_Text objectivesText;
    public TMP_Text progressText;
    public Slider progressBar;

    [Header("Audio")]
    public AudioSource objectiveCompleteSound;

    private int completedObjectives = 0;

    void Start()
    {
        UpdateBoard();
        ResetProgress();
    }

    public void UpdateBoard()
    {
        lessonNumberText.text = $"LESSON {lessonNumber:00}";
        lessonTitleText.text = lessonTitle;
        lessonDescriptionText.text = lessonDescription;

        objectivesText.text = "";

        for (int i = 0; i < objectives.Length; i++)
        {
            objectivesText.text += $"{i + 1}. {objectives[i]}\n";
        }
    }


    public void CompleteObjective()
    {
        if (completedObjectives >= objectives.Length)
            return;

        completedObjectives++;

        UpdateProgress();

        if (objectiveCompleteSound != null)
        {
            objectiveCompleteSound.Play();
        }
    }


    public void ResetProgress()
    {
        completedObjectives = 0;
        UpdateProgress();
    }

    void UpdateProgress()
    {
        progressText.text =
            $"Progress: {completedObjectives} / {objectives.Length}";

        progressBar.maxValue = Mathf.Max(1, objectives.Length);
        progressBar.value = completedObjectives;
    }
}