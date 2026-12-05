using UnityEngine;
using System.Collections;

public class o4 : MonoBehaviour
{
    public GameObject bonusPrefab;

    private Coroutine spawnCoroutine;

    void Start()
    {
        if (bonusPrefab == null)
        {
            Debug.LogError("bonusPrefab не назначен в Inspector!");
            return;
        }

        spawnCoroutine = StartCoroutine(SpawnWave());
        StartCoroutine(StopAfter());
    }

    IEnumerator SpawnWave()
    {
        while (true)
        {
            float x = Random.Range(-5f, 5f);
            float z = Random.Range(-5f, 5f);
            Vector3 pos = new Vector3(x, 1f, z);

    
            Instantiate(bonusPrefab, pos, Quaternion.identity);
            Debug.Log("Бонус создан в точке: " + pos);

            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator StopAfter()
    {
        yield return new WaitForSeconds(10f);

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            Debug.Log("Спавн бонусов остановлен.");
        }
    }
}