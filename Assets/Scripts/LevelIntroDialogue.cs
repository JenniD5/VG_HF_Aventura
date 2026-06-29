using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelIntroDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;
    public PlayerController player;

    public Image characterImage; // imagen del personaje

    private string saveKey = "Nivel1IntroVisto";

    private string[] lines =
    {
        "Esta es tu primera misión.",
        "Recuerda usar las flechas para avanzar.",
        "Espacio para saltar obstáculos.",
        "Cuidado con el agua. Si caes… empiezas de nuevo.",
        "Llega al final y demuestra que estás listo.",
        
    };

    // sprite por cada línea
    public Sprite[] characterSprites;

    private int index = 0;

    void Start()
    {
        if (player == null)
            player = FindObjectOfType<PlayerController>();

        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            panelIntro.SetActive(false);
            player.canMove = true;
            return;
        }

        player.canMove = false;
        panelIntro.SetActive(true);

        ShowLine();
    }

    void ShowLine()
    {
        dialogueText.text = lines[index];

        if (characterSprites.Length > index)
            characterImage.sprite = characterSprites[index];
    }

    public void NextLine()
    {
        index++;

        if (index < lines.Length)
        {
            ShowLine();
        }
        else
        {
            PlayerPrefs.SetInt(saveKey, 1);
            PlayerPrefs.Save();

            panelIntro.SetActive(false);
            player.canMove = true;
        }
    }
}