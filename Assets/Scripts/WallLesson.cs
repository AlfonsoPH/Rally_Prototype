
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WallLesson : MonoBehaviour
{
    [Header("Equipment")]
    public GameObject ballPrefab;
    public Transform ballSpawnPoint;
    public Collider practiceWall;
    public Collider playingSurface;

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

    [Header("Requirements")]
    public int basicTarget = 5;
    public int rallyTarget = 5;
    public int advancedTarget = 10;

    [Header("Settings")]
    public Color pendingColor = Color.white;
    public Color completedColor =
        new Color32(74, 222, 128, 255);

    private int stage;
    private int totalHits;
    private int streak;

    private bool lessonActive;
    private GameObject currentBall;

    private void Start()
    {
        ResetLesson();
    }

    public void StartLesson()
    {
        Debug.Log("WALL LESSON: Started");

        ResetLesson();

        lessonActive = true;

        SpawnBall();

        feedbackText.text =
            "Grab the ball and paddle. " +
            "Hit the ball against the wall.";
    }

    private void SpawnBall()
    {
        currentBall = Instantiate(
            ballPrefab,
            ballSpawnPoint.position,
            ballSpawnPoint.rotation
        );

        WallBallTracker tracker =
            currentBall.GetComponent<WallBallTracker>();

        if (tracker == null)
        {
            Debug.LogError(
                "WallBallTracker is missing from ball prefab."
            );

            Destroy(currentBall);
            currentBall = null;
            lessonActive = false;
            feedbackText.text = "Training ball setup error.";
            return;
        }

        tracker.lesson = this;
        tracker.practiceWall = practiceWall;
        tracker.playingSurface = playingSurface;
    }


    public void RegisterWallHit()
    {
        if (!lessonActive)
            return;

        int previousStage = stage;

        if (stage == 0)
        {
            totalHits++;

            feedbackText.text =
                $"Good hit! {totalHits}/{basicTarget}";

            if (totalHits >= basicTarget)
            {
                stage = 1;
                streak = 0;

                feedbackText.text =
                    "Basic practice complete! " +
                    "Complete a continuous rally.";
            }
        }
        else if (stage == 1)
        {
            streak++;

            feedbackText.text =
                $"Current rally: {streak}/{rallyTarget}";

            if (streak >= rallyTarget)
            {
                stage = 2;
                streak = 0;

                feedbackText.text =
                    "Great work! Try the advanced rally.";
            }
        }
        else if (stage == 2)
        {
            streak++;

            feedbackText.text =
                $"Current rally: {streak}/{advancedTarget}";


            if (streak >= advancedTarget)
            {
                stage = 3;
                lessonActive = false;

                feedbackText.text =
                    "Lesson Complete!";

                if (lessonCompleteSound != null)
                {
                    lessonCompleteSound.PlayDelayed(
                        completionSoundDelay
                    );
                }
            }
        }

        UpdateBoard();

        // Play sound only when advancing to a new stage.
        if (stage > previousStage)
        {
            if (objectiveCompleteSound != null)
            {
                objectiveCompleteSound.Play();
            }
        }
    }


    public void BreakRally()
    {
        if (!lessonActive)
            return;

        streak = 0;

        feedbackText.text =
            stage == 0
            ? "Try another wall hit."
            : "Rally ended. Try again!";

        UpdateBoard();
    }

    public void RespawnBall()
    {
        if (!lessonActive)
            return;

        RemoveCurrentBall();

        streak = 0;

        SpawnBall();

        UpdateBoard();

        feedbackText.text =
            "Ball respawned at the equipment table.";
    }

    private void RemoveCurrentBall()
    {
        if (currentBall != null)
        {
            currentBall.SetActive(false);
            Destroy(currentBall);
        }

        currentBall = null;
    }

    private void UpdateBoard()
    {
        int rallyProgress =
            stage >= 2
            ? rallyTarget
            : stage == 1
                ? Mathf.Min(streak, rallyTarget)
                : 0;

        int advancedProgress =
            stage >= 3
            ? advancedTarget
            : stage == 2
                ? Mathf.Min(streak, advancedTarget)
                : 0;

        objective1.text =
            $"Wall hits ({totalHits}/{basicTarget})";

        objective2.text =
            $"Continuous rally ({rallyProgress}/{rallyTarget})";

        objective3.text =
            $"Advanced rally ({advancedProgress}/{advancedTarget})";

        objective1.color =
            stage >= 1 ? completedColor : pendingColor;

        objective2.color =
            stage >= 2 ? completedColor : pendingColor;

        objective3.color =
            stage >= 3 ? completedColor : pendingColor;

        progressBar.minValue = 0;
        progressBar.maxValue = 3;
        progressBar.value = stage;

        progressText.text =
            Mathf.RoundToInt(stage / 3f * 100f) + "%";
    }

    public void ResetLesson()
    {
        if (lessonCompleteSound != null)
        {
            lessonCompleteSound.Stop();
        }

        Debug.Log("WALL LESSON: Reset");

        lessonActive = false;

        RemoveCurrentBall();

        stage = 0;
        totalHits = 0;
        streak = 0;

        UpdateBoard();

        feedbackText.text =
            "Press Start to begin.";
    }
}
