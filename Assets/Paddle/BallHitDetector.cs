
using UnityEngine;

public class BallHitDetector : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Debug.Log("Paddle hit the ball!");
        }
    }
}
