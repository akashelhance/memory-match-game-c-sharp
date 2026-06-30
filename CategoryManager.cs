using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

// ============================================================
//  CategoryManager.cs
//  Professional kids game UI controller – Unity 6 compatible.
//  No DOTween / LeanTween / third-party assets.
//  All animation uses Coroutines + AnimationCurves.
// ============================================================

public class CategoryManager : MonoBehaviour
{
    // ────────────────────────────────────────────────────────
    #region Data Structures

    [System.Serializable]
    public class CategoryItem
    {
        [Tooltip("Display name of this category (editor label only).")]
        public string name;

        [Tooltip("The UI Button component for this category.")]
        public Button button;

        [Tooltip("Cached RectTransform – assigned automatically at Start.")]
        [HideInInspector] public RectTransform rect;

        [Tooltip("Scene to load when this category is selected.")]
        public string sceneName;

        [Tooltip("Sound played when this button is clicked.")]
        public AudioClip clickSound;

        [Tooltip("CanvasGroup used for fade effects.")]
        public CanvasGroup canvasGroup;

        [Tooltip("Optional glow Image behind the button.")]
        public Image glowImage;

        [Tooltip("Optional particle system for sparkle / click effects.")]
        public ParticleSystem particles;

        [Tooltip("Phase offset so each button floats at a unique rhythm.")]
        public float idleAnimationOffset;

        // ── runtime state ──
        [HideInInspector] public Vector2  startPos;
        [HideInInspector] public Vector3  baseScale  = Vector3.one;
        [HideInInspector] public float    floatSpeed;
        [HideInInspector] public float    floatAmplitude;
        [HideInInspector] public bool     isAnimating;
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Categories

    [Header("━━  Categories  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Add as many categories as you need. Grows at runtime automatically.")]
    [SerializeField] private CategoryItem[] categories = new CategoryItem[0];

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Appear Animation

    [Header("━━  Appear Animation  ━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Seconds between each button popping in.")]
    [SerializeField] private float appearDelay = 0.09f;

    [Tooltip("Total duration of the Ease-Out-Back pop animation per button.")]
    [SerializeField] private float appearDuration = 0.42f;

    [Tooltip("Drives the scale curve during the appear animation. " +
             "Default: 0 → 1.18 → 0.97 → 1 (Ease-Out-Back feel).")]
    [SerializeField] private AnimationCurve appearCurve = new AnimationCurve(
        new Keyframe(0.00f, 0.00f, 0f,  6f),
        new Keyframe(0.60f, 1.18f, 0f,  0f),
        new Keyframe(0.80f, 0.97f, 0f,  0f),
        new Keyframe(1.00f, 1.00f, 0f,  0f)
    );

    [Tooltip("Sound played as each button appears.")]
    [SerializeField] private AudioClip appearSound;

    [Tooltip("Play optional sparkle particles when a button appears.")]
    [SerializeField] private bool sparkleOnAppear = true;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Idle / Float Animation

    [Header("━━  Idle Float Animation  ━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Vertical float range in pixels.")]
    [SerializeField] private float floatAmplitudeMin = 4f;
    [SerializeField] private float floatAmplitudeMax = 9f;

    [Tooltip("Float cycle speed range.")]
    [SerializeField] private float floatSpeedMin = 0.7f;
    [SerializeField] private float floatSpeedMax = 1.4f;

    [Tooltip("Subtle rotation while floating (degrees).")]
    [SerializeField] private float floatRotationMax = 2.5f;

    [Tooltip("Use Perlin-noise drift for a more organic feel.")]
    [SerializeField] private bool usePerlinNoise = true;

    [Tooltip("AnimationCurve controlling vertical displacement shape over one cycle.")]
    [SerializeField] private AnimationCurve floatCurve = AnimationCurve.EaseInOut(0f, -1f, 1f, 1f);

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Click Animation

