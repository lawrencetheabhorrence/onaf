using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverSequence : MonoBehaviour
{
    public GameObject jumpscareImage;
    public GameObject blackScreen;
    public Button retryButton;
    public float jumpscareTime = 1.5f;

    public float startScale = 2f;
    public float endScale = 5f;

    private float timer;
    private bool hasTriggeredGameOver = false;
    [SerializeField] private AudioClip jumpscareClip;
    [SerializeField] private AudioClip gameoverClip;

    void Start()
    {
        jumpscareImage.SetActive(true);
        blackScreen.SetActive(false);

        timer = jumpscareTime;

        //Set initial scale
        jumpscareImage.transform.localScale = Vector3.one * startScale;
        // play jumpscareSFX
        SoundFXManager.instance.PlaySoundFXClip(jumpscareClip, transform, 1f);

        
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
            // stop jumpscare SFX
            SoundFXManager.instance.StopSound();

            if (timer <= 0 && !hasTriggeredGameOver)
            {
                hasTriggeredGameOver = true;

                jumpscareImage.SetActive(false);
                blackScreen.SetActive(true);
                // play gameoverSFX
                SoundFXManager.instance.PlaySoundFXClip(gameoverClip, transform, 1f);
            }
        }
        
        retryButton.onClick.AddListener(RetryGame);
    }

    public void RetryGame()
    {
        SceneManager.LoadScene("MainMenu");
        PlayerPrefs.DeleteAll();
    }
}