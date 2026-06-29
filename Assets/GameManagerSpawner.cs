using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManagerSpawner : MonoBehaviour
{
    public static GameManagerSpawner Instance;

    [Header("UI")]
    public Text scoreText;
    public Text livesText;
    public Text timerText;
    public Text popupText;
    public Text roundText;

    [Header("Rondas")]
    public List<ItemType[]> rounds; // cada elemento = una ronda con ítems
    private int currentRound = 0;

    [Header("Juego")]
    public int score = 0;
    public int lives = 3;
    public float gameTime = 20f; // tiempo por ronda
    public bool IsRunning { get; private set; } = false;

    [Header("Spawner")]
    public Spawner spawner; // referencia al Spawner que instanciará los ítems

    private float timer;

    void Awake() { Instance = this; }

    void Start()
    {
        StartNextRound();
    }

    void Update()
    {
        if (!IsRunning) return;

        timer -= Time.deltaTime;
        timerText.text = "Tiempo: " + Mathf.CeilToInt(timer);

        if (timer <= 0 || lives <= 0)
        {
            EndRound();
        }

        // Input jugador
        if (Input.GetKeyDown(KeyCode.Q)) CheckInput(ItemType.Berry);
        if (Input.GetKeyDown(KeyCode.W)) CheckInput(ItemType.EPP);
        if (Input.GetKeyDown(KeyCode.E)) CheckInput(ItemType.Document);
        if (Input.GetKeyDown(KeyCode.R)) CheckInput(ItemType.Trash);
    }

    void StartNextRound()
    {
        if (currentRound >= rounds.Count)
        {
            EndGame();
            return;
        }

        timer = gameTime;
        roundText.text = "Ronda " + (currentRound + 1);
        IsRunning = true;

        // Pasar los ítems de la ronda actual al Spawner
        spawner.SetRoundItems(rounds[currentRound]);
        spawner.StartSpawning();
    }

    void EndRound()
    {
        IsRunning = false;
        spawner.StopSpawning();
        ClearExistingItems();

        currentRound++;
        ShowPopup("Ronda completada!");
        Invoke(nameof(StartNextRound), 2f); // esperar 2s antes de iniciar la siguiente ronda
    }

    void EndGame()
    {
        IsRunning = false;
        spawner.StopSpawning();
        ShowPopup("¡Juego terminado! Puntaje total: " + score);
    }

    void CheckInput(ItemType type)
    {
        TimedItem item = spawner.FindClosestItem(type);
        if (item != null)
        {
            score += 10;
            scoreText.text = "Puntos: " + score;
            ShowPopup("¡Correcto! " + type);
            Destroy(item.gameObject);
        }
        else
        {
            lives--;
            livesText.text = "Vidas: " + lives;
            ShowPopup("¡Error! " + type);
        }
    }

    void ShowPopup(string message)
    {
        popupText.text = message;
        CancelInvoke(nameof(HidePopup));
        popupText.gameObject.SetActive(true);
        Invoke(nameof(HidePopup), 1.5f);
    }

    void HidePopup() { popupText.gameObject.SetActive(false); }

    void ClearExistingItems()
    {
        foreach (var item in FindObjectsOfType<TimedItem>())
        {
            Destroy(item.gameObject);
        }
    }
    
    public void ItemMissed(ItemType type)
{
    lives--;
    livesText.text = "Vidas: " + lives;
    ShowPopup("¡Se escapó! " + type);

    // Si se acabaron las vidas o el tiempo, terminar ronda
    if (lives <= 0 || timer <= 0)
    {
        EndRound();
    }
}

}
