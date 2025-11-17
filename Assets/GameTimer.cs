using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public Text timerText;

    private float elapsedTime = 0f;
    private bool timerRunning = false;
    private bool gameFinished = false; // 👈 NEW

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        UpdateTimerUI();
    }

    void Update()
    {
        // ✅ Do NOTHING if the game is finished
        if (gameFinished)
            return;

        // ✅ Start timer when ball moves first time
        if (!timerRunning && rb.linearVelocity.magnitude > 0.15f)
        {
            timerRunning = true;
        }

        // ✅ Update timer only when running
        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    public void StopTimer()
    {
        timerRunning = false;
        gameFinished = true; // 👈 Prevent restart after win
    }

    public void ResetTimer()
    {
        elapsedTime = 0f;
        timerRunning = false;
        gameFinished = false; // 👈 Allow game to start fresh
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        timerText.text = "Time: " + elapsedTime.ToString("F2");
    }
}
