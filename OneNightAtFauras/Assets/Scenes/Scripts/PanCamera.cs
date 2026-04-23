using UnityEngine;
using UnityEngine.InputSystem;

public class PanCamera : MonoBehaviour
{
    InputAction mouseAction;
    public float panSpeed = 30;
    const float minXTransform = -200;
    const float maxXTransform = 0;
    [SerializeField] private AudioClip backgroundSoundClip;

    void Start() {
        mouseAction = InputSystem.actions.FindAction("PanCamera");
        SoundManager.instance.LoopSoundClip(backgroundSoundClip, transform, 1f);
    }

    void Update() {
        Vector2 mousePos = mouseAction.ReadValue<Vector2>();
        if (transform.position.y > 0) { return; } // disable camera panning when hiding
        if (mousePos.x <= Screen.width * 0.2 && transform.position.x < maxXTransform) {
            transform.position = transform.position + (Vector3.right * panSpeed * Time.deltaTime);
        } else if (mousePos.x >= Screen.width * 0.8 && transform.position.x > minXTransform) {
            transform.position = transform.position + (Vector3.left * panSpeed * Time.deltaTime);
        }
    }
}
