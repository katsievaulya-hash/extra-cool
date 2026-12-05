using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class p4 : MonoBehaviour
{
    Rigidbody rb;
    bool hasFallen = false; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("На объекте нет Rigidbody!");
            return;
        }

        rb.AddForce(Vector3.up * 8f, ForceMode.Impulse);
    }

    void FixedUpdate()
    {
        if (!hasFallen && transform.position.y < -2f)
        {
            hasFallen = true;
            Debug.Log("Ball fell");
        }
    }
}