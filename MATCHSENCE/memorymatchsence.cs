using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

#if GOOGLE_MOBILE_ADS
using GoogleMobileAds.Api;
#endif

public class MemoryMatchSceneLoader : MonoBehaviour
{
    [Header("Floating Buttons Configuration")]
    [Tooltip("Assign the RectTransforms of your category buttons here.")]
    public RectTransform[] floatingButtons;
    public float floatAmount = 12f;
    public float floatSpeed = 1.5f;

    [Header("Button Pop Animation")]
    public float tapScale = 1.15f;
    public float tapDuration = 0.15f;

    [Header("Audio Configurations")]
    [Tooltip("The main audio source used to play UI sound effects and voices.")]
    public AudioSource voiceAudioSource;
    public AudioClip buttonClickSound;
    
    [Space(5)]
    public AudioClip templeMatchVoice;
    public AudioClip godMatchVoice;
    public AudioClip animalMatchVoice;
    public AudioClip festivalMatchVoice;

    private Vector2[] startPositions;
    private bool isTransitioning = false;

#if GOOGLE_MOBILE_ADS
    private BannerView bannerView;
    private const string BannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
#endif

    void Start()
    {
        // 1. Initialize button positional tracking for floating effects
        if (floatingButtons != null && floatingButtons.Length > 0)
        {
            startPositions = new Vector2[floatingButtons.Length];
            for (int i = 0; i < floatingButtons.Length; i++)
            {
                if (floatingButtons[i] != null)
                {
                    startPositions[i] = floatingButtons[i].anchoredPosition;
                }
            }
        }

        // 2. Initialize AdMob Banner advertisement
        InitializeBannerAd();
    }

    void Update()
    {
        AnimateButtons();
    }

    void OnDestroy()
    {
        DestroyBannerAd();
    }

    // =====================================
    // BUTTON FLOATING ANIMATION
    // =====================================
    void AnimateButtons()
    {
        if (floatingButtons == null) return;

        for (int i = 0; i < floatingButtons.Length; i++)
        {
            if (floatingButtons[i] != null && startPositions != null && i < startPositions.Length)
            {
                Vector2 pos = startPositions[i];
                // Offset calculation ensures buttons float slightly out of phase with each other
                pos.y += Mathf.Sin(Time.time * floatSpeed + i) * floatAmount;
                floatingButtons[i].anchoredPosition = pos;
            }
        }
    }

    // =====================================
    // CUTE & KIDS-FRIENDLY POP COROUTINE
    // =====================================
    IEnumerator ButtonPopAnimation(GameObject button)
    {
        if (button == null) yield break;

        Transform t = button.transform;
        Vector3 originalScale = Vector3.one; 
        Vector3 targetScale = originalScale * tapScale;

        // Play standard selection mechanical sound instantly
        if (voiceAudioSource != null && buttonClickSound != null)
        {
            voiceAudioSource.pitch = Random.Range(0.96f, 1.04f);
            voiceAudioSource.PlayOneShot(buttonClickSound);
        }

        float elapsed = 0f;

        // Smooth Scale Up (1.0 -> 1.15)
        while (elapsed < tapDuration * 0.4f)
        {
            if (t == null) yield break;
            elapsed += Time.deltaTime;
            t.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / (tapDuration * 0.4f));
            yield return null;
        }

        elapsed = 0f;

        // Smooth Scale Down back to normal (1.15 -> 1.0)
        while (elapsed < tapDuration * 0.6f)
        {
            if (t == null) yield break;
            elapsed += Time.deltaTime;
            t.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / (tapDuration * 0.6f));
            yield return null;
        }

        if (t != null) t.localScale = originalScale;
    }

    // =====================================
    // CORE SCENE TRANSITION CONTROLLER
    // =====================================
    IEnumerator TapVoiceAndLoad(string sceneName, AudioClip categoryVoice)
    {
        // Guard flag to prevent double clicks breaking state logic
        if (isTransitioning) yield break;
        isTransitioning = true;

        GameObject clickedButton = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        // 1. Run visual scale feedback pop
        if (clickedButton != null)
        {
            yield return StartCoroutine(ButtonPopAnimation(clickedButton));
        }

        // 2. Process and wait for categorical voice lines
        if (voiceAudioSource != null && categoryVoice != null)
        {
            voiceAudioSource.pitch = 1.0f; // Reset voice acting pitch to keep it natural
            voiceAudioSource.clip = categoryVoice;
            voiceAudioSource.Play();

            // Wait until the audio file finishes playing completely
            while (voiceAudioSource.isPlaying)
            {
                yield return null;
            }
        }
        else
        {
            // Fallback safety wait if no audio resources are assigned
            yield return new WaitForSeconds(0.15f);
        }

        // Clean up display layout tracking elements explicitly prior to moving away
        DestroyBannerAd();

        SceneManager.LoadScene(sceneName);
    }

    // =====================================
    // PUBLIC INTERFACES FOR UI BUTTONS
    // =====================================
    public void OpenAnimalMatch()
    {
        StartCoroutine(TapVoiceAndLoad("AnimalDifficultyScene", animalMatchVoice));
    }

    public void OpenGodMatch()
    {
        StartCoroutine(TapVoiceAndLoad("GodDifficultyScene", godMatchVoice));
    }

    public void OpenTempleMatch()
    {
        StartCoroutine(TapVoiceAndLoad("TempleDifficultyScene", templeMatchVoice));
    }

    public void OpenFestivalMatch()
    {
        StartCoroutine(TapVoiceAndLoad("FesDifficultyScene", festivalMatchVoice));
    }

    public void CloseMemoryMatch()
    {
        // Close button does not announce a category voice phrase; safely passing null
        StartCoroutine(TapVoiceAndLoad("MatchScene", null));
    }

    // =====================================
    // GOOGLE ADMOB BANNER MANAGEMENT
    // =====================================
    private void InitializeBannerAd()
    {
#if GOOGLE_MOBILE_ADS
        // Initialize Mobile Ads SDK
        MobileAds.Initialize((InitializationStatus status) =>
        {
            // Main Thread safe execution to prevent deployment hiccups
            UnityMainThreadDispatcher.Instance().Enqueue(() => {
                CreateAndLoadBanner();
            });
        });
#endif
    }

    private void CreateAndLoadBanner()
    {
#if GOOGLE_MOBILE_ADS
        // Destroy existing banners to ensure duplicates do not overlap layout allocations
        if (bannerView != null)
        {
            DestroyBannerAd();
        }

        // Determine proper responsive banner size for modern screens
        AdSize adaptiveSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
        bannerView = new BannerView(BannerAdUnitId, adaptiveSize, AdPosition.Bottom);

        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
#endif
    }

    private void DestroyBannerAd()
    {
#if GOOGLE_MOBILE_ADS
        if (bannerView != null)
        {
            Debug.Log("Destroying Banner Ad via Scene Management Lifecycle.");
            bannerView.Destroy();
            bannerView = null;
        }
#endif
    }
}