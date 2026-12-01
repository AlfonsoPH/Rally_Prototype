using UnityEngine;

namespace PickleballXR
{
    public class ServeLessonManager : MonoBehaviour
    {
        public PickleballCourtController courtController;

        private void OnEnable()
        {
            PickleballSurface.BallHit += OnBallHit;
        }

        private void OnDisable()
        {
            PickleballSurface.BallHit -= OnBallHit;
        }

        private void OnBallHit(PickleballSurface surface, Collision collision)
        {
            if (surface.gameObject.name == "Court_Service_B")
            {
                Vector3 landingPoint = collision.GetContact(0).point;

                int stars = courtController.EvaluateServe(landingPoint);

                Debug.Log("Serve result: " + stars + " stars!");
            }
        }
    }
}