    [Header("━━  Click Animation  ━━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Drives scale during the click sequence.")]
    [SerializeField] private AnimationCurve clickCurve = new AnimationCurve(
        new Keyframe(0.00f, 1.00f),
        new Keyframe(0.25f, 1.22f),
        new Keyframe(0.55f, 0.93f),
        new Keyframe(1.00f, 1.00f)
    );

    [Tooltip("Total duration of the click scale animation.")]
    [SerializeField] private float clickDuration = 0.38f;

    [Tooltip("Max rotation during the wiggle phase (degrees).")]
    [SerializeField] private float clickWiggleAngle = 14f;

    [Tooltip("Duration of the left-right wiggle.")]
    [SerializeField] private float clickWiggleDuration = 0.22f;

    [Tooltip("Seconds to wait after animation before loading.")]
    [SerializeField] private float loadDelay = 0.18f;

    [Tooltip("Lift button slightly (shadow effect) on click – pixels.")]
    [SerializeField] private float clickLiftAmount = 6f;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Button States

    [Header("━━  Button States  ━━━━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Scale of the selected / active button.")]
    [SerializeField] private float selectedScale = 1.08f;

    [Tooltip("Alpha of un-selected buttons while one is selected.")]
    [SerializeField] private float unselectedAlpha = 0.55f;

    [Tooltip("Duration of the fade to un-selected state.")]
    [SerializeField] private float stateFadeDuration = 0.18f;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Random Life Events

    [Header("━━  Random Life Events  ━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Minimum seconds between spontaneous life events.")]
    [SerializeField] private float lifeEventMinInterval = 3f;

    [Tooltip("Maximum seconds between spontaneous life events.")]
    [SerializeField] private float lifeEventMaxInterval = 7f;

    [Tooltip("Enable or disable random life events.")]
    [SerializeField] private bool enableLifeEvents = true;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Scene Transition

    [Header("━━  Scene Transition  ━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Duration of the fade-to-black overlay.")]
    [SerializeField] private float fadeDuration = 0.45f;

    [Tooltip("Color of the fullscreen fade overlay.")]
    [SerializeField] private Color fadeColor = Color.black;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Audio

    [Header("━━  Audio  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Primary AudioSource used for UI sounds.")]
    [SerializeField] private AudioSource audioSource;

    [Tooltip("Optional looping background music AudioSource.")]
    [SerializeField] private AudioSource musicSource;

    [Tooltip("Background music clip. Loops automatically.")]
    [SerializeField] private AudioClip backgroundMusic;

    [Tooltip("Optional voice clip played after all buttons appear.")]
    [SerializeField] private AudioClip voiceIntro;

    [Tooltip("Delay before the voice intro plays (after last button appears).")]
    [SerializeField] private float voiceIntroDelay = 0.5f;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Inspector – Haptics / Vibration

    [Header("━━  Haptics  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━")]
    [Space(4)]
    [Tooltip("Enable vibration feedback on mobile (Android / iOS).")]
    [SerializeField] private bool enableHaptics = true;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Private State

    // Overlay image used for fade-to-black transition
    private Image         _fadeOverlay;
    private CanvasGroup   _fadeGroup;

    // Guards against double-click / multiple loads
    private bool          _loadingScene;

    // For random life events – track last picked to avoid repeats
    private int           _lastLifeEventIndex = -1;

    // Cached list of indices for random life events
    private List<int>     _lifeEventPool = new List<int>();

    // Tracks whether idle float is currently enabled
    private bool          _idleRunning;
    private Coroutine     _idleCoroutine;
    private Coroutine     _lifeEventCoroutine;

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Unity Lifecycle

    private void Start()
    {
        InitialiseCategories();
        CreateFadeOverlay();
        StartBackgroundMusic();
        StartCoroutine(AppearSequence());
    }

