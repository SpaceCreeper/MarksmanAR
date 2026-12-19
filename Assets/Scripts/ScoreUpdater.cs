using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ScoreUpdater : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        score.text = $"Score: {ScoreManager.currentScore}";
    }
}
