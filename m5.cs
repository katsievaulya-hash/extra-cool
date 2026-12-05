using UnityEngine;

public class Task5_SumCost : MonoBehaviour
{
    public int[] lodCosts = { 100, 50, 20 };

    void Start()
    {
        
        int sum1 = SumCost(100, 50, 20);
        Debug.Log("Sum 1: " + sum1);

       
        int sum2 = SumCost(lodCosts);
        Debug.Log("Sum 2: " + sum2);
    }

    
    int SumCost(params int[] costs)
    {
        int total = 0;
        
    
        foreach (int cost in costs)
        {
            total += cost;
        }
        
        return total; 
    }
}
