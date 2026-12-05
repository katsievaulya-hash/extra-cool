using UnityEngine;

public class p2 : MonoBehaviour
{
    public GameObject coinPrefab;
    int count = 10;

    void Start()
    {
        if (coinPrefab == null)
        {
            Debug.LogError("coinPrefab не назначен в Inspector!");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            float x = Random.Range(-5f, 5f);
            float z = Random.Range(-5f, 5f);
            Vector3 pos = new Vector3(x, 1f, z);

            Instantiate(coinPrefab, pos, Quaternion.identity);
        }

        Debug.Log("Создано монет: " + count);
    }
}