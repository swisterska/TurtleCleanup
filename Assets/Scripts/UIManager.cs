using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;


// Manages the entire game UI system.
// Updates counters, timer, and progress bar,
// handles win/lose conditions, saves leaderboard scores,
// controls pause menu functionality,
// and switches between gameplay and menu screens.


public class UIManager : MonoBehaviour
{
    public TrashPickup pickup;

    public TMP_Text trashText;
    public TMP_Text toyText;

    public Slider progressBar;
    public TMP_Text progressText;

    public TMP_Text timeText;

    public GameObject winScreen;
    public GameObject loseScreen;

    public TMP_Text endInfoText;

    public GameObject star1;
    public GameObject star2;
    public GameObject star3;

    public int totalTrash = 10;
    public int totalToys = 10;


    public GameObject topBar;
    public GameObject progressUI;

    public float startTime = 60f;

    public GameObject leaderboardPanel;


    public TMP_Text[] scoreTexts;

    public GameObject winResultCard;
    public GameObject loseResultCard;

    private float currentTime;

    private bool gameEnded = false;

    private bool openedFromWin = false;

    public GameObject pausePanel;

    void Start()
    {
        currentTime = startTime;

        if (winScreen != null)
            winScreen.SetActive(false);

        if (loseScreen != null)
            loseScreen.SetActive(false);

        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);
    }

    void Update()
    {
        if (gameEnded) return;

        // Counter
        trashText.text = "Trash: " + pickup.trashCollected + "/" + totalTrash;
        toyText.text = "Toys: " + pickup.toyCollected + "/" + totalToys;

        // Progress
        int total = totalTrash + totalToys;
        int collected = pickup.trashCollected + pickup.toyCollected;

        float progress = (float)collected / total;

        progressBar.value = progress;

        if (progressText != null)
        {
            int percent = Mathf.RoundToInt(progress * 100f);
            progressText.text = percent + "%";
        }

        // timer
        currentTime -= Time.deltaTime;

        if (currentTime < 0f)
            currentTime = 0f;

        int seconds = Mathf.CeilToInt(currentTime);

        timeText.text = "Time: " + seconds + "s";

        // red timer
        if (seconds <= 15)
        {
            timeText.color = Color.red;
        }

        // Lose
        if (currentTime <= 0f)
        {
            gameEnded = true;
            ShowLoseScreen();
        }

        // Win
        if (collected >= total)
        {
            gameEnded = true;
            ShowWinScreen(seconds);
        }
    }

    void ShowWinScreen(int secondsLeft)
    {
        openedFromWin = true;

        HideGameplayUI();

        int completionTime = Mathf.RoundToInt(startTime - secondsLeft);
        SaveScore(completionTime);


        if (winScreen != null)
            winScreen.SetActive(true);

        // time
        if (endInfoText != null)
        {
            endInfoText.text = "Completed in: " + completionTime + "s";
        }

        if (star1 != null) star1.SetActive(false);
        if (star2 != null) star2.SetActive(false);
        if (star3 != null) star3.SetActive(false);

        // stars
        if (secondsLeft >= 40)
        {
            if (star1 != null) star1.SetActive(true);
            if (star2 != null) star2.SetActive(true);
            if (star3 != null) star3.SetActive(true);
        }
        else if (secondsLeft >= 20)
        {
            if (star1 != null) star1.SetActive(true);
            if (star2 != null) star2.SetActive(true);
        }
        else
        {
            if (star1 != null) star1.SetActive(true);
        }

        Time.timeScale = 0f;

        int bestTime = PlayerPrefs.GetInt("BestTime", 999);

        if (completionTime < bestTime)
        {
            PlayerPrefs.SetInt("BestTime", completionTime);

            PlayerPrefs.Save();
        }
    }

    void ShowLoseScreen()
    {
        openedFromWin = false;
        HideGameplayUI();

        if (loseScreen != null)
            loseScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    void HideGameplayUI()
    {
        if (topBar != null)
            topBar.SetActive(false);

        if (progressUI != null)
            progressUI.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OpenLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(true);

        // hide screens
        if (winScreen != null)
            winScreen.SetActive(false);

        if (loseScreen != null)
            loseScreen.SetActive(false);

        for (int i = 0; i < scoreTexts.Length; i++)
        {
            int score = PlayerPrefs.GetInt("Score" + i, -1);

            if (score == -1)
            {
                scoreTexts[i].text = (i + 1) + ". ---";
            }
            else
            {
                scoreTexts[i].text = (i + 1) + ". " + score + "s";
            }
        }
    }

    public void CloseLeaderboard()
    {
        if (leaderboardPanel != null)
            leaderboardPanel.SetActive(false);

        // bring back correct screen
        if (openedFromWin)
        {
            if (winScreen != null)
                winScreen.SetActive(true);
        }
        else
        {
            if (loseScreen != null)
                loseScreen.SetActive(true);
        }
    }

    void SaveScore(int newScore)
    {

        List<int> scores = new List<int>();

        // Load old results
        for (int i = 0; i < 5; i++)

        {
            int score = PlayerPrefs.GetInt("Score" + i, 999);

            if (score != 999)
            {
                scores.Add(score);
            }
        }


        scores.Add(newScore);

        scores.Sort();

        // save top 5
        for (int i = 0; i < Mathf.Min(5, scores.Count); i++)
        {
            PlayerPrefs.SetInt("Score" + i, scores[i]);
        }

        PlayerPrefs.Save();
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }

    public void OpenPause()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}