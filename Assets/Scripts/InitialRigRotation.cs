using UnityEngine;

public class InitialRigRotation : MonoBehaviour
{
    void Start()
    {
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }
}
