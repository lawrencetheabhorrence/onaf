using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GoOffice : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(loadOffice());
    }

    IEnumerator loadOffice() 
    {
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene("MainRoom");
    }
    public void GoBackToOffice()
    {
        SceneManager.LoadScene("MainRoom");
    }
}
