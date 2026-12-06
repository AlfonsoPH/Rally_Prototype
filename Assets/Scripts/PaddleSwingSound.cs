using UnityEngine;

public class PaddleSwingSound : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource swingAudio;

    [Header("Swing Settings")]
    public float swingThreshold = 2.5f;
    public float resetThreshold = 1.2f;
    public float cooldown = 0.25f;

    private Vector3 lastPosition;
    private float lastSwingTime = -10f;
    private bool canSwing = true;

    private void OnEnable()
    {
        lastPosition = transform.position;
        canSwing = true;
    }

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0f)
            return;

        float speed = Vector3.Distance(
            transform.position,
            lastPosition
        ) / Time.deltaTime;

        lastPosition = transform.position;

        if (speed < resetThreshold)
        {
            canSwing = true;
        }

        if (canSwing &&
            speed >= swingThreshold &&
            Time.time - lastSwingTime >= cooldown)
        {
            PlaySwing(speed);

            canSwing = false;
            lastSwingTime = Time.time;
        }
    }

    private void PlaySwing(float speed)
    {
        if (swingAudio == null)
            return;

        swingAudio.pitch = Random.Range(0.9f, 1.1f);

        swingAudio.volume = Mathf.Lerp(
            0.25f,
            0.85f,
            Mathf.InverseLerp(swingThreshold, 8f, speed)
        );

        swingAudio.Play();
    }
}