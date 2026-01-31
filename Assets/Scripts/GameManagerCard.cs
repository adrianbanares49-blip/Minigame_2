using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManagerCard : MonoBehaviour
{
    public static GameManagerCard instance;

    [Header("Card Setup")]
    public Card cardPrefab;
    public Sprite cardBack;
    public Sprite[] cardFaces;
    public Transform cardHolder;

    [HideInInspector] public Card firstCard;
    [HideInInspector] public Card secondCard;

    private List<Card> cardsList = new List<Card>();
    private List<int> cardIDs = new List<int>();

    [Header("UI")]
    public GameObject finalUI;
    public TextMeshProUGUI finaltxt;
    public TextMeshProUGUI timerTxt;

    [Header("Game Settings")]
    public float maxTime = 60f;

    private int pairsMatched = 0;
    private int totalPairs = 0;
    private float timer;
    private bool isGameover = false;
    private bool isLevelFinished = false;
    private bool isCheckingMatch = false;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        pairsMatched = 0;
        timer = maxTime;
        isGameover = false;
        isLevelFinished = false;

        totalPairs = cardFaces.Length / 2;

        finalUI.SetActive(false);

        CreateCards();
        ShuffleCards();
        UpdateTimerText();
    }

    private void Update()
    {
        if (!isGameover && !isLevelFinished)
        {
            if (timer > 0f)
            {
                timer -= Time.deltaTime;
                UpdateTimerText();
            }
            else
            {
                GameOver();
            }
        }
    }

    #region Card Setup
    public void CreateCards()
    {
        cardIDs.Clear();
        for (int i = 0; i < totalPairs; i++)
        {
            cardIDs.Add(i);
            cardIDs.Add(i);
        }

        cardsList.Clear();
        foreach (int id in cardIDs)
        {
            Card newCard = Instantiate(cardPrefab, cardHolder);
            newCard.gameManager = this;
            newCard.cardID = id;
            newCard.HideCard();
            cardsList.Add(newCard);
        }
    }

    public void ShuffleCards()
    {
        for (int i = 0; i < cardIDs.Count; i++)
        {
            int randomIndex = Random.Range(i, cardIDs.Count);
            (cardIDs[i], cardIDs[randomIndex]) = (cardIDs[randomIndex], cardIDs[i]);
        }

        for (int i = 0; i < cardsList.Count; i++)
        {
            cardsList[i].cardID = cardIDs[i];
            cardsList[i].HideCard();
        }
    }
    #endregion

    #region Card Flip Logic
    public void CardFlipped(Card flippedCard)
    {
        if (isCheckingMatch || isGameover || isLevelFinished)
            return;

        if (flippedCard == firstCard)
            return;

        if (firstCard == null)
        {
            firstCard = flippedCard;
        }
        else if (secondCard == null)
        {
            secondCard = flippedCard;
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        isCheckingMatch = true;

        if (firstCard.cardID == secondCard.cardID)
        {
            pairsMatched++;

            if (pairsMatched == totalPairs)
                LevelFinished();
        }
        else
        {
            yield return new WaitForSeconds(1f);
            firstCard.HideCard();
            secondCard.HideCard();
        }

        firstCard = null;
        secondCard = null;
        isCheckingMatch = false;
    }
    #endregion

    #region Game State
    public void GameOver()
    {
        isGameover = true;
        ShowFinalPanel();
    }

    public void LevelFinished()
    {
        isLevelFinished = true;
        ShowFinalPanel();
    }

    public void ShowFinalPanel()
    {
        finalUI.SetActive(true);
        finaltxt.text = isLevelFinished
            ? $"Level Complete! Time: {Mathf.Round(timer)}s"
            : "Game Over!";
    }

    public void RestartGame()
    {
        pairsMatched = 0;
        timer = maxTime;
        isGameover = false;
        isLevelFinished = false;

        finalUI.SetActive(false);

        foreach (var card in cardsList)
            Destroy(card.gameObject);

        cardsList.Clear();
        cardIDs.Clear();

        CreateCards();
        ShuffleCards();
        UpdateTimerText();
    }
    #endregion

    public void UpdateTimerText()
    {
        timerTxt.text = $"Time: {Mathf.Round(timer)}s";
    }
}
