using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardAI : MonoBehaviour
{
    public enum GuardState { Inactive, OnCamera, AtDoor }

    public GuardState currentState = GuardState.Inactive;

    public float minSpawnDelay = 20f;
    public float maxSpawnDelay = 40f;
    public float timeOnCamera = 8f;
    public float timeAtDoor = 5f;

    private float timer;
    public bool isLeftDoor;

    public GameObject guardSpriteLeft;
    public GameObject guardSpriteRight;

    private HideButton hideButton;
    [SerializeField] private AudioClip doorEnterClip;
    [SerializeField] private AudioClip doorCloseClip;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        guardSpriteLeft.SetActive(false);
        guardSpriteRight.SetActive(false);
        StartInactive();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (hideButton == null)
            hideButton = FindObjectOfType<HideButton>();

        switch (currentState)
        {
            case GuardState.Inactive:
                if (timer <= 0) AppearOnCamera();
                break;

            case GuardState.OnCamera:
                if (timer <= 0) MoveToDoor();
                break;

            case GuardState.AtDoor:
                if (hideButton != null)
                {
                    bool correctHide = (isLeftDoor && hideButton.isHidingLeft) ||
                                       (!isLeftDoor && hideButton.isHidingRight);
                    if (!correctHide)
                        TriggerGameOver();
                    else if (timer <= 0)
                        Despawn();
                }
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
        Debug.Log("Guard on camera! " + (isLeftDoor ? "Left Door" : "Right Door"));
    }

    void MoveToDoor()
    {
        currentState = GuardState.AtDoor;
        timer = timeAtDoor;
        // Guard enter door SFX
        SoundFXManager.instance.PlaySoundFXClip(doorEnterClip, transform, 1f);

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
        // Guard exit door SFX
        SoundFXManager.instance.PlaySoundFXClip(doorCloseClip, transform, 1f);
        Debug.Log("Guard despawned.");
        StartInactive();
    }

    void TriggerGameOver()
    {
        Debug.Log("Game Over! Player was caught!");
        guardSpriteLeft.SetActive(false);
        guardSpriteRight.SetActive(false);
        currentState = GuardState.Inactive;
        Destroy(gameObject);
        SceneManager.LoadScene("GameOver");
    }
}