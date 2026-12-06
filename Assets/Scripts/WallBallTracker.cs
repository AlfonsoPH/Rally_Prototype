
using UnityEngine;

public class WallBallTracker : MonoBehaviour
{
    public WallLesson lesson;
    public Collider practiceWall;
    public Collider playingSurface;

    private bool paddleHit;
    private bool returnedFromWall;
    private int floorBounces;

    private void OnCollisionEnter(Collision collision)
    {
        if (lesson == null)
            return;

        // Detect paddle contact.
        Transform target = collision.collider.transform;

        while (target != null)
        {
            if (target.CompareTag("Paddle"))
            {
                paddleHit = true;
                returnedFromWall = false;
                floorBounces = 0;

                Debug.Log("WALL LESSON: Paddle hit detected");
                return;
            }

            target = target.parent;
        }

        // Detect contact with the practice wall.
        if (collision.collider == practiceWall)
        {
            // Count only contact with the front face.
            ContactPoint contact = collision.GetContact(0);

            bool frontFace =
                Vector3.Dot(
                    contact.normal,
                    -practiceWall.transform.forward
                ) > 0.5f;

            if (paddleHit && frontFace)
            {
                paddleHit = false;
                returnedFromWall = true;
                floorBounces = 0;

                Debug.Log("WALL LESSON: Valid wall hit");

                lesson.RegisterWallHit();
            }
            else
            {
                ClearRally();
            }

            return;
        }

        // Detect floor bounces after paddle or wall contact.
        if (collision.collider == playingSurface &&
            (returnedFromWall || paddleHit))
        {
            floorBounces++;

            if (floorBounces > 1)
            {
                ClearRally();
            }
        }
    }

    public void ClearRally()
    {
        paddleHit = false;
        returnedFromWall = false;
        floorBounces = 0;

        if (lesson != null)
            lesson.BreakRally();
    }
}
