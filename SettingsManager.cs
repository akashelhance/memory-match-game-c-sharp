using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SettingsManager : MonoBehaviour
{
    [Header("Buttons")]
    public Button soundButton;
    public Button musicButton;
    public Button rateButton;
    public Button privacyPolicyButton;
    public Button removeAdsButton;
    public Button moreAppsButton;
    public Button backButton;

    [Header("Toggle Display Images")]
    public Image soundToggleImage;
    public Image musicToggleImage;

    [Header("Sprites")]
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;

    [Header("Audio Sources")]
    public AudioSource clickAudioSource;
    public AudioSource toggleAudioSource;
    public AudioSource voiceAudioSource;
    public AudioSource musicAudioSource;
    
    [Header("Audio Clips")]
    public AudioClip buttonClickSound;
    public AudioClip settingsOpenSound;
    public AudioClip kappuAppsSound;
    
    [Header("Toggle Feedback Sounds")]
    public AudioClip soundOnSound;
    public AudioClip soundOffSound;
    public AudioClip musicOnSound;
    public AudioClip musicOffSound;

    [Header("URLs")]
    public string playStoreAppUrl;
    public string privacyPolicyUrl = "https://kappuapps.com/privacy-policy";
    public string kappuAppsDeveloperUrl;

    [Header("Logo")]
    public Button kappuApps;

    private bool soundEnabled = true;
    private bool musicEnabled = true;
    private bool isOpeningKappuApps = false;

    private void Awake()
    {
        ValidateInspectorReferences();
    }

    private void Start()
    {
        if (clickAudioSource != null)
        {
            clickAudioSource.playOnAwake = false;
            clickAudioSource.loop = false;
        }
        if (toggleAudioSource != null)
        {
            toggleAudioSource.playOnAwake = false;
            toggleAudioSource.loop = false;
        }
        if (voiceAudioSource != null)
        {
            voiceAudioSource.playOnAwake = false;
            voiceAudioSource.loop = false;
        }

        soundEnabled = PlayerPrefs.GetInt("Sound", 1) == 1;
        musicEnabled = PlayerPrefs.GetInt("Music", 1) == 1;

        UpdateSoundUI();
        UpdateMusicUI();

        if (soundButton != null) soundButton.onClick.AddListener(() => ExecuteButtonPipeline(soundButton, OnSoundButtonClicked));
        if (musicButton != null) musicButton.onClick.AddListener(() => ExecuteButtonPipeline(musicButton, OnMusicButtonClicked));
        if (rateButton != null) rateButton.onClick.AddListener(() => ExecuteButtonPipeline(rateButton, OnRateButtonClicked));
        if (privacyPolicyButton != null) privacyPolicyButton.onClick.AddListener(() => ExecuteButtonPipeline(privacyPolicyButton, OnPrivacyPolicyButtonClicked));
        if (removeAdsButton != null) removeAdsButton.onClick.AddListener(() => ExecuteButtonPipeline(removeAdsButton, OnRemoveAdsButtonClicked));
        if (moreAppsButton != null) moreAppsButton.onClick.AddListener(() => ExecuteButtonPipeline(moreAppsButton, OnMoreKappuAppsButtonClicked));
        if (backButton != null) backButton.onClick.AddListener(() => ExecuteButtonPipeline(backButton, OnBackButtonClicked));
        if (kappuApps != null) kappuApps.onClick.AddListener(OnKappuAppsClicked);

        // Always play screen introduction sound cleanly on entrance regardless of initial preference states
        if (clickAudioSource != null && settingsOpenSound != null)
        {
            clickAudioSource.PlayOneShot(settingsOpenSound);
        }
        
        StartCoroutine(IntroSequentialPopInAnimationRoutine());
    }

    private void ExecuteButtonPipeline(Button button, System.Action interactionCallback)
    {
        if (button == null) return;
        StartCoroutine(ButtonPressScaleFeedbackRoutine(button.transform, interactionCallback));
    }

    private void OnSoundButtonClicked()
    {
        bool newState = !soundEnabled;

        if (toggleAudioSource != null)
        {
            AudioClip clipToPlay = newState ? soundOnSound : soundOffSound;
            if (clipToPlay != null)
            {
                toggleAudioSource.PlayOneShot(clipToPlay);
            }
        }

        soundEnabled = newState;
        PlayerPrefs.SetInt("Sound", soundEnabled ? 1 : 0);
        PlayerPrefs.Save();
        
        UpdateSoundUI();
    }

    private void OnMusicButtonClicked()
    {
        bool newState = !musicEnabled;

        if (toggleAudioSource != null)
        {
            AudioClip clipToPlay = newState ? musicOnSound : musicOffSound;
            if (clipToPlay != null)
            {
                toggleAudioSource.PlayOneShot(clipToPlay);
            }
        }

        musicEnabled = newState;
        PlayerPrefs.SetInt("Music", musicEnabled ? 1 : 0);
        PlayerPrefs.Save();

        UpdateMusicUI();
    }

    private void OnRateButtonClicked()
    {
        PlaySFX(buttonClickSound);
        if (!string.IsNullOrEmpty(playStoreAppUrl))
        {
            Application.OpenURL(playStoreAppUrl);
        }
    }

    private void OnPrivacyPolicyButtonClicked()
    {
        PlaySFX(buttonClickSound);
        if (!string.IsNullOrEmpty(privacyPolicyUrl))
        {
            Application.OpenURL(privacyPolicyUrl);
        }
    }

    private void OnMoreKappuAppsButtonClicked()
    {
        PlaySFX(buttonClickSound);
        if (!string.IsNullOrEmpty(kappuAppsDeveloperUrl))
        {
            Application.OpenURL(kappuAppsDeveloperUrl);
        }
    }

    private void OnRemoveAdsButtonClicked()
    {
        PlaySFX(buttonClickSound);
        Debug.Log("Remove Ads Clicked");
    }

    private void OnBackButtonClicked()
    {
        PlaySFX(buttonClickSound);
        
        if (Application.CanStreamedLevelBeLoaded("MatchScene"))
        {
            SceneManager.LoadScene("MatchScene");
        }
        else
        {
            Debug.LogError("MatchScene not found in Build Settings. Ensure it is added to Build Profiles.");
        }
    }

    private void OnKappuAppsClicked()
    {
        if (isOpeningKappuApps || kappuApps == null || kappuApps.interactable == false)
            return;

        isOpeningKappuApps = true;
        kappuApps.interactable = false;

        StartCoroutine(ButtonPressScaleFeedbackRoutine(kappuApps.transform, null));
        PlaySFX(buttonClickSound);
        
        if (soundEnabled && voiceAudioSource != null && kappuAppsSound != null)
        {
            // Stop any active clip processing tracks before immediate voice override
            voiceAudioSource.Stop();
            voiceAudioSource.PlayOneShot(kappuAppsSound);
            StartCoroutine(KappuAppsDelayedVoiceURLRoutine(kappuAppsSound.length));
        }
        else
        {
            StartCoroutine(KappuAppsDelayedVoiceURLRoutine(0f));
        }
    }

    private void UpdateSoundUI()
    {
        if (soundToggleImage != null)
        {
            soundToggleImage.sprite = soundEnabled ? soundOnSprite : soundOffSprite;
        }
    }

    private void UpdateMusicUI()
    {
        if (musicToggleImage != null)
        {
            musicToggleImage.sprite = musicEnabled ? musicOnSprite : musicOffSprite;
        }

        if (musicAudioSource != null)
        {
            musicAudioSource.mute = !musicEnabled;
        }
    }

    private void PlaySFX(AudioClip clip)
    {
        if (soundEnabled && clickAudioSource != null && clip != null)
        {
            clickAudioSource.PlayOneShot(clip);
        }
    }

    private void ValidateInspectorReferences()
    {
        if (soundButton == null) Debug.LogWarning("SettingsManager: Sound Button reference is missing.");
        if (musicButton == null) Debug.LogWarning("SettingsManager: Music Button reference is missing.");
        if (rateButton == null) Debug.LogWarning("SettingsManager: Rate Button reference is missing.");
        if (privacyPolicyButton == null) Debug.LogWarning("SettingsManager: Privacy Policy Button reference is missing.");
        if (removeAdsButton == null) Debug.LogWarning("SettingsManager: Remove Ads Button reference is missing.");
        if (moreAppsButton == null) Debug.LogWarning("SettingsManager: More Apps Button reference is missing.");
        if (backButton == null) Debug.LogWarning("SettingsManager: Back Button reference is missing.");
        if (kappuApps == null) Debug.LogWarning("SettingsManager: KappuApps Logo Button reference is missing.");

        if (soundToggleImage == null) Debug.LogWarning("SettingsManager: Sound Toggle Image Slot is unassigned.");
        if (musicToggleImage == null) Debug.LogWarning("SettingsManager: Music Toggle Image Slot is unassigned.");

        if (soundOnSprite == null || soundOffSprite == null) Debug.LogWarning("SettingsManager: Sound UI Sprites are unassigned.");
        if (musicOnSprite == null || musicOffSprite == null) Debug.LogWarning("SettingsManager: Music UI Sprites are unassigned.");

        if (clickAudioSource == null) Debug.LogError("SettingsManager: Click Audio Source component reference is missing!");
        if (toggleAudioSource == null) Debug.LogError("SettingsManager: Toggle Audio Source component reference is missing!");
        if (voiceAudioSource == null) Debug.LogError("SettingsManager: Voice Audio Source component reference is missing!");
        if (musicAudioSource == null) Debug.LogError("SettingsManager: Music Audio Source component reference is missing!");

        if (buttonClickSound == null) Debug.LogWarning("SettingsManager: Button Click Sound clip unassigned.");
        if (settingsOpenSound == null) Debug.LogWarning("SettingsManager: Settings Open Sound clip unassigned.");
        if (kappuAppsSound == null) Debug.LogWarning("SettingsManager: KappuApps Voice clip unassigned.");
        if (soundOnSound == null) Debug.LogWarning("SettingsManager: Sound On clip unassigned.");
        if (soundOffSound == null) Debug.LogWarning("SettingsManager: Sound Off clip unassigned.");
        if (musicOnSound == null) Debug.LogWarning("SettingsManager: Music On clip unassigned.");
        if (musicOffSound == null) Debug.LogWarning("SettingsManager: Music Off clip unassigned.");
    }

    private IEnumerator KappuAppsDelayedVoiceURLRoutine(float voiceDuration)
    {
        yield return new WaitForSeconds(voiceDuration);
        if (!string.IsNullOrEmpty(kappuAppsDeveloperUrl))
        {
            Application.OpenURL(kappuAppsDeveloperUrl);
        }
        if (kappuApps != null)
        {
            kappuApps.interactable = true;
        }
        isOpeningKappuApps = false;
    }

    private IEnumerator ButtonPressScaleFeedbackRoutine(Transform targetTransform, System.Action onComplete)
    {
        Vector3 initialScale = Vector3.one;
        Vector3 targetScale = new Vector3(0.9f, 0.9f, 1f);
        
        float duration = 0.05f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            targetTransform.localScale = Vector3.Lerp(initialScale, targetScale, elapsed / duration);
            yield return null;
        }
        targetTransform.localScale = targetScale;

        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            targetTransform.localScale = Vector3.Lerp(targetScale, initialScale, elapsed / duration);
            yield return null;
        }
        targetTransform.localScale = initialScale;

        onComplete?.Invoke();
    }

    private IEnumerator IntroSequentialPopInAnimationRoutine()
    {
        Transform[] elementSequencingArray = new Transform[8];
        int assignmentIndex = 0;

        if (soundButton != null) elementSequencingArray[assignmentIndex++] = soundButton.transform;
        if (musicButton != null) elementSequencingArray[assignmentIndex++] = musicButton.transform;
        if (rateButton != null) elementSequencingArray[assignmentIndex++] = rateButton.transform;
        if (privacyPolicyButton != null) elementSequencingArray[assignmentIndex++] = privacyPolicyButton.transform;
        if (removeAdsButton != null) elementSequencingArray[assignmentIndex++] = removeAdsButton.transform;
        if (moreAppsButton != null) elementSequencingArray[assignmentIndex++] = moreAppsButton.transform;
        if (kappuApps != null) elementSequencingArray[assignmentIndex++] = kappuApps.transform;
        if (backButton != null) elementSequencingArray[assignmentIndex++] = backButton.transform;

        foreach (Transform trans in elementSequencingArray)
        {
            if (trans != null) trans.localScale = Vector3.zero;
        }

        foreach (Transform trans in elementSequencingArray)
        {
            if (trans != null)
            {
                StartCoroutine(SingleElementElasticPopRoutine(trans));
                yield return new WaitForSeconds(0.08f);
            }
        }
    }

    private IEnumerator SingleElementElasticPopRoutine(Transform targetTransform)
    {
        float elapsed = 0f;
        float segmentDuration = 0.12f;
        
        Vector3 zeroScale = Vector3.zero;
        Vector3 elasticOvershootScale = new Vector3(1.2f, 1.2f, 1f);
        Vector3 identityScale = Vector3.one;

        while (elapsed < segmentDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / segmentDuration;
            t = t * t * (3f - 2f * t);
            targetTransform.localScale = Vector3.Lerp(zeroScale, elasticOvershootScale, t);
            yield return null;
        }
        targetTransform.localScale = elasticOvershootScale;

        elapsed = 0f;
        segmentDuration = 0.08f;
        while (elapsed < segmentDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / segmentDuration;
            t = t * t * (3f - 2f * t);
            targetTransform.localScale = Vector3.Lerp(elasticOvershootScale, identityScale, t);
            yield return null;
        }
        targetTransform.localScale = identityScale;
    }
}