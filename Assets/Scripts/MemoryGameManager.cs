using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MemoryGameManager : MonoBehaviour
{
    [Header("Cartas")]
    public GameObject cardPrefab;
    public Transform cardParent;
    public List<WordPair> wordPairs;

    [Header("UI")]
    public Text scoreText;
    public Transform foundPairsPanel;
    public GameObject foundPairPrefab;
    public GameObject winPanel; // Panel de victoria

    private List<Card> selectedCards = new List<Card>();
    private int score = 0;
    private int pairsFound = 0;

    void Start()
    {
        scoreText.text = "Puntos: 0";
        winPanel.SetActive(false); // Oculto al inicio
        SetupCards();
    }

    void SetupCards()
    {
        List<(int, Sprite)> cardData = new List<(int, Sprite)>();

        for (int i = 0; i < wordPairs.Count; i++)
        {
            cardData.Add((i, wordPairs[i].wordImage));
            cardData.Add((i, wordPairs[i].definitionImage));
        }

        // Mezclar
        for (int i = 0; i < cardData.Count; i++)
        {
            var temp = cardData[i];
            int rand = Random.Range(i, cardData.Count);
            cardData[i] = cardData[rand];
            cardData[rand] = temp;
        }

        // Instanciar cartas
        foreach (var data in cardData)
        {
            GameObject newCard = Instantiate(cardPrefab, cardParent);
            Card card = newCard.GetComponent<Card>();
            card.cardId = data.Item1;
            card.SetImage(data.Item2);
        }
    }

    public void CardSelected(Card card)
    {
        if (!selectedCards.Contains(card))
        {
            selectedCards.Add(card);

            if (selectedCards.Count == 2)
            {
                StartCoroutine(CheckMatch());
            }
        }
    }

    IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(1f);

        if (selectedCards[0].cardId == selectedCards[1].cardId)
        {
            score += 10;
            if (scoreText != null)
                scoreText.text = "Puntos: " + score;

            selectedCards[0].gameObject.SetActive(false);
            selectedCards[1].gameObject.SetActive(false);

            ShowFoundPair(selectedCards[0].cardId);

            // Contar pares encontrados
            pairsFound++;
            if (pairsFound >= wordPairs.Count)
            {
                WinGame();
            }
        }
        else
        {
            selectedCards[0].ShowBack();
            selectedCards[1].ShowBack();
        }

        selectedCards.Clear();
    }

    void ShowFoundPair(int pairId)
    {
        if (foundPairsPanel == null || foundPairPrefab == null)
            return;

        GameObject newPairImage = Instantiate(foundPairPrefab, foundPairsPanel);
        Sprite pairSprite = wordPairs[pairId].pairIcon;
        newPairImage.GetComponent<Image>().sprite = pairSprite;
    }

    void WinGame()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
    }

    // Método para el botón “Continuar”
    public void OnContinueButton(string sceneName)
    {
        // Cargar otra escena
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}
