using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelMemoramaDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;

    public Image dialogueImage;        // Imagen que se mostrará
    public Sprite[] images;            // Arreglo de imágenes

    private string saveKey = "MemoramaIntroVisto";

    private string[] lines =
    {
        "Toda misión necesita una guía.",
        "En Hortifrut, esa guía son nuestros valores.",
        "Ellos orientan nuestras decisiones y la forma en que trabajamos cada día",
        "Tu primera misión es descubrirlos.",
        "Frente a ti verás varias cartas.",
        "Haz clic en una carta para voltearla.",
        "Debes encontrar el par correcto: el valor y su significado.",  
        "Si logras unirlos, habrás descubierto una parte clave de nuestra cultura.",
        "Concéntrate…y comienza la misión."
    };

    private int index = 0;

    void Start()
    {
        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            panelIntro.SetActive(false);
            return;
        }

        panelIntro.SetActive(true);
        ShowLine();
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
        }
    }

    void ShowLine()
    {
        dialogueText.text = lines[index];

        if (index < images.Length)
        {
            dialogueImage.sprite = images[index];
        }
    }
}