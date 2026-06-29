using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Asegúrate de incluir el espacio de nombres para SceneManagement
using UnityEngine.UI; // Asegúrate de incluir el espacio de nombres para UI

public class ImageChanger : MonoBehaviour
{
    public Image panelImage;         // El componente Image que muestra las imágenes
    public Sprite[] sprites;         // Lista de sprites a mostrar
    public Button nextButton;        // Botón "Siguiente"
    public GameObject playButton;    // Botón "Jugar"

    private int currentIndex = 0;

    public void ShowNextImage()
    {
        // Verificar si hay imágenes y si el panel existe
        if (sprites.Length == 0 || panelImage == null)
            return;

        // Mostrar la imagen actual
        panelImage.sprite = sprites[currentIndex];

        // Aumentar el índice si no es la última imagen
        currentIndex++;

        // Si llegamos al final:
        if (currentIndex >= sprites.Length)
        {
            // Oculta el botón "Siguiente" y muestra el botón "Jugar"
            nextButton.gameObject.SetActive(false);
            if (playButton != null)
                playButton.SetActive(true);
        }
    }

    private void Start()
    {
        // Mostrar la primera imagen al iniciar
        ShowNextImage();

        // Asegurar que el botón "Jugar" esté oculto al inicio
        if (playButton != null)
            playButton.SetActive(false);
    }

    public void PlayGame()
    {
       SceneManager.LoadScene(1); // Cambia por el nombre real de tu escena
    }

    public GameObject targetPanel;

    public void ShowPanel()
    {
        if (targetPanel != null)
            targetPanel.SetActive(true);
    }
}