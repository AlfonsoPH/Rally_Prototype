using UnityEngine;

public class LessonManager : MonoBehaviour
{
    public LessonBoard lessonBoard;

    private bool lessonStarted = false;
    private int currentObjective = 0;

    public void StartLesson()
    {
        currentObjective = 0;
        lessonBoard.ResetProgress();

        lessonStarted = lessonBoard.objectives.Length > 0;

        Debug.Log("Lesson Started");
    }

    public void ObjectiveCompleted(int objectiveIndex)
    {
        if (!lessonStarted)
            return;

        if (objectiveIndex != currentObjective)
            return;

        lessonBoard.CompleteObjective();
        currentObjective++;

        if (currentObjective >= lessonBoard.objectives.Length)
        {
            lessonStarted = false;
            Debug.Log("Lesson Completed!");
        }
    }

    public void ResetLesson()
    {
        lessonStarted = false;
        currentObjective = 0;

        lessonBoard.ResetProgress();

        Debug.Log("Lesson Reset");
    }
}