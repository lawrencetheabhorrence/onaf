using UnityEngine;
using UnityEngine.Scripting;

public class GoToTerminal : MonoBehaviour
{
    public GameObject TerminalScreen;
    public GameObject CameraScreen;
    public GameObject LaptopScreen;

    void Awake()
    {
        if (TerminalScreen != null) TerminalScreen.SetActive(false);
        if (CameraScreen != null) CameraScreen.SetActive(false);
        if (LaptopScreen != null) LaptopScreen.SetActive(true);
    }

    public void goToTerminalSystem()
    {
        TerminalScreen.SetActive(true);
        CameraScreen.SetActive(false);
        LaptopScreen.SetActive(false);
    }

    public void goToCameraSystem()
    {
        TerminalScreen.SetActive(false);
        CameraScreen.SetActive(true);
        LaptopScreen.SetActive(false);
    }

    public void goToLaptopScreen()
    {
        TerminalScreen.SetActive(false);
        CameraScreen.SetActive(false);
        LaptopScreen.SetActive(true);
    }
}