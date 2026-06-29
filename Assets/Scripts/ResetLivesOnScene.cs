using UnityEngine;
using System.Collections;

public class ResetLivesOnScene : MonoBehaviour
{
    IEnumerator Start()
    {
        // 🔥 esperar a que TODO cargue
        yield return null;
        yield return new WaitForEndOfFrame();

        if (GameManager.instance != null)
        {
            GameManager.instance.lives = 5;
        }

        if (LifeUIManager.instance != null)
        {
            LifeUIManager.instance.SetLives(5);
            Debug.Log("❤️ Corazones restaurados");
        }
        else
        {
            Debug.LogError("❌ LifeUIManager no está listo");
        }
    }
}