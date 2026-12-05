using UnityEngine;

public class p6 : MonoBehaviour
{
    public GameObject coinPrefab;
    int spawnedCount = 8;

    private int frameCounter = 0;
    private int frameInterval = 60;

    void Start()
    {
        if (coinPrefab == null)
        {
            Debug.LogError("coinPrefab не назначен!");
            return;
        }

        for (int i = 0; i < spawnedCount; i++)
        {
            float x = Random.Range(-4f, 4f);
            float z = Random.Range(-4f, 4f);
            Vector3 pos = new Vector3(x, 6f, z);

            Instantiate(coinPrefab, pos, Quaternion.identity);
        }
    }

    void Update()
    {
        frameCounter++;

        if (frameCounter >= frameInterval)
        {
            frameCounter = 0;

            int currentCoins = FindObjectsOfType<CoinFall>().Length;
            Debug.Log("Монет на сцене: " + currentCoins);
        }
    }
}