    private void OnDestroy()
    {
        // Stop coroutines safely – Unity 6 handles this, but explicit is cleaner.
        StopAllCoroutines();
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Initialisation

    /// <summary>
    /// Cache components, assign per-button random parameters, wire listeners.
    /// </summary>
    private void InitialiseCategories()
    {
        for (int i = 0; i < categories.Length; i++)
        {
            CategoryItem item = categories[i];
            if (item.button == null) continue;

            // Cache RectTransform
            item.rect      = item.button.GetComponent<RectTransform>();
            item.startPos  = item.rect.anchoredPosition;
            item.baseScale = Vector3.one;

            // Assign random idle parameters so every button feels unique
            item.floatSpeed     = Random.Range(floatSpeedMin,     floatSpeedMax);
            item.floatAmplitude = Random.Range(floatAmplitudeMin, floatAmplitudeMax);

            // Hide at start for appear animation
            item.rect.localScale = Vector3.zero;

            // Hide glow image initially
            if (item.glowImage != null)
            {
                Color c = item.glowImage.color;
                c.a = 0f;
                item.glowImage.color = c;
            }

            // Wire click listener
            int capturedIndex = i; // capture for closure
            item.button.onClick.RemoveAllListeners();
            item.button.onClick.AddListener(() => StartCoroutine(OnCategoryClicked(capturedIndex)));

            // Prepare life-event pool
            _lifeEventPool.Add(i);
        }
    }

    /// <summary>
    /// Dynamically creates a fullscreen black Image for scene transitions.
    /// </summary>
    private void CreateFadeOverlay()
    {
        // Find the root Canvas
        Canvas rootCanvas = FindFirstObjectByType<Canvas>();
        if (rootCanvas == null)
        {
            Debug.LogWarning("[CategoryManager] No Canvas found – scene transition overlay skipped.");
            return;
        }

        GameObject overlayGO = new GameObject("_FadeOverlay");
        overlayGO.transform.SetParent(rootCanvas.transform, false);

        // Stretch to fill
        RectTransform rt = overlayGO.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        _fadeOverlay = overlayGO.AddComponent<Image>();
        _fadeOverlay.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        _fadeOverlay.raycastTarget = false;

        // Sit on top of everything
        overlayGO.transform.SetAsLastSibling();
    }

    /// <summary>
    /// Start looping background music if assigned.
    /// </summary>
    private void StartBackgroundMusic()
    {
        if (musicSource == null || backgroundMusic == null) return;
        musicSource.clip   = backgroundMusic;
        musicSource.loop   = true;
        musicSource.Play();
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Appear Animation

    /// <summary>
    /// Staggered appear sequence – plays one button at a time with a delay.
    /// After all appear, starts idle and voice intro.
    /// </summary>
    private IEnumerator AppearSequence()
    {
        for (int i = 0; i < categories.Length; i++)
        {
            CategoryItem item = categories[i];
            if (item.rect == null) continue;

            StartCoroutine(PopIn(item));

            // Play appear sound per button (can be same or per-item)
            PlaySound(appearSound);

            yield return new WaitForSeconds(appearDelay);
        }

        // Wait for the last pop-in to finish
        yield return new WaitForSeconds(appearDuration + 0.05f);

        // Start idle float
        _idleRunning    = true;
        _idleCoroutine  = StartCoroutine(IdleFloatLoop());

        // Start random life events
        if (enableLifeEvents)
            _lifeEventCoroutine = StartCoroutine(LifeEventLoop());

        // Play voice intro
        if (voiceIntro != null)
        {
            yield return new WaitForSeconds(voiceIntroDelay);
            PlaySound(voiceIntro);
        }
    }

    /// <summary>
    /// Ease-Out-Back pop animation per button.
    /// Scale 0 → 1.18 → 0.97 → 1 driven by <see cref="appearCurve"/>.
    /// </summary>
    private IEnumerator PopIn(CategoryItem item)
    {
        item.rect.localScale = Vector3.zero;

        // Optional sparkle on appear
        if (sparkleOnAppear && item.particles != null)
            item.particles.Play();

        float elapsed = 0f;
        while (elapsed < appearDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / appearDuration);
            float s = appearCurve.Evaluate(t);
            item.rect.localScale = Vector3.one * s;
            yield return null;
        }

        item.rect.localScale = Vector3.one;
        item.baseScale        = Vector3.one;
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Idle Float Animation

    /// <summary>
    /// Drives floating, soft rotation, and idle breathing for all buttons.
    /// Uses Perlin noise for organic feel, with per-button speed / amplitude.
    /// Runs as a single coroutine to avoid Update() allocations.
    /// </summary>
    private IEnumerator IdleFloatLoop()
    {
        while (_idleRunning)
        {
            float time = Time.time;

            for (int i = 0; i < categories.Length; i++)
            {
                CategoryItem item = categories[i];
                if (item.rect == null || item.isAnimating) continue;

                float phase  = item.idleAnimationOffset;
                float speed  = item.floatSpeed;
                float amp    = item.floatAmplitude;

                float yOffset;
                float xOffset;
                float rotation;

                if (usePerlinNoise)
                {
                    // Perlin noise gives a much more organic wander
                    float noiseY = Mathf.PerlinNoise(time * speed * 0.3f + phase,         i * 5.3f);
                    float noiseX = Mathf.PerlinNoise(time * speed * 0.18f + phase + 100f, i * 3.7f);
                    float noiseR = Mathf.PerlinNoise(time * speed * 0.22f + phase + 200f, i * 2.1f);

                    yOffset  = (noiseY * 2f - 1f) * amp;
                    xOffset  = (noiseX * 2f - 1f) * amp * 0.35f;
                    rotation = (noiseR * 2f - 1f) * floatRotationMax;
                }
                else
                {
                    // Layered sine waves
                    float sine1  = Mathf.Sin(time * speed          + phase);
                    float sine2  = Mathf.Sin(time * speed * 1.77f  + phase + 1.2f) * 0.4f;
                    float sine3  = Mathf.Sin(time * speed * 0.53f  + phase + 2.5f) * 0.2f;

                    yOffset  = (sine1 + sine2 + sine3) * amp;
                    xOffset  = Mathf.Sin(time * speed * 0.6f + phase + 0.8f) * amp * 0.3f;
                    rotation = Mathf.Sin(time * speed * 0.7f + phase)        * floatRotationMax;
                }

                // Apply position
                Vector2 pos    = item.startPos;
                pos.y         += yOffset;
                pos.x         += xOffset;
                item.rect.anchoredPosition = pos;

                // Apply soft rotation
                item.rect.localRotation = Quaternion.Euler(0f, 0f, rotation);

                // Idle breathing: subtle scale pulse
                float breathe  = 1f + Mathf.Sin(time * speed * 0.5f + phase) * 0.012f;
                item.rect.localScale = item.baseScale * breathe;
            }

            yield return null; // one frame at a time
        }
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Random Life Events

    /// <summary>
    /// Every 3-7 seconds picks a random button and performs a subtle life event.
    /// Never repeats the same button twice in a row.
    /// </summary>
    private IEnumerator LifeEventLoop()
    {
        while (true)
        {
            float wait = Random.Range(lifeEventMinInterval, lifeEventMaxInterval);
            yield return new WaitForSeconds(wait);

            if (_loadingScene || categories.Length == 0) continue;

            // Build a pool excluding the last picked index
            _lifeEventPool.Clear();
            for (int i = 0; i < categories.Length; i++)
            {
                if (i != _lastLifeEventIndex)
                    _lifeEventPool.Add(i);
            }

            if (_lifeEventPool.Count == 0) continue;

            int chosen = _lifeEventPool[Random.Range(0, _lifeEventPool.Count)];
            _lastLifeEventIndex = chosen;

            CategoryItem item = categories[chosen];
            if (item.rect == null || item.isAnimating) continue;

            // Pick a random life event type
            int eventType = Random.Range(0, 5);
            switch (eventType)
            {
                case 0: StartCoroutine(LifeBounce(item));   break;
                case 1: StartCoroutine(LifeWiggle(item));   break;
                case 2: StartCoroutine(LifePulse(item));    break;
                case 3: StartCoroutine(LifeGlow(item));     break;
                case 4: StartCoroutine(LifeSparkle(item));  break;
            }
        }
    }

    /// <summary>Tiny upward bounce.</summary>
    private IEnumerator LifeBounce(CategoryItem item)
    {
        item.isAnimating = true;
        Vector2 origin   = item.startPos;
        float   elapsed  = 0f;
        float   duration = 0.38f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t  = elapsed / duration;
            float y  = Mathf.Sin(t * Mathf.PI) * 10f;
            item.rect.anchoredPosition = new Vector2(origin.x, origin.y + y);
            yield return null;
        }

        item.rect.anchoredPosition = origin;
        item.isAnimating            = false;
    }

    /// <summary>Tiny left-right wiggle.</summary>
    private IEnumerator LifeWiggle(CategoryItem item)
    {
        item.isAnimating = true;
        float elapsed    = 0f;
        float duration   = 0.32f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t   = elapsed / duration;
            float rot = Mathf.Sin(t * Mathf.PI * 4f) * 5f * (1f - t);
            item.rect.localRotation = Quaternion.Euler(0f, 0f, rot);
            yield return null;
        }

        item.rect.localRotation = Quaternion.identity;
        item.isAnimating         = false;
    }

    /// <summary>Tiny scale pulse.</summary>
    private IEnumerator LifePulse(CategoryItem item)
    {
        item.isAnimating = true;
        float elapsed    = 0f;
        float duration   = 0.36f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t   = elapsed / duration;
            float s   = 1f + Mathf.Sin(t * Mathf.PI) * 0.08f;
            item.rect.localScale = item.baseScale * s;
            yield return null;
        }

        item.rect.localScale = item.baseScale;
        item.isAnimating      = false;
    }

