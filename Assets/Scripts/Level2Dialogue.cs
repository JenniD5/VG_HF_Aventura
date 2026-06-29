using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Level2Dialogue : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public Image characterImage;          
    public Sprite[] characterSprites;      // Imagen del personaje por línea

    [Header("Dialogue")]
    public string dialogueID = "IntroNivel1"; // ID único para PlayerPrefs
    public string[] lines;
    public float timeBetweenLines = 2f;
    public float typingSpeed = 0.04f;

    [Header("Audio")]
    public AudioClip typingSound;           // Sonido de tipeo
    public AudioClip[] voiceLines;          // Voz del personaje por línea

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Si ya vio el diálogo, no mostrarlo
        if (PlayerPrefs.GetInt(dialogueID, 0) == 1)
        {
            dialoguePanel.SetActive(false);
            return;
        }

        // Guardamos inmediatamente que ya se mostró
        PlayerPrefs.SetInt(dialogueID, 1);
        PlayerPrefs.Save();

        dialoguePanel.SetActive(true);
        StartCoroutine(PlayDialogue());
    }

    IEnumerator PlayDialogue()
    {
        for (int i = 0; i < lines.Length; i++)
        {
            // Cambiar imagen según la línea
            if (characterSprites.Length > i && characterImage != null)
                characterImage.sprite = characterSprites[i];

            // Reproducir voz de la línea
            if (voiceLines.Length > i && audioSource != null && voiceLines[i] != null)
            {
                audioSource.clip = voiceLines[i];
                audioSource.Play();
            }

            // Escribir la línea con efecto de tipeo
            yield return StartCoroutine(TypeLine(lines[i]));

            // Esperar hasta que termine la voz
            if (voiceLines.Length > i && audioSource.clip != null)
                yield return new WaitForSeconds(audioSource.clip.length);

            // Tiempo entre líneas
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

            // Sonido de tipeo
            if (typingSound != null && audioSource != null)
                audioSource.PlayOneShot(typingSound, 0.5f); // 0.5f volumen para que no tape la voz

            yield return new WaitForSeconds(typingSpeed);
        }
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}