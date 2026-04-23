using UnityEngine;
using UnityEngine.SceneManagement;

public class GoBackToOffice : MonoBehaviour
{
    public void GoToOffice()
    {
        GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject go in all)
        {
            if (go.name == "Backdrop")
            {
                go.SetActive(true);
                break;
            }
        }
        SceneManager.UnloadSceneAsync("Laptop");
    }
}