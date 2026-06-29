using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class LifeUIManager : MonoBehaviour
{
    public static LifeUIManager instance;

    public List<Image> heartImages;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // 🔥 esperar a que GameManager esté listo
        Invoke(nameof(InitLives), 0.05f);
    }

    void InitLives()
    {
        if (GameManager.instance != null)
        {
            SetLives(GameManager.instance.lives);
        }
    }

    public void SetLives(int lives)
    {
        for (int i = 0; i < heartImages.Count; i++)
        {
            if (i < lives)
            {
                heartImages[i].sprite = fullHeart;
                heartImages[i].enabled = true;
            }
            else
            {
                if (emptyHeart != null)
                {
                    heartImages[i].sprite = emptyHeart;
                    heartImages[i].enabled = true;
                }
                else
                {
                    heartImages[i].enabled = false;
                }
            }
        }
    }
}

