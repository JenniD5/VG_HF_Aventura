using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManagerBenefits : MonoBehaviour
{
    public static GameManagerBenefits Instance;

    [Header("Prefabs & UI")]
    public BenefitCard cardPrefab;
    public Transform spawnArea;
    public Button validateButton;

    [Header("Cards")]
    public List<Sprite> cardImages;
    public List<string> correctZones; // Zona correcta para cada carta
    private List<BenefitCard> allCards = new List<BenefitCard>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        SpawnAllCards();
        validateButton.onClick.AddListener(ValidateAllCards);
    }

    private void SpawnAllCards()
    {
        for (int i = 0; i < cardImages.Count; i++)
        {
            BenefitCard card = Instantiate(cardPrefab, spawnArea);
            card.Setup(cardImages[i]);
            allCards.Add(card);
        }
    }

    private void ValidateAllCards()
    {
        for (int i = 0; i < allCards.Count; i++)
        {
            BenefitCard card = allCards[i];

            if (card.currentDropZone != null && card.currentDropZone.zoneName == correctZones[i])
            {
                Debug.Log($"Carta {i + 1}: Correcto!");
            }
            else
            {
                Debug.Log($"Carta {i + 1}: Incorrecto.");
            }
        }
    }
}
