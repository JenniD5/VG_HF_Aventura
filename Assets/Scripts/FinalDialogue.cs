using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FinalDialogue : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("Panel siguiente")]
    public GameObject panelSiguiente; // 👈 OPCIONAL (ej: menú o juego)

    [Header("Personaje")]
    public Image characterImage;
    public Sprite[] characterSprites;

    [Header("Guardar progreso")]
    public string dialogueID = "FinalDialogueSeen";
    public bool forzarMostrar = true;

    [Header("Texto del diálogo")]
    public string[] lines =
    {
        "Hola explorador.",
        "Bienvenido al mundo Hortifrut.",
        "Tu misión será descubrir nuestros valores.",
        "Prepárate para comenzar."
    };

    [Header("Velocidades")]
    public float timeBetweenLines = 2f;
    public float typingSpeed = 0.04f;

    [Header("Sonido")]
    public AudioClip typingSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (!forzarMostrar && PlayerPrefs.GetInt(dialogueID, 0) == 1)
        {
            dialoguePanel.SetActive(false);
            return;
        }

        dialoguePanel.SetActive(true);
        StartCoroutine(PlayDialogue());
    }

    IEnumerator PlayDialogue()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            if (characterSprites != null && characterSprites.Length > i && characterImage != null)
            {
                characterImage.sprite = characterSprites[i];
            }

            yield return StartCoroutine(TypeLine(lines[i]));
            yield return new WaitForSeconds(timeBetweenLines);
        }

        EndDialogue();
    }

    IEnumerator TypeLine(string line)
    {
        dialogueText.text = "";

        foreach (char letter in line)
        {
            dialogueText.text += letter;

            if (typingSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(typingSound);
            }

            yield return new WaitForSeconds(typingSpeed);
        }
    }

    void EndDialogue()
    {
        dialogueText.text = lines[lines.Length - 1];

        PlayerPrefs.SetInt(dialogueID, 1);
        PlayerPrefs.Save();

        Debug.Log("Diálogo terminado");

       
    }
}