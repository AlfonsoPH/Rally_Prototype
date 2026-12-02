using UnityEngine;

public class BallBounceSound : MonoBehaviour
{
    public AudioSource bounceSound;
    public float minimumImpact = 0.5f;
    public float cooldown = 0.08f;

    private float lastBounceTime = -1f;

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Court"))
            return;

        if (collision.relativeVelocity.magnitude < minimumImpact)
            return;

        if (Time.time - lastBounceTime < cooldown)
            return;

        bounceSound.pitch = Random.Range(0.95f, 1.05f);
        bounceSound.PlayOneShot(bounceSound.clip);

        lastBounceTime = Time.time;
    }
}