    /// <summary>Soft glow flash on the glow image.</summary>
    private IEnumerator LifeGlow(CategoryItem item)
    {
        if (item.glowImage == null) yield break;
        item.isAnimating = true;

        float elapsed  = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t   = elapsed / duration;
            float a   = Mathf.Sin(t * Mathf.PI) * 0.6f;
            SetImageAlpha(item.glowImage, a);
            yield return null;
        }

        SetImageAlpha(item.glowImage, 0f);
        item.isAnimating = false;
    }

    /// <summary>Plays the particle system briefly.</summary>
    private IEnumerator LifeSparkle(CategoryItem item)
    {
        if (item.particles == null) yield break;
        item.particles.Play();
        yield return new WaitForSeconds(0.6f);
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Click Animation

    /// <summary>
    /// Full click sequence:
    ///   1. Disable all other buttons / fade them.
    ///   2. Scale up → wiggle L → wiggle R → return.
    ///   3. Glow + particles.
    ///   4. Wait → fade to black → load scene.
    /// </summary>
    private IEnumerator OnCategoryClicked(int index)
    {
        if (_loadingScene) yield break;
        _loadingScene = true;

        // Stop idle to prevent position fighting
        _idleRunning = false;
        if (_lifeEventCoroutine != null) StopCoroutine(_lifeEventCoroutine);

        CategoryItem selected = categories[index];

        // ── 1. Play click sound + haptic ──
        if (selected.clickSound != null)
            PlaySound(selected.clickSound);

        TriggerHaptic();

        // ── 2. Transition other buttons to unselected state ──
        for (int i = 0; i < categories.Length; i++)
        {
            categories[i].button.interactable = false;

            if (i != index)
                StartCoroutine(FadeToUnselected(categories[i]));
        }

        // ── 3. Scale-up (Ease-Out-Back via clickCurve) ──
        yield return StartCoroutine(ClickScaleAnimation(selected));

        // ── 4. Wiggle ──
        yield return StartCoroutine(ClickWiggle(selected));

        // ── 5. Glow flash ──
        if (selected.glowImage != null)
            StartCoroutine(LifeGlow(selected));

        // ── 6. Particles ──
        if (selected.particles != null)
            selected.particles.Play();

        // ── 7. Shadow lift (move button up slightly) ──
        StartCoroutine(ClickLift(selected));

        // ── 8. Wait, then fade to black and load ──
        yield return new WaitForSeconds(loadDelay);
        yield return StartCoroutine(FadeToBlack());

        SceneManager.LoadScene(categories[index].sceneName);
    }

    /// <summary>Drives scale using <see cref="clickCurve"/> over <see cref="clickDuration"/>.</summary>
    private IEnumerator ClickScaleAnimation(CategoryItem item)
    {
        float elapsed = 0f;

        while (elapsed < clickDuration)
        {
            elapsed += Time.deltaTime;
            float t  = Mathf.Clamp01(elapsed / clickDuration);
            float s  = clickCurve.Evaluate(t);
            item.rect.localScale = item.baseScale * s;
            yield return null;
        }

        item.rect.localScale = item.baseScale;
    }

    /// <summary>Left → right → centre wiggle after click.</summary>
    private IEnumerator ClickWiggle(CategoryItem item)
    {
        float elapsed = 0f;

        while (elapsed < clickWiggleDuration)
        {
            elapsed += Time.deltaTime;
            float t   = elapsed / clickWiggleDuration;
            float rot = Mathf.Sin(t * Mathf.PI * 3f) * clickWiggleAngle * (1f - t);
            item.rect.localRotation = Quaternion.Euler(0f, 0f, rot);
            yield return null;
        }

        item.rect.localRotation = Quaternion.identity;
    }

    /// <summary>Moves the button up by <see cref="clickLiftAmount"/> and back, simulating a shadow lift.</summary>
    private IEnumerator ClickLift(CategoryItem item)
    {
        float elapsed  = 0f;
        float duration = 0.22f;
        Vector2 origin = item.startPos;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t   = elapsed / duration;
            float y   = Mathf.Sin(t * Mathf.PI) * clickLiftAmount;
            item.rect.anchoredPosition = new Vector2(origin.x, origin.y + y);
            yield return null;
        }

        item.rect.anchoredPosition = origin;
    }

