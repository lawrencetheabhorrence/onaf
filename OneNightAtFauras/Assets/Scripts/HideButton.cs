using UnityEngine;
using UnityEngine.UI;

public class HideButton : MonoBehaviour
{
    public Button leftButton, rightButton, leftUnhideButton, rightUnhideButton;
    public GameObject leftHideView, rightHideView;
    private float startTime;
    public float speed = 1.0F;
    private float journeyLength;
    private bool inTransition = false;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 prehidePosition;
    private Vector3 leftHidePoint;
    private Vector3 rightHidePoint;

    public bool isHiding = false;
    public bool isHidingLeft = false;
    public bool isHidingRight = false;
    [SerializeField] private AudioClip hideSoundClip;

    void Start()
    {
        leftButton.onClick.AddListener(HideLeft);
        rightButton.onClick.AddListener(HideRight);
        leftUnhideButton.onClick.AddListener(Unhide);
        rightUnhideButton.onClick.AddListener(Unhide);

        leftHidePoint = -leftHideView.transform.localPosition;
        rightHidePoint = -rightHideView.transform.localPosition;
    }

    void Move(Vector3 destination)
    {
        inTransition = true;
        startTime = Time.time;
        startPosition = transform.position;
        endPosition = destination;
        journeyLength = Vector3.Distance(startPosition, endPosition);
        // play soundFXObject (full volume default)
        SoundFXManager.instance.PlaySoundFXClip(hideSoundClip, transform, 1f);
    }

    void HideLeft() {
        if (!inTransition) {
            prehidePosition = transform.position;
            Move(leftHidePoint);
            isHiding = true;
            isHidingLeft = true;
            isHidingRight = false;
        }
    }

    void HideRight() {
        if (!inTransition) {
            prehidePosition = transform.position;
            Move(rightHidePoint);
            isHiding = true;
            isHidingLeft = false;
            isHidingRight = true;
        }
    }

    void Unhide()
    {
        if(!inTransition){
            Move(prehidePosition);
            isHiding = false;
            isHidingLeft = false;
            isHidingRight = false;
        }
    }

    void Update() {
        if (inTransition) {
            float distCovered = (Time.time - startTime) * speed;
            float fracJourney = distCovered / journeyLength;
            transform.position = Vector3.Lerp(startPosition, endPosition, fracJourney);
            if (transform.position == endPosition) {
                inTransition = false;
            }
        }
    }
}