using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BTNJugar : MonoBehaviour
{
  public void CargarEscena(string nombreEscena)
    {
        SceneManager.LoadScene("Nivel");
    }
}
