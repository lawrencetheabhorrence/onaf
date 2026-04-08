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

    public bool finished = false;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void Start()
    {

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
        StopAllCoroutines(); // prevents leftover ClosePopup()
        slider.interactable = true; // reset greyed-out state
        slider.value = 0f;

        fillSpeed = givenFillSpeed;
        targetProgress = 1f;
        finished = false;
    }

    IEnumerator ClosePopup()
    {
        yield return new WaitForSeconds(2f);

        popupWindow.SetActive(false);

        // RESET AFTER FINISH
        slider.value = 0f;
        targetProgress = 0f;
        finished = false;

        slider.interactable = true; // VERY IMPORTANT
    }
}