using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Level5Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;
    public PlayerController player;

    private string saveKey = "Nivel1IntroVisto";

    private string[] lines =
    {
        "Estás muy cerca del final.",
        "Has demostrado que puedes pensar, analizar y tomar buenas decisiones.",
        "Eso es exactamente lo que necesitamos en nuestro equipo.",
        "Pero antes de terminar…",
        "hay una última prueba que superar.",
        "Demuestra todo lo que has aprendido."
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
