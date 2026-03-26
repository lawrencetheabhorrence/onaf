using UnityEngine;

public class CameraNavigation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Camera1_NoGuard;
    public GameObject Camera2_NoGuard;

    void Awake()
    {
        if (Camera1_NoGuard != null) Camera1_NoGuard.SetActive(true);
        if (Camera2_NoGuard != null) Camera2_NoGuard.SetActive(false);
    }

    public void goToCamera1()
    {
        Camera1_NoGuard.SetActive(true);
        Camera2_NoGuard.SetActive(false);
    }

    public void goToCamera2()
    {
    
        Camera1_NoGuard.SetActive(false);
        Camera2_NoGuard.SetActive(true);
    }
}
