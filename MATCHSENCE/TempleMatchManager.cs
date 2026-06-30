using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class TempleMatchManager : MonoBehaviour
{
    public static TempleMatchManager instance;

    [System.Serializable]
    public class CardData
    {
        public string cardID;
        public Sprite cardSprite;
        public AudioClip matchSound;
    }

    [Header("ALL CARD BUTTONS IN SCENE")]
    public List<MemoryCard> allButtons = new List<MemoryCard>();

    [Header("ALL POSSIBLE CARDS")]
    public List<CardData> allCards = new List<CardData>();

    [Header("SETTINGS")]
    public int pairsToShow = 3;

    [Header("ROUNDS")]
    public int currentRound = 1;
    public int maxRounds = 5;

    [Header("AUDIO")]
    public AudioSource audioSource;
    public AudioClip wrongSound;

    [Header("Card Appearance")]
    public AudioClip cardAppearSound;

    [Header("PREVIEW SETTINGS")]
    public float previewTime = 2f;

    [Header("VFX")]
    public GameObject matchParticlePrefab;

    [Header("ROUND COMPLETE CELEBRATION")]
    public GameObject roundCompletePanel;
    public TMPro.TextMeshProUGUI roundCompleteText;

    [Header("VOICE FEEDBACK")]
    public AudioClip[] praiseVoices;

    [Header("UI")]
    public TMPro.TextMeshProUGUI roundText;

    private MemoryCard firstCard;
    private MemoryCard secondCard;
    private bool canClick = true;
    private Coroutine revealRoutine;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        SetupDifficulty();
        UpdateRoundUI();
        SetupGame();
    }

    void SetupDifficulty()
    {
        int difficulty = PlayerPrefs.GetInt("Difficulty", 0);

        switch (difficulty)
        {
            case 0: // EASY
                pairsToShow = 3;
                maxRounds = 5;
                Debug.Log("EASY MODE");
                break;

            case 1: // MEDIUM
                pairsToShow = 4;
                maxRounds = 5;
                Debug.Log("MEDIUM MODE");
                break;

            case 2: // HARD
                pairsToShow = 5;
                maxRounds = 5;
                Debug.Log("HARD MODE");
                break;
        }
    }

    public void Close()
    {
        SceneManager.LoadScene("CategoryScene");
    }

    void SetupGame()
    {
        if (allButtons.Count < pairsToShow * 2)
        {
            Debug.LogError("Not enough buttons added!");
            return;
        }

        if (allCards.Count < pairsToShow)
        {
            Debug.LogError("Not enough cards added!");
            return;
        }

        // Initially hide everything and clean data states
        foreach (MemoryCard card in allButtons)
        {
            card.gameObject.SetActive(false);
            card.isMatched = false;
            card.ShowBack();
            card.transform.localScale = Vector3.zero;
        }

        List<MemoryCard> activeButtons = new List<MemoryCard>();
        int difficulty = PlayerPrefs.GetInt("Difficulty", 0);

        // EASY - Cards 1 to 6 (Total: 6 cards)
        if (difficulty == 0)
        {
            activeButtons.Add(allButtons[0]);
            activeButtons.Add(allButtons[1]);
            activeButtons.Add(allButtons[2]);
            activeButtons.Add(allButtons[3]);
            activeButtons.Add(allButtons[4]);
            activeButtons.Add(allButtons[5]);
        }
        // MEDIUM - Cards 1, 2, 3, 4, 5, 6, 7, and 10 (Total: 8 cards | 8 and 9 remain hidden)
        else if (difficulty == 1)
        {
            activeButtons.Add(allButtons[0]); // Card 1
            activeButtons.Add(allButtons[1]); // Card 2
            activeButtons.Add(allButtons[2]); // Card 3
            activeButtons.Add(allButtons[3]); // Card 4
            activeButtons.Add(allButtons[4]); // Card 5
            activeButtons.Add(allButtons[5]); // Card 6
            activeButtons.Add(allButtons[6]); // Card 7
            activeButtons.Add(allButtons[9]); // Card 10 (allButtons[7] and [8] are omitted)
        }
        // HARD - Cards 1 to 10 (Total: 10 cards)
        else
        {
            activeButtons.Add(allButtons[0]);
            activeButtons.Add(allButtons[1]);
            activeButtons.Add(allButtons[2]);
            activeButtons.Add(allButtons[3]);
            activeButtons.Add(allButtons[4]);
            activeButtons.Add(allButtons[5]);
            activeButtons.Add(allButtons[6]);
            activeButtons.Add(allButtons[7]);
            activeButtons.Add(allButtons[8]);
            activeButtons.Add(allButtons[9]);
        }

        List<CardData> tempCards = new List<CardData>(allCards);
        Shuffle(tempCards);

        List<CardData> selectedCards = tempCards.GetRange(0, pairsToShow);
        List<CardData> finalCards = new List<CardData>();

        foreach (CardData data in selectedCards)
        {
            finalCards.Add(data);
            finalCards.Add(data);
        }

        Shuffle(finalCards);

        for (int i = 0; i < activeButtons.Count; i++)
        {
            activeButtons[i].SetCard(
                finalCards[i].cardID,
                finalCards[i].cardSprite,
                finalCards[i].matchSound
            );
        }

        Debug.Log("START ROUND " + currentRound);
        UpdateRoundUI();

        // Prevent duplicate overlapping reveal coroutines if called consecutively
        if (revealRoutine != null)
        {
            StopCoroutine(revealRoutine);
        }
        revealRoutine = StartCoroutine(RevealCardsSequentially(activeButtons));
    }

    IEnumerator RevealCardsSequentially(List<MemoryCard> activeButtons)
    {
        canClick = false; // Lock interactions during setup animation

        float delayBetweenCards = 0.2f;

        foreach (MemoryCard card in activeButtons)
        {
            card.gameObject.SetActive(true);

            if (cardAppearSound != null && audioSource != null)
            {
                // Safe audio pitch modification handling
                float originalPitch = audioSource.pitch;

                audioSource.pitch = Random.Range(0.95f, 1.05f);
                audioSource.PlayOneShot(cardAppearSound);

                audioSource.pitch = originalPitch; // Reset safely to previous configuration
            }

            StartCoroutine(AnimateCardPop(card));

            yield return new WaitForSeconds(delayBetweenCards);
        }

        // Wait explicitly for the final card pop and swing interpolation stages to settle completely
        yield return new WaitForSeconds(0.25f);

        // Chain preview timeline smoothly into initialization
        yield return StartCoroutine(CardPreviewRoutine(activeButtons));
    }

    IEnumerator CardPreviewRoutine(List<MemoryCard> activeButtons)
    {
        canClick = false;

        // Flip all active elements face-up
        foreach (MemoryCard card in activeButtons)
        {
            if (card != null) card.ShowFront();
        }

        yield return new WaitForSeconds(previewTime);

        // Flip all active elements back face-down
        foreach (MemoryCard card in activeButtons)
        {
            if (card != null) card.ShowBack();
        }

        canClick = true;
        revealRoutine = null;
    }

    IEnumerator AnimateCardPop(MemoryCard card)
    {
        Transform cardTransform = card.transform;
        
        // Establish initial transformation baseline
        cardTransform.localScale = Vector3.zero;
        cardTransform.localRotation = Quaternion.Euler(0f, 0f, -10f);

        // Ensure localized CanvasGroup exists for clean alpha transparency fades
        CanvasGroup cg = card.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = card.gameObject.AddComponent<CanvasGroup>();
        }
        cg.alpha = 0f;

        // Soft, casual game pacing configuration variables
        float durationToOvershoot = 0.20f;
        float durationToSettle = 0.12f;
        float elapsed = 0f;

        Vector3 startScale = Vector3.zero;
        Vector3 overshootScale = new Vector3(1.1f, 1.1f, 1.1f);
        Vector3 finalScale = Vector3.one;

        Quaternion startRotation = Quaternion.Euler(0f, 0f, -10f);
        Quaternion overshootRotation = Quaternion.Euler(0f, 0f, 5f);
        Quaternion finalRotation = Quaternion.identity;

        // Phase 1: Scale Up, Fade In, & Swing from -10° to +5°
        while (elapsed < durationToOvershoot)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationToOvershoot;
            t = Mathf.SmoothStep(0f, 1f, t); // Premium easing modifier

            cardTransform.localScale = Vector3.Lerp(startScale, overshootScale, t);
            cardTransform.localRotation = Quaternion.Slerp(startRotation, overshootRotation, t);
            cg.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }
        cardTransform.localScale = overshootScale;
        cardTransform.localRotation = overshootRotation;
        cg.alpha = 1f;

        // Phase 2: Settle scale down to 1.0 & decay rotation back down to flat baseline (0°)
        elapsed = 0f;
        while (elapsed < durationToSettle)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / durationToSettle;
            t = Mathf.SmoothStep(0f, 1f, t); // Premium easing modifier

            cardTransform.localScale = Vector3.Lerp(overshootScale, finalScale, t);
            cardTransform.localRotation = Quaternion.Slerp(overshootRotation, finalRotation, t);
            yield return null;
        }
        cardTransform.localScale = finalScale;
        cardTransform.localRotation = finalRotation;
    }

    public void CardClicked(MemoryCard clickedCard)
    {
        if (!canClick)
            return;

        if (clickedCard.isMatched)
            return;

        if (firstCard == null)
        {
            firstCard = clickedCard;
            firstCard.ShowFront();
            return;
        }

        if (clickedCard == firstCard)
            return;

        secondCard = clickedCard;
        secondCard.ShowFront();

        StartCoroutine(CheckMatch());
    }

    IEnumerator CheckMatch()
    {
        canClick = false;

        yield return new WaitForSeconds(0.7f);

        if (firstCard.cardID == secondCard.cardID)
        {
            firstCard.isMatched = true;
            secondCard.isMatched = true;

            // Instantiate match particles safely on both card layers
            if (matchParticlePrefab != null)
            {
                Instantiate(matchParticlePrefab, firstCard.transform.position, Quaternion.identity, firstCard.transform.parent);
                Instantiate(matchParticlePrefab, secondCard.transform.position, Quaternion.identity, secondCard.transform.parent);
            }

            if (firstCard.matchSound != null)
            {
                audioSource.PlayOneShot(firstCard.matchSound);
            }
        }
        else
        {
            firstCard.ShowBack();
            secondCard.ShowBack();

            firstCard.ShakeCard();
            secondCard.ShakeCard();

            if (wrongSound != null)
            {
                audioSource.PlayOneShot(wrongSound);
            }
        }

        firstCard = null;
        secondCard = null;
        canClick = true;

        CheckWin();
    }

    void CheckWin()
    {
        foreach (MemoryCard card in allButtons)
        {
            if (card.gameObject.activeSelf && !card.isMatched)
            {
                return;
            }
        }

        // Entire grid is cleared! Intercept input and hand off to the celebration sequence coroutine
        StartCoroutine(HandleRoundCompleteSequence());
    }

    IEnumerator HandleRoundCompleteSequence()
    {
        canClick = false; // Lock out clicks entirely during the timing sequence

        Debug.Log("Wonderful! All cards matched.");
        
        // Wait for exactly 4 seconds as requested before delivering voice feedback
        yield return new WaitForSeconds(4f);

        // Play exactly one random praise voice to celebrate completion of the whole layout
        PlayRandomPraiseVoice();

        Debug.Log("Round " + currentRound + " Complete");

        if (currentRound == 2)
        {
            Debug.Log("SHOW REWARDED AD");
        }

        if (currentRound == 4)
        {
            Debug.Log("SHOW REWARDED AD");
        }

        if (currentRound >= maxRounds)
        {
            Debug.Log("SHOW WIN SCREEN");
            yield break; // End sequence early on final victory screen
        }

        // Trigger the panel presentation pop animation
        yield return StartCoroutine(ShowRoundCompletePopup());
    }

    IEnumerator ShowRoundCompletePopup()
    {
        if (roundCompletePanel != null)
        {
            if (roundCompleteText != null)
            {
                roundCompleteText.text = "Wonderful!\nRound " + currentRound + " Complete!";
            }

            roundCompletePanel.SetActive(true);

            // Premium visual scale pop-up animation entry curve (0 -> 1)
            Transform panelTransform = roundCompletePanel.transform;
            panelTransform.localScale = Vector3.zero;
            float elapsed = 0f;
            float duration = 0.25f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                panelTransform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
                yield return null;
            }
            panelTransform.localScale = Vector3.one;
        }

        yield return new WaitForSeconds(2f);

        if (roundCompletePanel != null)
        {
            roundCompletePanel.SetActive(false);
        }

        currentRound++;
        UpdateRoundUI();

        StartCoroutine(StartNextRound());
    }

    IEnumerator StartNextRound()
    {
        yield return new WaitForSeconds(2f);

        foreach (MemoryCard card in allButtons)
        {
            card.isMatched = false;
            card.ShowBack();
        }

        SetupGame();
    }

    void PlayRandomPraiseVoice()
    {
        if (praiseVoices != null && praiseVoices.Length > 0 && audioSource != null)
        {
            AudioClip randomClip = praiseVoices[Random.Range(0, praiseVoices.Length)];
            if (randomClip != null)
            {
                audioSource.PlayOneShot(randomClip);
            }
        }
    }

    void UpdateRoundUI()
    {
        if (roundText != null)
        {
            roundText.text = "Round " + currentRound + " / " + maxRounds;
        }
    }

    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}