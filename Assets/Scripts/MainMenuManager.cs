using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour

// Manages the main menu functionality:
// opening panels (rules, customize, leaderboard),
// starting the game, and saving/loading
// the selected turtle color using PlayerPrefs.

{
    public GameObject rulesPanel;
    public GameObject customizePanel;

    public GameObject mainMenuUI;

    public GameObject blueTurtle;
    public GameObject redTurtle;

    public GameObject background;

    public GameObject leaderboardPanel;

    void Start()
    {
        // hide Rules and Customize popups at the beginning
        if (rulesPanel != null)
            rulesPanel.SetActive(false);

        if (customizePanel != null)
            customizePanel.SetActive(false);

        // load chosen turtle
        int turtle = PlayerPrefs.GetInt("TurtleColor", 0);

        UpdateTurtlePreview(turtle);
    }

    // Play
    public void PlayGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(1);
    }

    public void OpenRules()
    {
        // show the rules
        if (rulesPanel != null)
            rulesPanel.SetActive(true);

        // hide main menu UI
        if (mainMenuUI != null)
            mainMenuUI.SetActive(false);

        // hide previous backhround
        if (background != null)
            background.SetActive(false);

        // hide turtle
        if (blueTurtle != null)
            blueTurtle.SetActive(false);

        if (redTurtle != null)
            redTurtle.SetActive(false);
    }

    public void CloseRules()
    {
        // hide rules
        if (rulesPanel != null)
            rulesPanel.SetActive(false);

        // show main menu UI
        if (mainMenuUI != null)
            mainMenuUI.SetActive(true);

        // show previous background
        if (background != null)
            background.SetActive(true);

        // bring the chosen turtle
        int turtle = PlayerPrefs.GetInt("TurtleColor", 0);

        if (blueTurtle != null)
            blueTurtle.SetActive(turtle == 0);

        if (redTurtle != null)
            redTurtle.SetActive(turtle == 1);
    }

    // Customize
    public void OpenCustomize()
    {
        if (customizePanel != null)
            customizePanel.SetActive(true);

        if (mainMenuUI != null)
            mainMenuUI.SetActive(false);

        if (background != null)
            background.SetActive(false);
    }

    public void CloseCustomize()
    {
        if (customizePanel != null)
            customizePanel.SetActive(false);

        if (mainMenuUI != null)
            mainMenuUI.SetActive(true);

        if (background != null)
            background.SetActive(true);
    }

    // Turtle select
    public void SelectBlue()
    {
        PlayerPrefs.SetInt("TurtleColor", 0);

        UpdateTurtlePreview(0);
    }

    public void SelectRed()
    {
        PlayerPrefs.SetInt("TurtleColor", 1);

        UpdateTurtlePreview(1);
    }

    // preview
    void UpdateTurtlePreview(int turtle)
    {
        if (blueTurtle != null)
            blueTurtle.SetActive(turtle == 0);

        if (redTurtle != null)
            redTurtle.SetActive(turtle == 1);
    }

    public void OpenLeaderboard()
    {
        leaderboardPanel.SetActive(true);

        mainMenuUI.SetActive(false);
        background.SetActive(false);
        blueTurtle.SetActive(false);
        redTurtle.SetActive(false);
    }

    public void CloseLeaderboard()
    {
        int turtle = PlayerPrefs.GetInt("TurtleColor", 0);

        leaderboardPanel.SetActive(false);

        mainMenuUI.SetActive(true);
        background.SetActive(true);


        blueTurtle.SetActive(turtle == 0);
        redTurtle.SetActive(turtle == 1);
    }
}