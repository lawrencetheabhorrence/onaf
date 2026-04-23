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
    CanvasGroup TerminalScreen;
    CanvasGroup CameraScreen;
    CanvasGroup LaptopScreen;
    [SerializeField] private AudioClip[] transitionSoundClips;

    void Awake()
    {
        TerminalScreen = GameObject.Find("TerminalScreen").GetComponent<CanvasGroup>();
        CameraScreen = GameObject.Find("CameraScreen").GetComponent<CanvasGroup>();
        LaptopScreen = GameObject.Find("LaptopScreen").GetComponent<CanvasGroup>();
        Show(LaptopScreen);
        Hide(TerminalScreen);
        Hide(CameraScreen);
    }

    public void goToTerminalSystem()
    {
        Show(TerminalScreen);
        Hide(CameraScreen);
        Hide(LaptopScreen);
        SoundManager.instance.PlayRandomSoundClip(transitionSoundClips, transform, 1f);
    }

    public void goToCameraSystem()
    {
        Show(CameraScreen);
        Hide(TerminalScreen);
        Hide(LaptopScreen);
        SoundManager.instance.PlayRandomSoundClip(transitionSoundClips, transform, 1f);
    }

    public void goToLaptopScreen()
    {
        Show(LaptopScreen);
        Hide(TerminalScreen);
        Hide(CameraScreen);
        SoundManager.instance.PlayRandomSoundClip(transitionSoundClips, transform, 1f);
    }

    void Show(CanvasGroup cg)
    {
        cg.alpha = 1;
        cg.interactable = true;
        cg.blocksRaycasts = true;
    }

    void Hide(CanvasGroup cg)
    {
        cg.alpha = 0;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }
}