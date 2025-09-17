using UnityEngine;
using TMPro;   // <-- use TextMeshPro namespace

public class GameManager : MonoBehaviour
{
    public Ball ball;

    public Paddle playerPaddle;
    public Paddle computerPaddle;

    public TMP_Text playerScoreText;
    public TMP_Text computerScoreText;

    private int _playerScore;
    private int _computerScore;

    // --- New fields for HelpPanel and game state ---
    public GameObject helpPanel;   // HelpPanel 
    public TMP_Text helpText;      // HelpText (child)
    private bool isGameStarted = false;
    private bool isPaused = false;

    // --- Start method ---
    void Start()
    {
        Time.timeScale = 0f;           // Pause game at start
        helpPanel.SetActive(true);     // Show HelpPanel at start
        helpText.text = "Press Space to Start Game and 's' / 'w' to Move Paddle"; // Initial instructions
    }

    // --- Update method ---
    void Update()
    {
        // Quit game anytime Escape is pressed
        if (Input.GetKey(KeyCode.Escape))
        {
            Application.Quit();
            Debug.Log("Quitting game...");
        }

        // Start the game or toggle pause/resume with Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isGameStarted)
            {
                // Start the game
                helpPanel.SetActive(false);
                Time.timeScale = 1f;
                isGameStarted = true;
                ball.AddStartingForce();
            }
            else
            {
                // Toggle pause/resume
                isPaused = !isPaused;
                Time.timeScale = isPaused ? 0f : 1f;
                helpPanel.SetActive(isPaused);

                if (isPaused)
                {
                    helpText.text = "Game Paused\nPress Space to Resume";
                }
                else
                {
                    // Optional: reset help text when resuming
                    helpText.text = "Press Space to Pause";
                }
            }
        }
    }

    // --- Score methods ---
    public void PlayerScores()
    {
        _playerScore++;
        this.playerScoreText.text = _playerScore.ToString();
        ResetRound();
    }

    public void ComputerScores()
    {
        _computerScore++;
        this.computerScoreText.text = _computerScore.ToString();
        ResetRound();
    }

    private void ResetRound()
    {
        this.playerPaddle.ResetPosition();
        this.computerPaddle.ResetPosition();
        this.ball.ResetPosition();
        this.ball.AddStartingForce();
    }
}
