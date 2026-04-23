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
    public int scenario = 0;

    private float timer;
    [SerializeField] private AudioClip[] gameOverSoundClips;

    void Start()
    {
        jumpscareImage.SetActive(true);
        blackScreen.SetActive(false);

        timer = jumpscareTime;

        jumpscareImage.transform.localScale = Vector3.one * startScale;

        SoundManager.instance.PlayRandomSoundClip(gameOverSoundClips, transform, 1f);

        retryButton.onClick.AddListener(RetryGame);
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

    public void RetryGame()
    {
        
        SceneManager.LoadScene("MainMenu");
        PlayerPrefs.DeleteAll();
    }
}