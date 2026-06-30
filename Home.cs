using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class HomeScreenManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button playButton;
    public Button soundButton;
    public Button settingsButton;

    [Header("Objects")]
    public RectTransform logoRect;

    [Header("Scene")]
    public string nextScene = "CategoryScene";

    [Header("Animation")]
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.08f;

    public float logoFloatAmount = 10f;
    public float logoFloatSpeed = 2f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip buttonClick;

    private RectTransform playRect;

    private Vector3 playOriginalScale;
    private Vector2 logoOriginalPos;

    void Start()
    {
        // Automatically get Play Button RectTransform
        if (playButton != null)
        {
            playRect = playButton.GetComponent<RectTransform>();
            playOriginalScale = playRect.localScale;

            playButton.onClick.AddListener(OnPlayClicked);
        }
        else
        {
            Debug.LogError("Play Button is not assigned!");
        }

        // Logo
        if (logoRect != null)
        {
            logoOriginalPos = logoRect.anchoredPosition;
        }

        // Button Listeners
        if (soundButton != null)
            soundButton.onClick.AddListener(OnSoundClicked);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);
    }

    void Update()
    {
        if (playRect != null)
            AnimatePlayButton();

        if (logoRect != null)
            AnimateLogo();
    }

    void AnimatePlayButton()
    {
        float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        playRect.localScale = playOriginalScale * scale;
    }

    void AnimateLogo()
    {
        Vector2 pos = logoOriginalPos;
        pos.y += Mathf.Sin(Time.time * logoFloatSpeed) * logoFloatAmount;
        logoRect.anchoredPosition = pos;
    }

    void OnPlayClicked()
    {
        PlaySound();
        StartCoroutine(PlayAnimation());
    }

    IEnumerator PlayAnimation()
    {
        if (playRect != null)
        {
            playRect.localScale = playOriginalScale * 0.85f;
            yield return new WaitForSeconds(0.1f);
            playRect.localScale = playOriginalScale;
        }

        SceneManager.LoadScene(nextScene);
    }

    void OnSoundClicked()
    {
        PlaySound();
        AudioListener.volume = AudioListener.volume == 0 ? 1 : 0;
    }

    void OnSettingsClicked()
    {
        PlaySound();
        Debug.Log("Settings Clicked");
    }

    void PlaySound()
    {
        if (audioSource != null && buttonClick != null)
        {
            audioSource.PlayOneShot(buttonClick);
        }
    }
}