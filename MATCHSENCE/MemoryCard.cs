using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MemoryCard : MonoBehaviour
{
    [Header("CARD IMAGE")]
    public Image cardImage;

    [Header("BACK IMAGE")]
    public Sprite backSprite;

    [Header("MATCH SOUND")]
    public AudioClip matchSound;

    [Header("SHAKE SETTINGS")]
    public float shakeDuration = 0.2f;

    public float shakeMagnitude = 10f;

    [HideInInspector]
    public string cardID;

    [HideInInspector]
    public bool isMatched = false;

    private Sprite frontSprite;

    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    public void SetCard(
        string id,
        Sprite front,
        AudioClip sound
    )
    {
        cardID = id;

        frontSprite = front;

        matchSound = sound;

        isMatched = false;

        ShowBack();
    }

    public void OnClickCard()
    {
        if (isMatched)
            return;

        TempleMatchManager.instance
            .CardClicked(this);
    }

    public void ShowFront()
    {
        cardImage.sprite = frontSprite;
    }

    public void ShowBack()
    {
        cardImage.sprite = backSprite;
    }

    public void ShakeCard()
    {
        StopAllCoroutines();

        StartCoroutine(ShakeCoroutine());
    }

    IEnumerator ShakeCoroutine()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x =
                Random.Range(-1f, 1f) *
                shakeMagnitude;

            transform.localPosition =
                originalPosition +
                new Vector3(x, 0f, 0f);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition =
            originalPosition;
    }
}