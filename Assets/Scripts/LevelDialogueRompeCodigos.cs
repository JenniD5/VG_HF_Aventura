using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelDialogueRompeCodigos : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;

    public Image dialogueImage;   // Imagen que se mostrará
    public Sprite[] images;       // Imagen por cada línea

    private string saveKey = "RompeCodigosIntroVisto";

    private string[] lines =
    {
        "Estás avanzando muy bien.",
        "Pero en esta misión necesitarás lógica.",
        "Encontrarás frases incompletas.",
        "Y tres posibles fragmentos para completarlas.",
        "Usa las flechas para mover las frases.",
        "Tu objetivo es formar el enunciado correcto.",
        "Si eliges bien, desbloquearás la siguiente misión."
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