using UnityEngine;

public class CoinFall : MonoBehaviour
{
    void Update()
    {
        // Если монета упала ниже y = -5, удаляем её
        if (transform.position.y < -5f)
        {
            Destroy(gameObject);
        }
    }
}