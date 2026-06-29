using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int cardId;                  // ID del par
    public GameObject front;            // Cara frontal
    public GameObject back;             // Cara trasera
    public Image frontImage;            // Imagen del frente

    private bool isFlipped = false;
    private MemoryGameManager gameManager;

    private void Start()
    {
        gameManager = FindObjectOfType<MemoryGameManager>();
        ShowBack();
    }

    public void SetImage(Sprite sprite)
    {
        frontImage.sprite = sprite;
    }

    // Devuelve la imagen del frente (para panel de cartas encontradas)
    public Sprite GetFrontImage()
    {
        return frontImage.sprite;
    }

    public void OnCardClicked()
    {
        if (!isFlipped)
        {
            ShowFront();
            gameManager.CardSelected(this); // Informar al manager
        }
    }

    public void ShowFront()
    {
        isFlipped = true;
        front.SetActive(true);
        back.SetActive(false);
    }

    public void ShowBack()
    {
        isFlipped = false;
        front.SetActive(false);
        back.SetActive(true);
    }
}
