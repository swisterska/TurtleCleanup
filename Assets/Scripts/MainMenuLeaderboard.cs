using TMPro;
using UnityEngine;


public class MainMenuLeaderboard : MonoBehaviour

// Displays saved leaderboard scores in the main menu using PlayerPrefs.
// If a score exists, it shows the ranking position and time in seconds.
// If no score is saved for that position, "---" is displayed instead.

{
    public TMP_Text[] scoreTexts;

    void Start()
    {
        for (int i = 0; i < scoreTexts.Length; i++)
        {
            int score = PlayerPrefs.GetInt("Score" + i, -1);

            if (score >= 0)
            {
                scoreTexts[i].text =
                    (i + 1) + ". " + score + "s";
            }
            else
            {
                scoreTexts[i].text =
                    (i + 1) + ". ---";
            }
        }
    }
}