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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        leftButton.onClick.AddListener(HideLeft);
        rightButton.onClick.AddListener(HideRight);
        leftUnhideButton.onClick.AddListener(Unhide);
        rightUnhideButton.onClick.AddListener(Unhide);

        //negated position because the backdrop is moving, not the camera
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
    }

    void HideLeft() {
        if (!inTransition) {
            Debug.Log("Hiding Left");
            prehidePosition = transform.position;
            Move(leftHidePoint);
        }
    }


    void HideRight() {
        if (!inTransition) {
            Debug.Log("Hiding Right");
            prehidePosition = transform.position;
            Move(rightHidePoint);
        }
    }

    void Unhide()
    {
        if(!inTransition){
            Debug.Log("Visible");
            Move(prehidePosition);
        }
    }


    void Update() {
        if (inTransition) {
            Debug.Log("Hide moving");
            float distCovered = (Time.time - startTime) * speed;
            float fracJourney = distCovered / journeyLength;
            transform.position = Vector3.Lerp(startPosition, endPosition, fracJourney);
            if (transform.position == endPosition) {
                inTransition = false;
            }
        }
    }
}
