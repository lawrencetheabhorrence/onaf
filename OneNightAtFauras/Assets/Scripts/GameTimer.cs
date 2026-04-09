using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public bool timerOn;
    public float timeRemaining;
    public TextMeshProUGUI timerText;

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
        if(timeRemaining >= 0 && timerOn)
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
        float min = Mathf.FloorToInt(timer / 60);
        float sec = Mathf.FloorToInt(timer % 60);

        timerText.text = string.Format("{00} : {1:00} AM", min, sec);
    }

    public void switchToMainRoom()
    {
        SceneManager.LoadScene("MainRoom");
    }
    public void switchToLaptop()
    {
        SceneManager.LoadScene("Laptop");
    }
}
