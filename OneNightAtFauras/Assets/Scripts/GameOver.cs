using UnityEngine;
using UnityEngine.UI;

public class GameOverSequence : MonoBehaviour
{
    public GameObject jumpscareImage;
    public GameObject blackScreen;
    public float jumpscareTime = 1.5f;

    public float startScale = 2f;
    public float endScale = 5f;
    public int scenario = 0;

    private float timer;
    [SerializeField] private AudioClip[] gameOverSoundClips;


    void Start()
    {
        jumpscareImage.SetActive(true);
        blackScreen.SetActive(false);

        timer = jumpscareTime;

        //Set initial scale
        jumpscareImage.transform.localScale = Vector3.one * startScale;

        SoundManager.instance.PlayRandomSoundClip(gameOverSoundClips, transform, 1f);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        float t = 1f - (timer / jumpscareTime);

        float scale = Mathf.Lerp(startScale, endScale, t);
        jumpscareImage.transform.localScale = Vector3.one * scale;

        if (timer <= 0)
        {
            jumpscareImage.SetActive(false);
            blackScreen.SetActive(true);
        }
    }
}