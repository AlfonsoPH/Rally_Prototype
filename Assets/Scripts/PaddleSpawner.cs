
using UnityEngine;
using System.Collections;

public class PaddleSpawner : MonoBehaviour
{
    [Header("Paddle Settings")]
    public GameObject paddlePrefab;
    public float respawnDelay = 3f;
    public float respawnDistance = 1f;

    [Header("Controller Attachment")]
    public Transform leftAttachPoint;
    public Transform rightAttachPoint;

    private GameObject currentPaddle;
    private bool isRespawning = false;

    void Start()
    {
        SpawnPaddle();
    }

    void Update()
    {
        if (isRespawning)
            return;

        if (currentPaddle == null ||
            Vector3.Distance(
                currentPaddle.transform.position,
                transform.position
            ) > respawnDistance)
        {
            StartCoroutine(RespawnPaddle());
        }
    }

    IEnumerator RespawnPaddle()
    {
        isRespawning = true;

        yield return new WaitForSeconds(respawnDelay);

        SpawnPaddle();

        isRespawning = false;
    }

    void SpawnPaddle()
    {
        if (paddlePrefab == null)
        {
            Debug.LogError("Paddle prefab is missing!");
            return;
        }

        currentPaddle = Instantiate(
            paddlePrefab,
            transform.position,
            transform.rotation
        );

        ControllerPaddleGrab grab =
            currentPaddle.GetComponent<ControllerPaddleGrab>();

        if (grab != null)
        {
            grab.leftAttachPoint = leftAttachPoint;
            grab.rightAttachPoint = rightAttachPoint;

            Debug.Log("Paddle spawned with both hand references");
        }
    }
}
