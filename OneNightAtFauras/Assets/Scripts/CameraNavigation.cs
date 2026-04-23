// using UnityEngine;

// public class CameraNavigation : MonoBehaviour
// {
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     public GameObject Camera1_NoGuard;
//     public GameObject Camera2_NoGuard;

//     void Awake()
//     {
//         if (Camera1_NoGuard != null) Camera1_NoGuard.SetActive(true);
//         if (Camera2_NoGuard != null) Camera2_NoGuard.SetActive(false);
//     }

//     public void goToCamera1()
//     {
//         Camera1_NoGuard.SetActive(true);
//         Camera2_NoGuard.SetActive(false);
//     }

//     public void goToCamera2()
//     {
    
//         Camera1_NoGuard.SetActive(false);
//         Camera2_NoGuard.SetActive(true);
//     }
// }

using UnityEngine;

public class CameraNavigation : MonoBehaviour
{
    public CanvasGroup Camera1_NoGuard;
    public CanvasGroup Camera2_NoGuard;
    [SerializeField] private AudioClip switchCameraClip;

    void Awake()
    {
        Show(Camera1_NoGuard);
        Hide(Camera2_NoGuard);
    }

    public void goToCamera1()
    {
        Show(Camera1_NoGuard);
        Hide(Camera2_NoGuard);
    }

    public void goToCamera2()
    {
        Hide(Camera1_NoGuard);
        Show(Camera2_NoGuard);
    }

    void Show(CanvasGroup cg)
    {
        cg.alpha = 1;
        cg.interactable = true;
        cg.blocksRaycasts = true;
        // play soundFXObject
        SoundFXManager.instance.PlaySoundFXClip(switchCameraClip, transform, 1f);
    }

    void Hide(CanvasGroup cg)
    {
        cg.alpha = 0;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }
}