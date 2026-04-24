using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static TaskManager;

public class TaskManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text taskOutput;

    public TextAsset taskJSON;
    public TextAsset taskSavedJSON;
    public TaskList taskList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (taskSavedJSON != null && taskSavedJSON.text.Trim() != "")
        {
            taskList = JsonUtility.FromJson<TaskList>(taskSavedJSON.text);
        }
        else
        {
            taskList = JsonUtility.FromJson<TaskList>(taskJSON.text);
        }
        UpdateTaskOutput();
    }

    void Update()
    {
        Debug.Log(taskList.tasks.Count);
    }

    [System.Serializable]
    public class Task
    {
        public string type;
        public string target;

        public Task(string type, string target)
        {
            this.type = type;
            this.target = target;
        }
    }

    [System.Serializable]
    public class TaskList
    {
        public List<Task> tasks;

        public string taskListString()
        {
            string taskListText = "";
            foreach (Task t in this.tasks)
            {
                taskListText += "- " + char.ToUpper(t.type[0]) + t.type.Substring(1) + " \"" + t.target + "\"\n";
            }
            return taskListText;
        }

    }

    public void addTask(Task task)
    {
        taskList.tasks.Add(task);
        UpdateTaskOutput();
    }

    public void completeTask(Task task)
    {
        Debug.Log("task " + task.type + " " + task.target + " is completing");
        taskList.tasks.Remove(task);
        Debug.Log("task " + task.type + " " + task.target + " is completed");
        UpdateTaskOutput();
        SaveTasks();
    }

    public Task searchTask(string type, string name)
    {
        return taskList.tasks.Find((t) => (t.type.ToLower() == type) && (t.target == name));
    }

    void UpdateTaskOutput()
    {
        taskOutput.text = taskList.taskListString();
        Canvas.ForceUpdateCanvases();
    }

    void SaveTasks()
    {
        var json = JsonUtility.ToJson(taskList);
        StreamWriter sw = new StreamWriter("Assets/Scripts/tasks_save.json");
        sw.Write(json);
        sw.Close();
    }

    private void OnDestroy()
    {
        Debug.Log("TaskManager OnDestroy");
        SaveTasks();
    }
}
