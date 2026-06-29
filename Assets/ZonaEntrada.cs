using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ZonaEntrada : MonoBehaviour
{
  public string sceneToLoad; // asigna el nombre exacto de la escena en el Inspector
    private bool playerOnPipe = false;

    void Update()
    {
        if (playerOnPipe && Input.GetAxisRaw("Vertical") < 0)
        {
            StartCoroutine(EnterPipe());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPipe = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOnPipe = false;
        }
    }

    // 👇 Aquí va la corrutina
    IEnumerator EnterPipe()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = false;

            // animación simulada: deslizamiento hacia abajo
            float elapsed = 0f;
            while (elapsed < 0.5f)
            {
                player.transform.position += Vector3.down * Time.deltaTime;
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        SceneManager.LoadScene(sceneToLoad);
    }
}
