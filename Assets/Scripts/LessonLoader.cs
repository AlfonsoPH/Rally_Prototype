using UnityEngine;
using UnityEngine.SceneManagement;

public class LessonLoader : MonoBehaviour
{
    public void LoadLesson(int lessonNumber)
    {
        SceneManager.LoadScene("Lesson" + lessonNumber);
    }
}