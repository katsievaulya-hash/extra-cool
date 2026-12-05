using UnityEngine;

namespace Objects
{
    
    public class Task1_FinishZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            
            if (other.CompareTag("Ball"))
            {
                Debug.Log("Level complete!");
                
                
                Destroy(other.gameObject);
            }
        }
    }
}