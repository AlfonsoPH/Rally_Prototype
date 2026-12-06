using UnityEngine;
using TMPro;
using System.Collections;

public class ServiceLesson : MonoBehaviour
{
    public LessonBoard lessonBoard;
    public GameObject servingZone;
    public GameObject targetZone;
    public TMP_Text feedbackText;

    [Header("Objectives")]
    public TMP_Text objectivesText;

    [Header("Objective Texts")]
    public TMP_Text objective1;
    public TMP_Text objective2;
    public TMP_Text objective3;

    [Header("Objective Colors")]
    public Color incompleteColor = Color.white;
    public Color completedColor = Color.green;

    public int requiredServes = 5;

    [Header("Lesson Completion Audio")]
    public AudioSource lessonCompleteSound;
    public float completionSoundDelay = 1f;

    [Header("Serve Feedback Audio")]
    public AudioSource validServeSound;
    public AudioSource invalidServeSound;


    [Header("Target Zone Feedback")]
    public Renderer targetZoneRenderer;

    public Color validZoneColor = Color.green;
    public Color invalidZoneColor = Color.red;

    public float zoneFlashDuration = 1f;

    private Color originalZoneColor;
    private Coroutine zoneFlashCoroutine;


    private int currentObjective = 0;
    private int successfulServes = 0;

    private bool lessonActive = false;
    private bool equipmentGrabbed = false;
    private bool playerInZone = false;

    private float startTime;

    public int LessonSession { get; private set; }


    void Start()
    {
        if (targetZoneRenderer != null)
        {
            originalZoneColor =
                targetZoneRenderer.material.color;
        }

        ResetLesson();
    }


    private void FlashTargetZone(Color flashColor)
    {
        if (targetZoneRenderer == null)
            return;

        if (zoneFlashCoroutine != null)
        {
            StopCoroutine(zoneFlashCoroutine);
        }

        zoneFlashCoroutine = StartCoroutine(
            FlashZoneRoutine(flashColor)
        );
    }

    private IEnumerator FlashZoneRoutine(Color flashColor)
    {
        flashColor.a = originalZoneColor.a;

        targetZoneRenderer.material.color = flashColor;

        yield return new WaitForSeconds(zoneFlashDuration);

        targetZoneRenderer.material.color =
            originalZoneColor;

        zoneFlashCoroutine = null;
    }


    private void UpdateObjectives()
    {
        if (objectivesText == null)
            return;

        string color1 = currentObjective >= 1
            ? "#00FF00" : "#FFFFFF";

        string color2 = currentObjective >= 2
            ? "#00FF00" : "#FFFFFF";

        string color3 = currentObjective >= 3
            ? "#00FF00" : "#FFFFFF";

        objectivesText.text =
            $"<color={color1}>1. Grab equipment and enter the serving zone</color>\n" +
            $"<color={color2}>2. Perform a successful practice serve</color>\n" +
            $"<color={color3}>3. Complete {requiredServes} successful serves</color>";
    }



    public void StartLesson()
    {
        if (lessonActive) return;

        ResetLesson();

        lessonActive = true;
        startTime = Time.time;

        servingZone.SetActive(true);

        feedbackText.text =
            "Grab equipment and enter the yellow zone.";

        EquipmentGrabbed();
    }


    public void EquipmentGrabbed()
    {
        if (!lessonActive) return;

        equipmentGrabbed =
            ServiceEquipmentTracker.PaddleHeld &&
            ServiceEquipmentTracker.BallHeld;

        CheckFirstObjective();
    }

    public void PlayerInServingZone()
    {
        if (!lessonActive) return;

        playerInZone = true;
        CheckFirstObjective();
    }

    public void PlayerLeftServingZone()
    {
        playerInZone = false;
    }


