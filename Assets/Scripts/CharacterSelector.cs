using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public void SeleccionarHombre()
    {
        CharacterSelectionData.selectedCharacter = "hombre";
        PlayerPrefs.SetString("personaje", "hombre"); // guardado permanente
        SceneManager.LoadScene("Level"); // reemplaza con el nombre de tu escena de juego
    }

    public void SeleccionarMujer()
    {
        CharacterSelectionData.selectedCharacter = "mujer";
        PlayerPrefs.SetString("personaje", "mujer"); // guardado permanente
        SceneManager.LoadScene("Level");
    }
}
