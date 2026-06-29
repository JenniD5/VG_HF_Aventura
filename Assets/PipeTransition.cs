using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

public class PipeTransition : MonoBehaviour
{
    public string sceneToLoad; // nombre exacto de la escena a cargar
    private bool playerInZone = false;

    void Update()
    {
        if (playerInZone && Input.GetAxisRaw("Vertical") < 0)
        {
            StartCoroutine(EnterPipe());
        }
    }

    IEnumerator EnterPipe()
    {
        // (Opcional) puedes poner aquí una animación de bajar
        yield return new WaitForSeconds(0.5f); // pequeña pausa
        SceneManager.LoadScene(sceneToLoad);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
        }
    }
}

