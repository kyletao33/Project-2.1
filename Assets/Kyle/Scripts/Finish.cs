using UnityEngine;

public class Finish : MonoBehaviour
{
    public GameObject winUI;
    public LevelTimer levelTimer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Time.timeScale = 0;
            winUI.SetActive(true);
            levelTimer.StopTimer();
        }
    }
}
