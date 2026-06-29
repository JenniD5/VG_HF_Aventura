using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroDialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;

    public Image characterImage;      // Imagen del personaje
    public Sprite[] characterSprites; // Sprite por cada línea

    private string[] lines = new string[]
    {
        "Bienvenido/a a Hortifrut.",
        "Conectamos campos, personas y mercados alrededor del mundo.",
        "En una operación global, la alineación cultural es estratégica.",
        "Hoy participarás en esta aventura",
        "Tu misión es superar cada uno de los retos",
        "Tu viaje comienza ahora."
    };

    private int index = 0;

    void Start()
    {
        ShowLine();
    }

    void ShowLine()
    {
        dialogueText.text = lines[index];

        // Cambiar imagen según la línea
        if (characterSprites.Length > index && characterImage != null)
        {
            characterImage.sprite = characterSprites[index];
        }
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
            SceneManager.LoadScene("instrucciones"); // Cambia por tu escena real
        }
    }
}