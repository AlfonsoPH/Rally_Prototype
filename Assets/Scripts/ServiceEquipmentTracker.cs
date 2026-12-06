
using UnityEngine;
using System.Collections.Generic;

public class ServiceEquipmentTracker : MonoBehaviour
{
    public bool isPaddle;

    private static HashSet<ServiceEquipmentTracker>
        heldPaddles = new HashSet<ServiceEquipmentTracker>();

    private static HashSet<ServiceEquipmentTracker>
        heldBalls = new HashSet<ServiceEquipmentTracker>();

    public static bool PaddleHeld => heldPaddles.Count > 0;
    public static bool BallHeld => heldBalls.Count > 0;

    public void OnGrab()
    {
        if (isPaddle)
        {
            heldPaddles.Add(this);
            Debug.Log("SERVICE: Paddle grabbed");
        }
        else
        {
            heldBalls.Add(this);
            Debug.Log("SERVICE: Ball grabbed");
        }

        NotifyLesson();
    }

    public void OnRelease()
    {
        heldPaddles.Remove(this);
        heldBalls.Remove(this);

        NotifyLesson();

        Debug.Log(
            isPaddle
            ? "SERVICE: Paddle released"
            : "SERVICE: Ball released"
        );
    }

    private static void NotifyLesson()
    {
        ServiceLesson lesson =
            FindFirstObjectByType<ServiceLesson>();

        if (lesson != null)
        {
            lesson.EquipmentGrabbed();
        }
    }

    private void OnDisable()
    {
        OnRelease();
    }

    public static void ResetEquipment()
    {
        heldPaddles.RemoveWhere(
            item => item == null ||
            !item.isActiveAndEnabled
        );

        heldBalls.RemoveWhere(
            item => item == null ||
            !item.isActiveAndEnabled
        );
    }
}
