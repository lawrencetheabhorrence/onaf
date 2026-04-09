using System.Collections.Generic;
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
    public TaskManager taskManager;


    void Start()
    {
        timerOn = true;
        if (PlayerPrefs.HasKey("timeValue"))
        {
            timeRemaining = PlayerPrefs.GetFloat("timeValue");
        }
        taskManager = FindObjectOfType<TaskManager>(); //as far as I'm aware, TaskManager is only created when you open the laptop / go to Laptop scene
        
    }

    void Update()
    {
        if (taskManager != null)
        {
            {
                Debug.Log("Found one!");
            }
        }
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
        CheckLosingConditions();
        CheckWinningConditions();
    }

    void updateTimer(float timer)
    {
        timer += 1;
        hour = Mathf.FloorToInt(timer / 85);

        if (hour == 0)
        {
            hour = 12;
        }

        if (timerText != null)
        {
            timerText.text = hour + " AM";
        }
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
        if (hour == 6)
        {
            timerOn = false;
            Debug.Log("You've ran out of time!");
            SceneManager.LoadScene("GameOver");
        }
    }

    public void CheckWinningConditions()
    {
        if (taskManager != null &&
            taskManager.taskList != null &&
            taskManager.taskList.tasks != null &&
            taskManager.taskList.tasks.Count == 0)
        {
            Debug.Log("You won!");
            SceneManager.LoadScene("GameOver");
        }
    }

}
