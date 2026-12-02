using UnityEngine;

public class ServiceEquipmentTracker : MonoBehaviour
{
    public bool isPaddle;

    private static bool paddleHeld;
    private static bool ballHeld;

    public void OnGrab()
    {
        if (isPaddle)
            paddleHeld = true;
        else
            ballHeld = true;

        if (paddleHeld && ballHeld)
        {
            ServiceLesson lesson =
                FindFirstObjectByType<ServiceLesson>();

            if (lesson != null)
                lesson.EquipmentGrabbed();
        }
    }

    public void OnRelease()
    {
        if (isPaddle)
            paddleHeld = false;
        else
            ballHeld = false;
    }

    public static void ResetEquipment()
    {
        paddleHeld = false;
        ballHeld = false;
    }
}