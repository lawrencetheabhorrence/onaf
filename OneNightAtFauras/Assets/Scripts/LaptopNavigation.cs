// using UnityEngine;
// using UnityEngine.Scripting;

// public class GoToTerminal : MonoBehaviour
// {
//     public GameObject TerminalScreen;
//     public GameObject CameraScreen;
//     public GameObject LaptopScreen;

//     void Awake()
//     {
//         if (TerminalScreen != null) TerminalScreen.SetActive(false);
//         if (CameraScreen != null) CameraScreen.SetActive(false);
//         if (LaptopScreen != null) LaptopScreen.SetActive(true);
//     }

//     public void goToTerminalSystem()
//     {
//         TerminalScreen.SetActive(true);
//         CameraScreen.SetActive(false);
//         LaptopScreen.SetActive(false);
//     }

//     public void goToCameraSystem()
//     {
//         TerminalScreen.SetActive(false);
//         CameraScreen.SetActive(true);
//         LaptopScreen.SetActive(false);
//     }

//     public void goToLaptopScreen()
//     {
//         TerminalScreen.SetActive(false);
//         CameraScreen.SetActive(false);
//         LaptopScreen.SetActive(true);
//     }
// }

using UnityEngine;

public class GoToTerminal : MonoBehaviour
{
    public CanvasGroup TerminalScreen;
    public CanvasGroup CameraScreen;
    public CanvasGroup LaptopScreen;
    [SerializeField] private AudioClip switchScreenClip;
    [SerializeField] private AudioClip camStaticClip;

    void Awake()
    {
        Show(LaptopScreen);
        Hide(TerminalScreen);
        Hide(CameraScreen);
    }

    public void goToTerminalSystem()
    {
        Show(TerminalScreen);
        Hide(CameraScreen);
        Hide(LaptopScreen);
        SoundFXManager.instance.StopLoopingSound();
    }

    public void goToCameraSystem()
    {
        Show(CameraScreen);
        Hide(TerminalScreen);
        Hide(LaptopScreen);
        // play looping camera soundFXObject
        SoundFXManager.instance.PlayLoopingSound(camStaticClip, 1f);
    }

    public void goToLaptopScreen()
    {
        Show(LaptopScreen);
        Hide(TerminalScreen);
        Hide(CameraScreen);
        SoundFXManager.instance.StopLoopingSound();
    }

    void Show(CanvasGroup cg)
    {
        cg.alpha = 1;
        cg.interactable = true;
        cg.blocksRaycasts = true;
        // play soundFXObject
        SoundFXManager.instance.PlaySoundFXClip(switchScreenClip, transform, 1f);
    }

    void Hide(CanvasGroup cg)
    {
        cg.alpha = 0;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }
}