using UnityEngine;
using TMPro;

public class ServiceLesson : MonoBehaviour
{
    public LessonBoard lessonBoard;
    public GameObject servingZone;
    public GameObject targetZone;
    public TMP_Text feedbackText;

    public int requiredServes = 5;

    private int currentObjective = 0;
    private int successfulServes = 0;

    private bool lessonActive = false;
    private bool equipmentGrabbed = false;
    private bool playerInZone = false;

    private float startTime;

    public int LessonSession { get; private set; }

    void Start()
    {
        ResetLesson();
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

        if (currentObjective == 1)
        {
            CompleteObjective();

            feedbackText.text =
                "Successful serves: 0/" + requiredServes;

            return;
        }

        if (currentObjective != 2) return;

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
        if (!lessonActive || currentObjective < 1)
            return;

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
    }

    public void ResetLesson()
    {
        LessonSession++;

        lessonActive = false;

        currentObjective = 0;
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