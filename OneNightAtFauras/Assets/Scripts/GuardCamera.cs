using UnityEngine;

public class GuardCamIndicator : MonoBehaviour
{
    public GameObject guardCameraLeft;
    public GameObject guardCameraRight;

    private GuardAI guardAI;

    void Update()
    {
        if (guardAI == null)
            guardAI = FindObjectOfType<GuardAI>();

        if (guardAI == null) return;

        if (guardAI.currentState == GuardAI.GuardState.OnCamera)
        {
            if (guardAI.isLeftDoor)
            {
                guardCameraLeft.SetActive(true);
                guardCameraRight.SetActive(false);
            }
            else
            {
                guardCameraLeft.SetActive(false);
                guardCameraRight.SetActive(true);
            }
        }
        else
        {
            guardCameraLeft.SetActive(false);
            guardCameraRight.SetActive(false);
        }
    }
}