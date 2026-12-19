using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public static int currentScore { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    public void Add(int points)
    {
        currentScore += points;
        Debug.Log($"Added {points} to currentScore, score is now {currentScore}");
    }

    public void Reset()
    {
        currentScore = 0;
        Debug.Log("Score reset to 0");
    }
}
