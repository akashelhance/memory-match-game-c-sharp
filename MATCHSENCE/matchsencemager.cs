
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;

public class MatchGameButton : MonoBehaviour
{
    [Header("Floating Animation")]
    public RectTransform[] floatingButtons;
    public float floatAmount = 12f;
    public float floatSpeed = 1.5f;

    [Header("Settings Gear")]
    public RectTransform gearImage;
    public float wobbleAmount = 5f;
    public float wobbleSpeed = 1.5f;

    [Header("Tap Animation")]
    public float tapScale = 1.15f;
    public float animationDuration = 0.12f;

    [Header("Voice Source")]
    public AudioSource voiceSource;

    [Header("Game Voices")]
    public AudioClip pairMatchVoice;
    public AudioClip shadowMatchVoice;
    public AudioClip memoryMatchVoice;

    private Vector2[] startPositions;

    void Start()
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

    void Update()
    {
        // Floating animation for game buttons
        for (int i = 0; i < floatingButtons.Length; i++)
        {
            if (floatingButtons[i] != null)
            {
                Vector2 pos = startPositions[i];

                pos.y += Mathf.Sin(Time.time * floatSpeed + i) * floatAmount;

                floatingButtons[i].anchoredPosition = pos;
            }
        }

        // Settings gear wobble
        if (gearImage != null)
        {
            float angle = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;

            gearImage.localRotation =
                Quaternion.Euler(0f, 0f, angle);
        }
    }

    IEnumerator TapAnimation(GameObject button)
    {
        if (button == null)
            yield break;

        Transform t = button.transform;

        Vector3 originalScale = t.localScale;
        Vector3 enlargedScale = originalScale * tapScale;

        float timer = 0f;

        // Scale Up
        while (timer < animationDuration)
        {
            timer += Time.deltaTime;

            t.localScale = Vector3.Lerp(
                originalScale,
                enlargedScale,
                timer / animationDuration
            );

            yield return null;
        }

        timer = 0f;

        // Scale Down
        while (timer < animationDuration)
        {
            timer += Time.deltaTime;

            t.localScale = Vector3.Lerp(
                enlargedScale,
                originalScale,
                timer / animationDuration
            );

            yield return null;
        }

        t.localScale = originalScale;
    }

    // =========================
    // MEMORY MATCH
    // =========================
    public void OpenMemoryMatch()
    {
        StartCoroutine(
            TapAnimation(EventSystem.current.currentSelectedGameObject)
        );

        if (voiceSource != null && memoryMatchVoice != null)
        {
            voiceSource.Stop();
            voiceSource.PlayOneShot(memoryMatchVoice);

            Invoke(
                nameof(LoadMemoryMatch),
                memoryMatchVoice.length
            );
        }
        else
        {
            Invoke(nameof(LoadMemoryMatch), 0.25f);
        }
    }

    void LoadMemoryMatch()
    {
        SceneManager.LoadScene("MEMORYMATCHsence");
    }

    // =========================
    // PAIR MATCH
    // =========================
    public void OpenPairMatching()
    {
        StartCoroutine(
            TapAnimation(EventSystem.current.currentSelectedGameObject)
        );

        if (voiceSource != null && pairMatchVoice != null)
        {
            voiceSource.Stop();
            voiceSource.PlayOneShot(pairMatchVoice);

            Invoke(
                nameof(LoadPairMatching),
                pairMatchVoice.length
            );
        }
        else
        {
            Invoke(nameof(LoadPairMatching), 0.25f);
        }
    }

    void LoadPairMatching()
    {
        SceneManager.LoadScene("PAIRMATCHINGsence");
    }

    // =========================
    // SHADOW MATCH
    // =========================
    public void OpenFindCorrect()
    {
        StartCoroutine(
            TapAnimation(EventSystem.current.currentSelectedGameObject)
        );

        if (voiceSource != null && shadowMatchVoice != null)
        {
            voiceSource.Stop();
            voiceSource.PlayOneShot(shadowMatchVoice);

            Invoke(
                nameof(LoadShadowMatch),
                shadowMatchVoice.length
            );
        }
        else
        {
            Invoke(nameof(LoadShadowMatch), 0.25f);
        }
    }

    void LoadShadowMatch()
    {
        SceneManager.LoadScene("SHADOWMATCHsence");
    }

    // =========================
    // SETTINGS
    // =========================
    public void SettingsMatchScreen()
    {
        StartCoroutine(
            TapAnimation(EventSystem.current.currentSelectedGameObject)
        );

        Invoke(nameof(OpenSettings), 0.25f);
    }

    void OpenSettings()
    {
        SceneManager.LoadScene("SettingsScene");
    }
}
