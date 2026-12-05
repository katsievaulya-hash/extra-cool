using UnityEngine;

public class Task3_FallingCoins : MonoBehaviour
{
    public GameObject coinPrefab;

    void Start()
    {
       
        for (int i = 0; i < 5; i++)
        {
            Vector3 spawnPos = new Vector3(i * 1.5f, 5f, 0f);
            
        
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
    }
}