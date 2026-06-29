using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class levelDialogueQuiz : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;

    public Image dialogueImage;   // Imagen que se mostrará
    public Sprite[] images;       // Imagen por cada línea

    private string saveKey = "QuizIntroVisto";

    private string[] lines =
    {
        "Has llegado a la última misión.",
        "Aquí pondrás a prueba todo lo aprendido.",
        "Aparecerá una pregunta en pantalla.",
        "Selecciona la respuesta que consideres correcta.",
        "Si aciertas, se marcará en verde.",
        "Si no es correcta, aparecerá en rojo.",
        "Luego presiona la flecha para continuar.",
        "Completa el desafío final para terminar tu misión.",
        "¡Comencemos!"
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
            PlayerPrefs.SetInt(saveKey, 1);
            PlayerPrefs.Save();

            panelIntro.SetActive(false);
        }
    }
}