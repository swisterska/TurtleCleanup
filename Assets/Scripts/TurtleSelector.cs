using UnityEngine;
// Loads the turtle color selected by the player
// from PlayerPrefs and activates the correct
// turtle model at the start of the game.

public class TurtleSelector : MonoBehaviour
{
    public GameObject blueTurtle;
    public GameObject redTurtle;

    void Start()
    {
        int turtle = PlayerPrefs.GetInt("TurtleColor", 0);

        if (blueTurtle != null)
            blueTurtle.SetActive(turtle == 0);

        if (redTurtle != null)
            redTurtle.SetActive(turtle == 1);
    }
}