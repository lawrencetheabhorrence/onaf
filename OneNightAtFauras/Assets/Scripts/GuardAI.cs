using UnityEngine;

public class GuardAI : MonoBehaviour
{
    public enum GuardState { Inactive, OnCamera, AtDoor }

    public GuardState currentState = GuardState.Inactive;

    public float minSpawnDelay = 6f;
    public float maxSpawnDelay = 7f;
    public float timeOnCamera = 7f;
    public float timeAtDoor = 6f;

    private float timer;
    private bool isLeftDoor;

    public GameObject guardSpriteLeft;
    public GameObject guardSpriteRight;

    void Start()
    {
        guardSpriteLeft.SetActive(false);
        guardSpriteRight.SetActive(false);
        StartInactive();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        switch (currentState)
        {
            case GuardState.Inactive:
                if (timer <= 0) AppearOnCamera();
                break;

            case GuardState.OnCamera:
                if (timer <= 0) MoveToDoor();
                break;

            case GuardState.AtDoor:
                if (timer <= 0) Despawn();
                break;
        }
    }

    void StartInactive()
    {
        currentState = GuardState.Inactive;
        timer = Random.Range(minSpawnDelay, maxSpawnDelay);
        isLeftDoor = Random.value > 0.5f;
        Debug.Log("Guard inactive. Next spawn in: " + timer);
    }

    void AppearOnCamera()
    {
        currentState = GuardState.OnCamera;
        timer = timeOnCamera;
        // no sprite showing here!
        Debug.Log("Guard on camera! " + (isLeftDoor ? "Left Door" : "Right Door"));
    }

    void MoveToDoor()
    {
        currentState = GuardState.AtDoor;
        timer = timeAtDoor;

        if (isLeftDoor)
            guardSpriteLeft.SetActive(true);
        else
            guardSpriteRight.SetActive(true);

        Debug.Log("Guard at door! " + (isLeftDoor ? "Left Door" : "Right Door"));
    }

    void Despawn()
    {
        guardSpriteLeft.SetActive(false);
        guardSpriteRight.SetActive(false);
        Debug.Log("Guard despawned.");
        StartInactive();
    }
}