using UnityEngine;
using UnityEngine.UI;

public class GoalTrigger : MonoBehaviour
{
    public Text win;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            win.text = "You Win!";
            
            GameTimer timer = other.GetComponent<GameTimer>();
            if (timer != null)
                timer.StopTimer();
        }
    }
}
