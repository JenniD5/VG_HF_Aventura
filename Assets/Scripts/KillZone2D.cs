using UnityEngine;

public class KillZone2D : MonoBehaviour
{
    void Start()
    {
        Debug.Log("KILLZONE EN ESCENA");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        ApplyDamage();
    }

    private void ApplyDamage()
    {
        if (GameManager.instance == null) return;

        Debug.Log("DAÑO POR AGUA");
        GameManager.instance.TakeDamage();
    }

    void OnEnable()
    {
        Debug.Log("KILLZONE ACTIVADO");
    }
}