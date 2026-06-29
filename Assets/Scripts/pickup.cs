using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pickup : MonoBehaviour
{
    public enum pickupType { coin, gem, health }

    public pickupType pt;

    [SerializeField] GameObject PickupEffect;

    private string id;

    private void Awake()
    {
        // 🔥 Generar ID único basado en escena + posición REDONDEADA
        Vector3 pos = transform.position;

        id = gameObject.scene.name + "_" +
             Mathf.RoundToInt(pos.x * 100) + "_" +
             Mathf.RoundToInt(pos.y * 100);
    }

    private void Start()
    {
        // 🔥 Si ya fue recogida antes, se destruye
        if (GameManager.instance.IsPickupCollected(id))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (pt == pickupType.coin)
        {
            GameManager.instance.IncrementCoinCount();
        }
        else if (pt == pickupType.gem)
        {
            GameManager.instance.IncrementGemCount();
        }

        // 🔥 Guardar como recogida
        GameManager.instance.RegisterPickup(id);

        Instantiate(PickupEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}