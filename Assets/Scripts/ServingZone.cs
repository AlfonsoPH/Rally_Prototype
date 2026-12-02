using UnityEngine;

public class ServingZone : MonoBehaviour
{
    public ServiceLesson serviceLesson;
    public Transform playerHead;
    public BoxCollider zoneCollider;

    private bool wasInside;

    void Update()
    {
        Bounds bounds = zoneCollider.bounds;
        Vector3 position = playerHead.position;

        bool inside =
            position.x >= bounds.min.x &&
            position.x <= bounds.max.x &&
            position.z >= bounds.min.z &&
            position.z <= bounds.max.z;

        if (inside && !wasInside)
        {
            serviceLesson.PlayerInServingZone();
        }
        else if (!inside && wasInside)
        {
            serviceLesson.PlayerLeftServingZone();
        }

        wasInside = inside;
    }

    void OnDisable()
    {
        wasInside = false;
    }
}