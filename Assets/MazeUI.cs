using UnityEngine;
using UnityEngine.UI;

public class MazeUI : MonoBehaviour
{
    public MazeGenerator mazeGenerator;
    public Button changeMazeButton;

    private GameTimer gameTimer; // no need to assign manually
    public Text winText;         // you will drag this only

    void Start()
    {
        changeMazeButton.onClick.AddListener(OnChangeMaze);

        // Automatically find GameTimer on the Player (Ball)
        gameTimer = FindObjectOfType<GameTimer>();
    }

    void OnChangeMaze()
    {
        // Regenerate maze
        if (mazeGenerator != null)
            mazeGenerator.GenerateNewMaze();

        // Re-find GameTimer because ball is repositioned or recreated
        gameTimer = FindObjectOfType<GameTimer>();

        // Reset Timer
        if (gameTimer != null)
            gameTimer.ResetTimer();

        // Clear Win Text
        if (winText != null)
            winText.text = "";
    }
}
