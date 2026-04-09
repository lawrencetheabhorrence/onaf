using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ProgressBar : MonoBehaviour
{
    private Slider slider;
    public float fillSpeed;
    private float targetProgress = 0;

    public TMP_Text ProgressBarText;
    public GameObject popupWindow;

    public bool finished = true;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void Start()
    {
        finished = true;
    }
    void Update()
    {
        if (slider.value < targetProgress)
        {
            slider.value += fillSpeed * Time.deltaTime;
        }

        if (!finished && slider.value >= 1f)
        {
            finished = true;
            ProgressBarText.text = "Task finished...";
            StartCoroutine(ClosePopup());
        }
    }

    public void StartProgress(float givenFillSpeed)
    {
        slider.value = 0;
        fillSpeed = givenFillSpeed;
        targetProgress = 1f;
        finished = false;
    }

    IEnumerator ClosePopup()
    {
        yield return new WaitForSeconds(2f);
        popupWindow.SetActive(false);
    }
}