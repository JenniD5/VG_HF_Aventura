using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CargadorNivel : MonoBehaviour
{
    public GameObject pantallaCarga;
    public Slider barraCarga;
   public void CargarNivel (int NumeroDeEscena)
    {
        StartCoroutine(CargarNivelAsync(NumeroDeEscena));
    }

    IEnumerator CargarNivelAsync(int NumeroDeEscena)
    {
        pantallaCarga.SetActive(true);
        AsyncOperation operacion = SceneManager.LoadSceneAsync(NumeroDeEscena);
        while (!operacion.isDone)
        {
            float Progeso = Mathf.Clamp01(operacion.progress / 0.9f);
            Debug.Log(Progeso);
            barraCarga.value = Progeso;
            yield return null;
        }
    }
}
