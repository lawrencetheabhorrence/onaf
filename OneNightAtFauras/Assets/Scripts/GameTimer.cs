using TMPro;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public bool timerOn;
    public float timeRemaining = 0;
    public TextMeshProUGUI timerText;
    public int hour;

    void Start()
    {
        timerOn = true;
        if (PlayerPrefs.HasKey("timeValue"))
        {
            timeRemaining = PlayerPrefs.GetFloat("timeValue");
        }

    }

    void Update()
    {

        if (timeRemaining >= 0 && timerOn)
        {
            timeRemaining += Time.deltaTime;
            PlayerPrefs.SetFloat("timeValue", timeRemaining);
            updateTimer(timeRemaining);
        }
        else
        {
            timerOn = false;
        }
    }

    void updateTimer(float timer)
    {
        timer += 1;
        
        hour = Mathf.FloorToInt(timer / 2 ); //divsor is amount of seconds for each in-game hour
        if (hour == 0)
        {
            hour = 12;
        }
        timerText.text = string.Format("{00} AM", hour );
    }

    public void switchToMainRoom()
    {
        SceneManager.LoadScene("MainRoom");
    }
    public void switchToLaptop()
    {
        SceneManager.LoadScene("Laptop");
    }

    public void ResetTimer()
    {
        PlayerPrefs.DeleteKey("timeValue");
    }

    public void OnApplicationQuit()
    {
        ResetTimer();
    }

    public void CheckLosingConditions()
    {
        if (hour >= 6)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
