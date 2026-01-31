using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int cardID;
    public GameManagerCard gameManager;
    public bool isFlipped;
    public Image cardImage;

    public void Start()
    {
        isFlipped = false;
        cardImage.sprite = gameManager.cardBack; // show back initially
    }

    public void FlipCard()
    {
        if (!isFlipped && (gameManager.firstCard == null || gameManager.secondCard == null))
        {
            isFlipped = true;
            cardImage.sprite = gameManager.cardFaces[cardID]; // show front
            gameManager.CardFlipped(this);
        }
    }

    public void HideCard()
    {
        isFlipped = false;
        cardImage.sprite = gameManager.cardBack; // show back
    }
}
