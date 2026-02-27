using UnityEngine;
using UnityEngine.UI;

public class HideButton : MonoBehaviour
{
    public Button leftButton, rightButton, leftUnhideButton, rightUnhideButton;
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

        leftHidePoint = new Vector3(-32, 100, 0);
        rightHidePoint = new Vector3(-182, 100, 0);
    }

    void HideLeft() {
        if (!inTransition) {
            Debug.Log("Hiding");
            inTransition = true;
            startTime = Time.time;
            prehidePosition = transform.position;
            startPosition = transform.position;
            endPosition = leftHidePoint;
            journeyLength = Vector3.Distance(startPosition, endPosition);
        }
    }

    void Unhide()
    {
        if(!inTransition){
            Debug.Log("Visible");
            inTransition = true;
            startTime = Time.time;
            startPosition = transform.position;
            endPosition = prehidePosition;
            journeyLength = Vector3.Distance(startPosition, endPosition);
        }
    }

    void HideRight() {
        if (!inTransition) {
            inTransition = true;
            startTime = Time.time;
            prehidePosition = transform.position;
            startPosition = transform.position;
            endPosition = rightHidePoint;
            journeyLength = Vector3.Distance(startPosition, endPosition);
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
