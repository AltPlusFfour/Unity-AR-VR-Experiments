using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timerText;
    [SerializeField] float roundTime = 60f;
    [SerializeField] float restartDelay = 5f;

    int score;
    int best;
    float timeLeft;
    bool running;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartRound();
    }

    void Update()
    {
        if (!running) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndRound();
        }
        UpdateTimer();
    }

    public void Add(int points)
    {
        if (!running) return;
        score += points;
        UpdateScore();
    }

    void StartRound()
    {
        score = 0;
        timeLeft = roundTime;
        running = true;
        UpdateScore();
        UpdateTimer();
    }

    void EndRound()
    {
        running = false;
        if (score > best) best = score;
        scoreText.text = "FINAL: " + score + "\nBEST: " + best;
        Invoke(nameof(StartRound), restartDelay);
    }

    void UpdateScore()
    {
        scoreText.text = "SCORE: " + score;
    }

    void UpdateTimer()
    {
        timerText.text = "TIME: " + Mathf.CeilToInt(timeLeft);
    }
}