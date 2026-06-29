using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class level3dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;
    public PlayerController player;

    private string saveKey = "Nivel1IntroVisto";

    private string[] lines =
    {
        "Excelente.",
        "Ahora conoces algunas de las competencias que fortalecen a nuestro equipo.",
        "Cuando las personas trabajan con estas habilidades…",
        "suceden cosas extraordinarias.",
        "Por eso en Hortifrut reconocemos a quienes viven estos principios.",
        "Y eso nos lleva a la siguiente misión."
    };

    private int index = 0;

    void Start()
    {
        // Buscar jugador si no está asignado
        if (player == null)
            player = FindObjectOfType<PlayerController>();

        // Si ya vio el diálogo
        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            panelIntro.SetActive(false);
            player.canMove = true;
            return;
        }

        // Si es la primera vez
        player.canMove = false;
        panelIntro.SetActive(true);
        dialogueText.text = lines[index];
    }

    public void NextLine()
    {
        index++;

        if (index < lines.Length)
        {
            dialogueText.text = lines[index];
        }
        else
        {
            // Guardamos que ya fue visto
            PlayerPrefs.SetInt(saveKey, 1);
            PlayerPrefs.Save();

            panelIntro.SetActive(false);
            player.canMove = true;
        }
    }
}
