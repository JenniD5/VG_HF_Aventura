using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialoguePreguntas : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;

    public Image dialogueImage;
    public Sprite[] images;

    private string saveKey = "SopaIntroVisto";

    // 🔥 Activa esto solo cuando estés probando en WebGL
    public bool modoPrueba = true;

    private string[] lines =
    {
        "En este reto tendrás que pensar rápido y elegir la mejor respuesta antes de que el tiempo se termine.",
        "Cada pregunta pondrá a prueba tu atención y tu capacidad para tomar buenas decisiones.",
        "Recuerda: aquí la velocidad importa, pero elegir bien importa aún más.",
        "Concéntrate, confía en ti y prepárate para responder.",
        "¿Listo? ¡Que comiencen las MiniDecisiones!",
    };

    private int index = 0;

    void Start()
    {
        Debug.Log("Start ejecutado");

        // 🔥 Modo prueba (ignora PlayerPrefs)
        if (modoPrueba)
        {
            PlayerPrefs.DeleteKey(saveKey);
            Debug.Log("Modo prueba activo: PlayerPrefs borrado");
        }

        // Validaciones importantes
        if (panelIntro == null)
        {
            Debug.LogError("panelIntro NO está asignado");
            return;
        }

        if (dialogueText == null)
        {
            Debug.LogError("dialogueText NO está asignado");
            return;
        }

        Debug.Log("Valor guardado: " + PlayerPrefs.GetInt(saveKey, 0));

        // Si ya vio la intro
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
        if (index >= lines.Length) return;

        dialogueText.text = lines[index];

        if (dialogueImage != null && images != null && images.Length > index)
        {
            dialogueImage.sprite = images[index];
        }
    }

    public void NextLine()
    {
        Debug.Log("Botón presionado");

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
            Debug.Log("Intro finalizada y guardada");
        }
    }

    // 🔄 Botón opcional para reiniciar
    public void ResetIntro()
    {
        PlayerPrefs.DeleteKey(saveKey);
        Debug.Log("Intro reiniciada");
    }
}