using UnityEngine;

public class ServeBallTracker : MonoBehaviour
{
    public float netZ = 0f;
    public float serveTimeout = 10f;

    private ServiceLesson serviceLesson;

    private bool serveAttempt = false;
    private bool crossedNet = false;

    private float hitTime;
    private int session;

    void Start()
    {
        serviceLesson =
            FindFirstObjectByType<ServiceLesson>();

        if (serviceLesson != null)
        {
            Debug.Log("ServiceLesson connected!");
        }
        else
        {
            Debug.LogError("ServiceLesson NOT connected!");
        }
    }

    void FixedUpdate()
    {
        if (!serveAttempt || serviceLesson == null)
            return;

        if (session != serviceLesson.LessonSession)
        {
            ResetAttempt();
            return;
        }

        if (transform.position.z > netZ)
        {
            crossedNet = true;
        }

        if (Time.time - hitTime > serveTimeout)
        {
            serviceLesson.InvalidServe();
            ResetAttempt();
        }
    }

    void OnCollisionEnter(Collision collision)
    {

        Debug.Log("Collision: " + collision.gameObject.name + " | Tag: " + collision.gameObject.tag);

        if (serviceLesson == null)
            return;

        if (session != serviceLesson.LessonSession)
            ResetAttempt();

        // Detect paddle hit
        if (collision.gameObject.CompareTag("Paddle"))
        {

            Debug.Log("Paddle detected!");
            Debug.Log("Can serve: " + serviceLesson.CanServe());
            Debug.Log("Ball Z: " + transform.position.z);
            Debug.Log("Net Z: " + netZ);

            if (serveAttempt)
            {
                serviceLesson.InvalidServe();
                ResetAttempt();
                return;
            }

            if (serviceLesson.CanServe() &&
                transform.position.z < netZ)
            {
                serveAttempt = true;
                crossedNet = false;
                hitTime = Time.time;
                session = serviceLesson.LessonSession;

                Debug.Log("Serve attempt started!");
            }

            return;
        }

        if (!serveAttempt)
            return;

        // Detect first floor bounce
        if (collision.gameObject.CompareTag("Court"))
        {
            Vector3 landingPosition =
                collision.GetContact(0).point;

            bool reachedOppositeSide =
                crossedNet || landingPosition.z > netZ;

            if (reachedOppositeSide &&
                serviceLesson.IsInsideTarget(landingPosition))
            {
                serviceLesson.ValidServe();

                Debug.Log("Successful serve!");
            }
            else
            {
                serviceLesson.InvalidServe();

                Debug.Log("Unsuccessful serve!");
            }

            ResetAttempt();
        }
    }

    private void ResetAttempt()
    {
        serveAttempt = false;
        crossedNet = false;
    }

    void OnDisable()
    {
        ResetAttempt();
    }
}