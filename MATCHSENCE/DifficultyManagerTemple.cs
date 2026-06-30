using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class DifficultyManagerTemple : MonoBehaviour
{
    [Header("Scenes")]
    public string gameplaySceneName = "TempleMatchGameplayScene";
    public string previousSceneName = "MEMORYMATCHsence";

    [Header("Buttons")]
    public RectTransform easyButton;
    public RectTransform mediumButton;
    public RectTransform hardButton;

    [Header("Appear Animation")]
    public float delayBetweenButtons = 0.3f;
    public float appearDuration = 0.25f;

    [Header("Floating Animation")]
    public float moveAmount = 10f;
    public float moveSpeed = 2f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip buttonAppearSound;

    private Vector3 easyStartPos;
    private Vector3 mediumStartPos;
    private Vector3 hardStartPos;

    void Start()
    {
        easyStartPos = easyButton.anchoredPosition;
        mediumStartPos = mediumButton.anchoredPosition;
        hardStartPos = hardButton.anchoredPosition;

        easyButton.localScale = Vector3.zero;
        mediumButton.localScale = Vector3.zero;
        hardButton.localScale = Vector3.zero;

        StartCoroutine(ShowButtonsOneByOne());
    }

    void Update()
    {
        AnimateButtons();
    }

    IEnumerator ShowButtonsOneByOne()
    {
        yield return StartCoroutine(ShowButton(easyButton));

        yield return new WaitForSeconds(delayBetweenButtons);

        yield return StartCoroutine(ShowButton(mediumButton));

        yield return new WaitForSeconds(delayBetweenButtons);

        yield return StartCoroutine(ShowButton(hardButton));
    }

    IEnumerator ShowButton(RectTransform button)
    {
        if (audioSource && buttonAppearSound)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(buttonAppearSound);
        }

        float timer = 0f;

        while (timer < appearDuration)
        {
            timer += Time.deltaTime;

            float t = timer / appearDuration;

            float scale = Mathf.Lerp(0f, 1f, t);

            button.localScale = new Vector3(scale, scale, scale);

            yield return null;
        }

        button.localScale = Vector3.one;
    }

    void AnimateButtons()
    {
        if (easyButton != null)
        {
            Vector2 pos = easyStartPos;
            pos.x += Mathf.Sin(Time.time * moveSpeed) * moveAmount;
            easyButton.anchoredPosition = pos;
        }

        if (mediumButton != null)
        {
            Vector2 pos = mediumStartPos;
            pos.x += Mathf.Sin(Time.time * moveSpeed + 1f) * moveAmount;
            mediumButton.anchoredPosition = pos;
        }

        if (hardButton != null)
        {
            Vector2 pos = hardStartPos;
            pos.x += Mathf.Sin(Time.time * moveSpeed + 2f) * moveAmount;
            hardButton.anchoredPosition = pos;
        }
    }

    public void Easy()
    {
        PlayerPrefs.SetInt("Difficulty", 0);
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void Medium()
    {
        PlayerPrefs.SetInt("Difficulty", 1);
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void Hard()
    {
        PlayerPrefs.SetInt("Difficulty", 2);
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void Close()
    {
        SceneManager.LoadScene(previousSceneName);
    }
}