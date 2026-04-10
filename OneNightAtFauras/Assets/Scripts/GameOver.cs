using UnityEngine;
using UnityEngine.UI;

public class GameOverSequence : MonoBehaviour
{
    public GameObject jumpscareImage;
    public GameObject blackScreen;
    public float jumpscareTime = 2f;

    private float timer;

    void Start()
    {
        jumpscareImage.SetActive(true);
        blackScreen.SetActive(false);
        timer = jumpscareTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            jumpscareImage.SetActive(false);
            blackScreen.SetActive(true);
        }
    }
}