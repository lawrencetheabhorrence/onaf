using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgressBar : MonoBehaviour
{
    private Slider slider;

    public float fillSpeed = 1f;
    private bool running = false;

    public TMP_Text ProgressBarText;
    public GameObject popupWindow;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void OnEnable()
    {
        // IMPORTANT: reset every time UI is shown
        ResetBar();
    }

    void Update()
    {
        if (!running) return;

        slider.value += fillSpeed * Time.deltaTime;

        if (slider.value >= 1f)
        {
            slider.value = 1f;
            running = false;

            ProgressBarText.text = "Task finished...";

            Invoke(nameof(ClosePopup), 2f);
        }
    }

    public void StartProgress(float speed)
    {
        fillSpeed = speed;
        ResetBar();
        running = true;
    }

    void ResetBar()
    {
        StopAllCoroutines();
        CancelInvoke();

        slider.value = 0f;
        running = false;

        if (ProgressBarText != null)
            ProgressBarText.text = "Processing...";
    }

    void ClosePopup()
    {
        if (popupWindow != null)
            popupWindow.SetActive(false);

        ResetBar();
    }
}