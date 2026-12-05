using UnityEngine;

public class p5 : MonoBehaviour
{
    void FixedUpdate()
    {
        if (transform.position.y < -2f)
        {
            Debug.Log("Удалена монета: " + gameObject.name);

            Destroy(gameObject);
        }
    }
}