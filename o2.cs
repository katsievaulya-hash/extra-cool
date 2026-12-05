using UnityEngine;

public class o2 : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Trap!");

            Destroy(other.gameObject);
        }
    }
}