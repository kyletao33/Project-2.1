using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text finalTimeText;

    private float elapsedTime;
    private bool timerRunning = true;

    void Update()
    {
        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
    }

    public void StopTimer()
    {
        if (!timerRunning)
            return;

        timerRunning = false;

        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        string finalTime = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (finalTimeText != null)
        {
            finalTimeText.text = "Final Time: " + finalTime;
            finalTimeText.gameObject.SetActive(true);
        }

        Debug.Log("Level Completed! Time: " + finalTime);
    }
}