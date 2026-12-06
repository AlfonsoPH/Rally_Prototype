using UnityEngine;

public class PaddleHitHaptics : MonoBehaviour
{
    [Header("Haptic Settings")]
    public float minAmplitude = 0.25f;
    public float maxAmplitude = 0.85f;
    public float maxImpactSpeed = 8f;
    public float duration = 0.08f;
    public float cooldown = 0.1f;

    private ControllerHaptics haptics;
    private ControllerPaddleGrab paddleGrab;
    private float lastHitTime = -10f;

    private void Start()
    {
        haptics =
            FindFirstObjectByType<ControllerHaptics>();

        paddleGrab =
            GetComponentInParent<ControllerPaddleGrab>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Ball"))
            return;

        if (haptics == null || paddleGrab == null)
            return;

        if (Time.time - lastHitTime < cooldown)
            return;

        float speed = collision.relativeVelocity.magnitude;

        float amplitude = Mathf.Lerp(
            minAmplitude,
            maxAmplitude,
            Mathf.Clamp01(speed / maxImpactSpeed)
        );

        if (paddleGrab.holdingController ==
            OVRInput.Controller.RTouch)
        {
            haptics.VibrateRight(amplitude, duration);
        }
        else if (paddleGrab.holdingController ==
                 OVRInput.Controller.LTouch)
        {
            haptics.VibrateLeft(amplitude, duration);
        }
        else
        {
            return;
        }

        lastHitTime = Time.time;
    }
}