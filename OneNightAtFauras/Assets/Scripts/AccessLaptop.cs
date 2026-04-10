using UnityEngine;
using UnityEngine.SceneManagement;

public class AccessLaptop : MonoBehaviour
{
    public GameObject mainRoomCanvas;

    public void AccessLaptopButton()
    {
        mainRoomCanvas.SetActive(false);
        SceneManager.LoadScene("Laptop", LoadSceneMode.Additive);
    }
}