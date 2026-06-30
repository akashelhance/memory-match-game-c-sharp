using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class BookManager : MonoBehaviour
{
    [Header("Pages")]
    public GameObject[] pages;

    [Header("Page Text")]
    public TMP_Text pageText;

    [Header("Buttons")]
    public Button nextButton;
    public Button prevButton;
    public Button homeButton;

    [Header("Audio")]
    public AudioSource audioSource;

    public AudioClip pageTurnSound;
    public AudioClip buttonTapSound;
    public AudioClip cardAppearSound;

    [Header("Animation")]
    public float cardDelay = 0.08f;
    public float animationSpeed = 8f;
    public float buttonPressScale = 0.88f;
    public float overshootScale = 1.15f;

    private int currentPage = 0;

    // ===================================
    // START
    // ===================================
    void Start()
    {
        ShowPage(currentPage);

        StartCoroutine(FloatButton(nextButton.transform));
        StartCoroutine(FloatButton(prevButton.transform));
        StartCoroutine(FloatButton(homeButton.transform));
    }

    // ===================================
    // HOME
    // ===================================
    public void OpenHome()
    {
        PlaySound(buttonTapSound);

        StartCoroutine(ButtonBounce(homeButton.transform));

        SceneManager.LoadScene("HomeScene");
    }

    // ===================================
    // NEXT PAGE
    // ===================================
    public void NextPage()
    {
        if (currentPage < pages.Length - 1)
        {
            PlaySound(pageTurnSound);

            StartCoroutine(ButtonBounce(nextButton.transform));

            currentPage++;

            ShowPage(currentPage);
        }
    }

    // ===================================
    // PREVIOUS PAGE
    // ===================================
    public void PrevPage()
    {
        if (currentPage > 0)
        {
            PlaySound(pageTurnSound);

            StartCoroutine(ButtonBounce(prevButton.transform));

            currentPage--;

            ShowPage(currentPage);
        }
    }

    // ===================================
    // SHOW PAGE
    // ===================================
    void ShowPage(int index)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == index);
        }

        pageText.text = "Page " + (index + 1) + " / " + pages.Length;

        StartCoroutine(AnimatePageText());

        StartCoroutine(AnimateCardsOneByOne(pages[index]));
    }

    // ===================================
    // PAGE TEXT ANIMATION
    // ===================================
    IEnumerator AnimatePageText()
    {
        Vector3 originalScale = pageText.transform.localScale;

        pageText.transform.localScale = Vector3.zero;

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * animationSpeed;

            pageText.transform.localScale =
                Vector3.Lerp(Vector3.zero, originalScale, t);

            yield return null;
        }
    }

    // ===================================
    // CARD ANIMATION
    // ===================================
    IEnumerator AnimateCardsOneByOne(GameObject currentPageObj)
    {
        Transform[] children =
            currentPageObj.GetComponentsInChildren<Transform>(true);

        // Hide all cards first
        foreach (Transform child in children)
        {
            if (child == currentPageObj.transform)
                continue;

            child.localScale = Vector3.zero;
        }

        // PLAY SOUND ONLY ONCE
        PlaySound(cardAppearSound);

        yield return new WaitForSeconds(0.2f);

        // Animate one by one
        foreach (Transform child in children)
        {
            if (child == currentPageObj.transform)
                continue;

            StartCoroutine(PopAnimation(child));

            yield return new WaitForSeconds(cardDelay);
        }
    }

    // ===================================
    // CARD POP
    // ===================================
    IEnumerator PopAnimation(Transform target)
    {
        Vector3 finalScale = Vector3.one;

        Vector3 bigScale = Vector3.one * overshootScale;

        float t = 0;

        // Scale Up
        while (t < 1)
        {
            t += Time.deltaTime * animationSpeed;

            target.localScale =
                Vector3.Lerp(Vector3.zero, bigScale, t);

            yield return null;
        }

        t = 0;

        // Scale Back
        while (t < 1)
        {
            t += Time.deltaTime * animationSpeed;

            target.localScale =
                Vector3.Lerp(bigScale, finalScale, t);

            yield return null;
        }
    }

    // ===================================
    // BUTTON BOUNCE
    // ===================================
    IEnumerator ButtonBounce(Transform button)
    {
        Vector3 originalScale = button.localScale;

        Vector3 pressedScale =
            originalScale * buttonPressScale;

        float t = 0;

        // Press
        while (t < 1)
        {
            t += Time.deltaTime * 12f;

            button.localScale =
                Vector3.Lerp(originalScale, pressedScale, t);

            yield return null;
        }

        t = 0;

        // Release
        while (t < 1)
        {
            t += Time.deltaTime * 12f;

            button.localScale =
                Vector3.Lerp(pressedScale, originalScale, t);

            yield return null;
        }
    }

    // ===================================
    // FLOATING BUTTONS
    // ===================================
    IEnumerator FloatButton(Transform target)
    {
        Vector3 startPos = target.localPosition;

        while (true)
        {
            float y =
                Mathf.Sin(Time.time * 2f) * 8f;

            target.localPosition =
                startPos + new Vector3(0, y, 0);

            yield return null;
        }
    }

    // ===================================
    // PLAY SOUND
    // ===================================
    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}