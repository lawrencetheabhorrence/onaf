using UnityEngine;

public class GoToTerminal : MonoBehaviour
{
    public void goToTerminalSystem()
    {
        transform.position = new Vector3(78f, transform.position.y, transform.position.z);
    }

    public void goToCameraSystem()
    {
        transform.position = new Vector3(122f, transform.position.y, transform.position.z);
    }

    public void goToLaptopScreen()
    {
        transform.position = new Vector3(100f, transform.position.y, transform.position.z);
    }
}