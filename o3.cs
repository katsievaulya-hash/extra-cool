using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public event System.Action<int> OnScoreChanged;

    private int score = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void AddScore(int v)
    {
        score += v;
        OnScoreChanged?.Invoke(score);
    }
}

