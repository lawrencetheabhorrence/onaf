using System;
using System.Collections;
using UnityEngine;

public class TaskRunner : MonoBehaviour
{
    public static TaskRunner Instance;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RunTask(float speed, System.Action onComplete)
    {
        StartCoroutine(TaskRoutine(speed, onComplete));
    }

    IEnumerator TaskRoutine(float speed, System.Action onComplete)
    {
        float progress = 0f;

        while (progress < 1f)
        {
            progress += speed * Time.deltaTime;
            yield return null;
        }

        onComplete?.Invoke();
    }
}