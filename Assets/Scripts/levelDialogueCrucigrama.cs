using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class levelDialogueCrucigrama : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public GameObject panelIntro;

    public Image dialogueImage;   // imagen que se mostrará
    public Sprite[] images;       // imagen por cada línea

    private string saveKey = "MemoramaIntroVisto";

    private string[] lines =
    {
        "Cada acción positiva merece ser reconocida.",
        "Por eso existen las insignias de Hortifrut.",
        "Estas representan comportamientos que reflejan nuestros valores.",
        "Tu misión ahora es identificarlas.",
        "Frente a ti verás un crucigrama.",
        "Aparecerán pistas verticales y horizontales.",
        "Usa las pistas para descubrir el nombre correcto de cada insignia.",
        "Completa el crucigrama para continuar.",
        "¡Comencemos!"
    };

    private int index = 0;

    void Start()
    {
        // 🔥 SOLO PARA PRUEBAS (puedes comentar esta línea en versión final)
        PlayerPrefs.DeleteKey(saveKey);

        Debug.Log("Valor guardado: " + PlayerPrefs.GetInt(saveKey, 0));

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

    // ✅ OPCIONAL: botón para reiniciar la intro
    public void ResetIntro()
    {
        PlayerPrefs.DeleteKey(saveKey);
        Debug.Log("Intro reiniciada");
    }
}