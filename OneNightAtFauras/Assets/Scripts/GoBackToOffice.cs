using UnityEngine;
using UnityEngine.SceneManagement;

public class GoBackToOffice : MonoBehaviour
{
    public void GoToOffice()
    {
        SceneManager.LoadScene("MainRoom");
    }
}
