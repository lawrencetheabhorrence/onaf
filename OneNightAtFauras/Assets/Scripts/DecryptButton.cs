using TMPro;
using UnityEngine;
using System.Collections;

public class DecryptButton : MonoBehaviour
{
    public GameObject popupWindow;
    public ProgressBar progressBar;
    public TMP_Text buttonText;     // Text on the button
    public TMP_Text popupText;      // Text inside popup
    public DecryptButton[] buttons; 
    public float buttonFillSpeed;
    public void StartDecrypt()
    {
        popupText.text = buttonText.text;
        popupWindow.SetActive(true);
        foreach (DecryptButton i in buttons)
        {
            i.gameObject.SetActive(false);
        }
        progressBar.StartProgress(buttonFillSpeed);
        StartCoroutine(WaitForFinish());
    }

    public void ReturnButtons()
    {
        if (progressBar.finished == true)
        {
            foreach (DecryptButton i in buttons)
            {
                i.gameObject.SetActive(true);
            }
        }
        
    }

    IEnumerator WaitForFinish()
    {
        while (!progressBar.finished)
        {
            yield return null;
        }
        yield return new WaitForSeconds(2f);
        ReturnButtons();
    }
}