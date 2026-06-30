using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Floating Animation")]
    public RectTransform[] floatingButtons;

    public float floatAmount = 15f;
    public float floatSpeed = 1.5f;

    [Header("Tap Animation")]
    public float tapScale = 0.9f;
    public float animationSpeed = 0.12f;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    private Vector3[] startPositions;

    void Start()
    {
        // Store original positions
        startPositions = new Vector3[floatingButtons.Length];

        for (int i = 0; i < floatingButtons.Length; i++)
        {
            startPositions[i] = floatingButtons[i].anchoredPosition;
        }
    }

    void Update()
    {
        // Floating animation
        for (int i = 0; i < floatingButtons.Length; i++)
        {
            if (floatingButtons[i] != null)
            {
                Vector2 pos = startPositions[i];

                pos.y += Mathf.Sin(Time.time * floatSpeed + i) * floatAmount;

                floatingButtons[i].anchoredPosition = pos;
            }
        }
    }

    IEnumerator ButtonTapAnimation(GameObject button)
    {
        Transform t = button.transform;

        Vector3 originalScale = t.localScale;

        // Shrink
        t.localScale = originalScale * tapScale;

        if (audioSource && clickSound)
        {
            audioSource.PlayOneShot(clickSound);
        }

        yield return new WaitForSeconds(animationSpeed);

        // Back to normal
        t.localScale = originalScale;
    }

    // =======================
    // LEARN
    // =======================
    public void OpenLearn()
    {
        StartCoroutine(ButtonTapAnimation(EventSystem.current.currentSelectedGameObject));

        Debug.Log("CLICK WORKING LEARN");

        Invoke(nameof(LoadLearn), 0.15f);
    }

    void LoadLearn()
    {
        SceneManager.LoadScene("LearnScene");
    }

    // =======================
    // BUILD
    // =======================
    public void OpenBuild()
    {
        StartCoroutine(ButtonTapAnimation(EventSystem.current.currentSelectedGameObject));

        Debug.Log("CLICK WORKING BUILD");

        Invoke(nameof(LoadBuild), 0.15f);
    }

    void LoadBuild()
    {
        SceneManager.LoadScene("BuildScene");
    }

    // =======================
    // PUZZLE
    // =======================
    public void OpenPuzzle()
    {
        StartCoroutine(ButtonTapAnimation(EventSystem.current.currentSelectedGameObject));

        Debug.Log("CLICK WORKING PUZZLE");

        Invoke(nameof(LoadPuzzle), 0.15f);
    }

    void LoadPuzzle()
    {
        SceneManager.LoadScene("PuzzleScene");
    }

    // =======================
    // COLORING
    // =======================
    public void OpenColoring()
    {
        StartCoroutine(ButtonTapAnimation(EventSystem.current.currentSelectedGameObject));

        Debug.Log("CLICK WORKING COLORING");

        Invoke(nameof(LoadColoring), 0.15f);
    }

    void LoadColoring()
    {
        SceneManager.LoadScene("ColoringScene");
    }

    // =======================
    // MATCH
    // =======================
    public void OpenMatch()
    {
        StartCoroutine(ButtonTapAnimation(EventSystem.current.currentSelectedGameObject));

        Debug.Log("CLICK WORKING MATCH");

        Invoke(nameof(LoadMatch), 0.15f);
    }

    void LoadMatch()
    {
        SceneManager.LoadScene("MatchScene");
    }

    // =======================
    // SETTINGS
    // =======================
    public void OpenSettings()
    {
        StartCoroutine(ButtonTapAnimation(EventSystem.current.currentSelectedGameObject));

        Debug.Log("CLICK WORKING SETTINGS");

        Invoke(nameof(LoadSettings), 0.15f);
    }

    void LoadSettings()
    {
        SceneManager.LoadScene("SettingsScene");
    }
}