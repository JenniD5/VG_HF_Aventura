using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float speed = 50f;            // Velocidad en píxeles por segundo
    public float resetX = -1000f;        // Donde reaparece
    public float endX = 1000f;           // Límite derecho

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        rectTransform.anchoredPosition += Vector2.right * speed * Time.deltaTime;

        if (rectTransform.anchoredPosition.x > endX)
        {
            rectTransform.anchoredPosition = 
                new Vector2(resetX, rectTransform.anchoredPosition.y);
        }
    }
}