    private void CheckFirstObjective()
    {
        if (!lessonActive || currentObjective != 0)
            return;

        equipmentGrabbed =
            ServiceEquipmentTracker.PaddleHeld &&
            ServiceEquipmentTracker.BallHeld;

        if (equipmentGrabbed && playerInZone)
        {
            CompleteObjective();

            targetZone.SetActive(true);

            feedbackText.text =
                "Perform a successful practice serve.";
        }
    }




    public void ValidServe()
    {
        if (!lessonActive) return;

        if (currentObjective != 1 &&
            currentObjective != 2)
            return;

        FlashTargetZone(validZoneColor);

        if (currentObjective == 1)
        {
            if (validServeSound != null)
            {
                validServeSound.Play();
            }

            CompleteObjective();

            feedbackText.text =
                "Successful serves: 0/" + requiredServes;

            return;
        }

        if (validServeSound != null)
        {
            validServeSound.Play();
        }

        successfulServes++;

        feedbackText.text =
            "Successful serves: " + successfulServes
            + "/" + requiredServes;

        if (successfulServes >= requiredServes)
        {
            CompleteObjective();
            FinishLesson();
        }
    }





    public void InvalidServe()
    {
        if (!lessonActive || currentObjective < 1 ||
            currentObjective >= 3)
            return;

        FlashTargetZone(invalidZoneColor);

        if (invalidServeSound != null)
        {
            invalidServeSound.Play();
        }

        if (currentObjective == 1)
        {
            feedbackText.text =
                "Invalid practice serve. Try again!";
        }
        else if (currentObjective == 2)
        {
            feedbackText.text =
                "Invalid serve. Try again!\n" +
                "Successful serves: " + successfulServes
                + "/" + requiredServes;
        }
    }



    private void CompleteObjective()
    {
        currentObjective++;
        lessonBoard.CompleteObjective();

        UpdateObjectives();
    }


    private void FinishLesson()
    {
        lessonActive = false;

        float elapsed = Time.time - startTime;

        servingZone.SetActive(false);
        targetZone.SetActive(false);

        feedbackText.text =
            "Lesson Completed!\nTime: "
            + Mathf.FloorToInt(elapsed / 60)
            + "m "
            + Mathf.FloorToInt(elapsed % 60)
            + "s";

        if (lessonCompleteSound != null)
        {
            lessonCompleteSound.PlayDelayed(
                completionSoundDelay
            );
        }
    }


    public void ResetLesson()
    {
        if (zoneFlashCoroutine != null)
        {
            StopCoroutine(zoneFlashCoroutine);
            zoneFlashCoroutine = null;
        }

        if (targetZoneRenderer != null)
        {
            targetZoneRenderer.material.color =
                originalZoneColor;
        }

        if (validServeSound != null)
        {
            validServeSound.Stop();
        }

        if (invalidServeSound != null)
        {
            invalidServeSound.Stop();
        }

        if (lessonCompleteSound != null)
        {
            lessonCompleteSound.Stop();
        }

        LessonSession++;

        lessonActive = false;

        currentObjective = 0;
        UpdateObjectives();
        successfulServes = 0;
        equipmentGrabbed = false;
        playerInZone = false;
        startTime = 0;

        ServiceEquipmentTracker.ResetEquipment();

        servingZone.SetActive(false);
        targetZone.SetActive(false);

        feedbackText.text =
            "Press Start Lesson to begin.";
    }
    public bool CanServe()
    {
        Debug.Log(
            "Lesson Active: " + lessonActive +
            " | Player In Zone: " + playerInZone +
            " | Current Objective: " + currentObjective
        );

        return lessonActive &&
               playerInZone &&
               currentObjective >= 1 &&
               currentObjective < 3;
    }

    public bool IsInsideTarget(Vector3 position)
    {
        Bounds bounds =
            targetZone.GetComponent<BoxCollider>().bounds;

        return position.x >= bounds.min.x &&
               position.x <= bounds.max.x &&
               position.z >= bounds.min.z &&
               position.z <= bounds.max.z;
    }
}