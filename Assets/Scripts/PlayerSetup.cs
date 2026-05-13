using UnityEngine;

public class PlayerSetup : MonoBehaviour

// Sets up the selected turtle at the start of the game.
// Activates the chosen turtle color, assigns the camera
// to follow the active turtle, and connects the UI
// with the turtle's TrashPickup component.

{
    public GameObject blueTurtle;
    public GameObject redTurtle;

    public CameraFollow cameraFollow;
    public UIManager uiManager;

    void Start()
    {
        int turtle = PlayerPrefs.GetInt("TurtleColor", 0);

        bool blueSelected = turtle == 0;

        blueTurtle.SetActive(blueSelected);
        redTurtle.SetActive(!blueSelected);

        GameObject activeTurtle =
            blueSelected ? blueTurtle : redTurtle;

        // Camera
        if (cameraFollow != null)
        {
            cameraFollow.target = activeTurtle.transform;
        }

        // UI
        if (uiManager != null)
        {
            TrashPickup pickup =
                activeTurtle.GetComponent<TrashPickup>();

            uiManager.pickup = pickup;
        }
    }
}