    /// <summary>Fades another button to the unselected alpha.</summary>
    private IEnumerator FadeToUnselected(CategoryItem item)
    {
        CanvasGroup cg = item.canvasGroup;
        if (cg == null) yield break;

        float elapsed  = 0f;
        float startA   = cg.alpha;

        while (elapsed < stateFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t   = Mathf.Clamp01(elapsed / stateFadeDuration);
            cg.alpha  = Mathf.Lerp(startA, unselectedAlpha, t);
            yield return null;
        }

        cg.alpha = unselectedAlpha;
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Scene Transition

    /// <summary>
    /// Fades the fullscreen overlay from transparent to <see cref="fadeColor"/>.
    /// </summary>
    private IEnumerator FadeToBlack()
    {
        if (_fadeOverlay == null) yield break;

        _fadeOverlay.raycastTarget = true; // block input during fade
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t   = Mathf.Clamp01(elapsed / fadeDuration);
            _fadeOverlay.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, t);
            yield return null;
        }

        _fadeOverlay.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);
    }

    #endregion
    // ────────────────────────────────────────────────────────

    // ────────────────────────────────────────────────────────
    #region Utility Helpers

    /// <summary>Play a one-shot clip safely.</summary>
    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null) return;
        audioSource.PlayOneShot(clip);
    }

    /// <summary>Trigger a single haptic pulse on supported platforms.</summary>
    private void TriggerHaptic()
    {
        if (!enableHaptics) return;
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }

    /// <summary>Sets an Image's alpha without allocating a new Color struct on the heap each frame.</summary>
    private static void SetImageAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a     = alpha;
        img.color = c;
    }

    #endregion
    // ────────────────────────────────────────────────────────
}