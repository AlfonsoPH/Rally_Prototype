using UnityEngine;
using System.Collections;

public class PaddleSpawner : MonoBehaviour
{
    public GameObject paddlePrefab;
    public float respawnDelay = 3f;
    public float respawnDistance = 1f;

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
            Vector3.Distance(currentPaddle.transform.position,
            transform.position) > respawnDistance)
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
        currentPaddle = Instantiate(
            paddlePrefab,
            transform.position,
            transform.rotation
        );
    }
}