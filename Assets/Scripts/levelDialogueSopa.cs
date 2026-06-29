using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class levelDialogueSopa : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;

    public Image dialogueImage;   // Imagen del personaje o escena
    public Sprite[] images;       // Un sprite por cada línea

    private string saveKey = "SopaIntroVisto";

    private string[] lines =
    {
        "Ahora conoces los valores que nos guían.",
        "Pero también existen habilidades que todos desarrollamos.",
        "Se llaman competencias transversales.",
        "Tu siguiente misión es encontrarlas.",
        "Verás una sopa de letras.",
        "A la derecha aparecerán las palabras que debes buscar.",
        "Arrastra el mouse sobre la palabra para seleccionarla.",
        "Mientras las seleccionas se marcarán en amarillo.",
        "Cuando completes una palabra correcta, se pondrá en color verde.",
        "Encuentra todas las competencias para avanzar a la siguiente misión.",
        "¡Comencemos!"
    };

    private int index = 0;

    void Start()
    {
        // Si ya vio el tutorial
        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            panelIntro.SetActive(false);
            return;
        }

        // Primera vez
        panelIntro.SetActive(true);
        ShowLine();
    }

    void ShowLine()
    {
        dialogueText.text = lines[index];

        if (images.Length > index && dialogueImage != null)
        {
            dialogueImage.sprite = images[index];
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
            // Guardamos que ya fue visto
            PlayerPrefs.SetInt(saveKey, 1);
            PlayerPrefs.Save();

            panelIntro.SetActive(false);
        }
    }
}