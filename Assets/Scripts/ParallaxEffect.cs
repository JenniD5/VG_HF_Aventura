using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public float parallaxSpeed = 0.2f;
    private float startPos;
    private float length;

    void Start()
    {
        startPos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        float distance = Camera.main.transform.position.x * parallaxSpeed;
        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }
}
