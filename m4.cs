using UnityEngine;

public class m4 : MonoBehaviour
{
    public GameObject[] coins;
    public int goldValue = 5;

    void Start()
    {
        int count;
        bool hasGold = TryCountGold(coins, goldValue, out count);

        if (hasGold)
            Debug.Log("Gold coins found: " + count);
        else
            Debug.Log("No gold coins");
    }

    bool TryCountGold(GameObject[] coins, int goldValue, out int count)
    {
        count = 0;
        if (coins == null) return false;

        foreach (GameObject coin in coins)
        {
            if (coin == null) continue;

            CoinData data = coin.GetComponent<CoinData>();
            if (data != null && data.value >= goldValue)
                count++;
        }

        return count > 0;
    }
}