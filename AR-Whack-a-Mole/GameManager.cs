using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum State { Scanning, Ready, Playing, GameOver }

    [Header("UI")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text instructionText;
    [SerializeField] TMP_Text finalScoreText;
    [SerializeField] GameObject startButton;
    [SerializeField] GameObject gameOverPanel;

    [Header("Game")]
    [SerializeField] float gameDuration = 30f;

    public State Current { get; private set; }
    public float Difficulty01 => Mathf.Clamp01(1f - timeLeft / gameDuration);

    MoleSpawner spawner;
    int score;
    float timeLeft;

    void Awake() { Instance = this; }
    void Start() { SetState(State.Scanning); }

    public void OnBoardPlaced(MoleSpawner s)
    {
        spawner = s;
        SetState(State.Ready);
    }

    // Hook to both Start and Restart buttons
    public void StartGame()
    {
        score = 0;
        timeLeft = gameDuration;
        scoreText.text = "Score: 0";
        timerText.text = $"Time: {Mathf.CeilToInt(gameDuration)}";
        SetState(State.Playing);
        spawner.Begin();
    }

    public void AddScore(int points)
    {
        if (Current != State.Playing) return;
        score += points;
        scoreText.text = $"Score: {score}";
    }

    void Update()
    {
        if (Current != State.Playing) return;

        timeLeft -= Time.deltaTime;
        timerText.text = $"Time: {Mathf.CeilToInt(Mathf.Max(timeLeft, 0f))}";
        if (timeLeft <= 0f) EndGame();
    }

    void EndGame()
    {
        spawner.Stop();
        finalScoreText.text = $"Final Score: {score}";
        SetState(State.GameOver);
    }

    void SetState(State s)
    {
        Current = s;
        startButton.SetActive(s == State.Ready);
        gameOverPanel.SetActive(s == State.GameOver);
        scoreText.gameObject.SetActive(s == State.Playing);
        timerText.gameObject.SetActive(s == State.Playing);
        instructionText.gameObject.SetActive(s == State.Scanning || s == State.Ready);
        instructionText.text = s == State.Scanning
            ? "Move your phone to find a flat surface, then tap to place the board"
            : "Board placed. Press START";
    }
}