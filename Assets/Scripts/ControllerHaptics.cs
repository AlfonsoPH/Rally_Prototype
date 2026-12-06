using UnityEngine;
using System.Collections;

public class ControllerHaptics : MonoBehaviour
{
    private Coroutine leftRoutine;
    private Coroutine rightRoutine;

    public void VibrateLeft(float amplitude, float duration)
    {
        if (leftRoutine != null)
            StopCoroutine(leftRoutine);

        leftRoutine = StartCoroutine(
            Vibrate(OVRInput.Controller.LTouch,
                    amplitude, duration)
        );
    }

    public void VibrateRight(float amplitude, float duration)
    {
        if (rightRoutine != null)
            StopCoroutine(rightRoutine);

        rightRoutine = StartCoroutine(
            Vibrate(OVRInput.Controller.RTouch,
                    amplitude, duration)
        );
    }

    public void GrabLeft()
    {
        VibrateLeft(0.25f, 0.06f);
    }

    public void GrabRight()
    {
        VibrateRight(0.25f, 0.06f);
    }

    private IEnumerator Vibrate(
        OVRInput.Controller controller,
        float amplitude,
        float duration)
    {
        OVRInput.SetControllerVibration(
            1f, Mathf.Clamp01(amplitude), controller
        );

        yield return new WaitForSecondsRealtime(duration);

        OVRInput.SetControllerVibration(
            0f, 0f, controller
        );
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        OVRInput.SetControllerVibration(
            0f, 0f, OVRInput.Controller.LTouch
        );

        OVRInput.SetControllerVibration(
            0f, 0f, OVRInput.Controller.RTouch
        );
    }
}