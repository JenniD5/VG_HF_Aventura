using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int lives = 5;

    [SerializeField] private TMP_Text coinText;
    [SerializeField] private PlayerController playerController;

    private int coinCount = 0;
    private int gemCount = 0;
    private bool isGameOver = false;
    private Vector3 playerPosition;

    [SerializeField] GameObject levelCompletePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private Button restartButton;
    [SerializeField] TMP_Text leveCompletePanelTitle;
    [SerializeField] TMP_Text levelCompleteCoins;

    public int totalCoins = 0;

    private PlayerData playerData;

    public string nombreJugador;
    public string idEmpleado;

    // ⏱ CRONÓMETRO
    public float tiempoPartida;
    private bool juegoActivo = false;

    [SerializeField] private SendToGoogle sendToGoogle;

    private HashSet<string> collectedPickups = new HashSet<string>();

    private bool canTakeDamage = true;

    private LifeUIManager lifeUI;

    private void Awake()
    {
        Debug.Log("GM AWAKEN: " + GetInstanceID());
        Application.targetFrameRate = 60;

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;

            Debug.Log("GameManager creado");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (lives <= 0)
        {
            lives = 5;
        }

        canTakeDamage = true;
        isGameOver = false;

        coinText = GameObject.FindWithTag("UI_Puntaje")?.GetComponent<TMP_Text>();
        gameOverPanel = GameObject.Find("GameOverPanel");

        lifeUI = FindObjectOfType<LifeUIManager>();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        lifeUI?.SetLives(lives);

        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (coinText == null)
        {
            coinText = GameObject.FindWithTag("UI_Puntaje")?.GetComponent<TMP_Text>();
        }

        CargarDatosJugador();
        CargarSesion();

        UpdateGUI();

        lifeUI = FindObjectOfType<LifeUIManager>();
        lifeUI?.SetLives(lives);

        UIManager.instance.fadeFromBlack = true;
        playerPosition = playerController.transform.position;

        FindTotalPickups();

        // ⏱ FIX CRONÓMETRO (NO reiniciar si viene de sesión)
        if (tiempoPartida <= 0f)
        {
            tiempoPartida = 0f;
        }

        juegoActivo = true;
    }

    private void Update()
    {
        // ⏱ cronómetro global
        if (juegoActivo)
        {
            tiempoPartida += Time.deltaTime;
        }

        GuardarSesion();
    }

    void GuardarSesion()
    {
        PlayerPrefs.SetString("nombre", nombreJugador);
        PlayerPrefs.SetString("id", idEmpleado);
        PlayerPrefs.SetInt("monedas", coinCount);
        PlayerPrefs.SetFloat("tiempo", tiempoPartida);
    }

    void CargarSesion()
    {
        if (string.IsNullOrEmpty(nombreJugador))
            nombreJugador = PlayerPrefs.GetString("nombre", "");

        if (string.IsNullOrEmpty(idEmpleado))
            idEmpleado = PlayerPrefs.GetString("id", "");

        if (coinCount == 0)
            coinCount = PlayerPrefs.GetInt("monedas", 0);

        // ⏱ FIX IMPORTANTE
        if (PlayerPrefs.HasKey("tiempo"))
        {
            tiempoPartida = PlayerPrefs.GetFloat("tiempo");
        }
    }

    private void CargarDatosJugador()
    {
        string username = SessionData.currentUsername;

        if (string.IsNullOrEmpty(username))
        {
            Debug.LogError("No hay usuario activo para cargar datos.");
            return;
        }

        playerData = SaveSystem.LoadPlayer(username);

        if (playerData == null)
        {
            playerData = new PlayerData(username, 0, 0);
        }
        else
        {
            coinCount = playerData.level;
            gemCount = playerData.experience;
        }
    }

    public void GuardarDatosJugador()
    {
        if (playerData == null) return;

        playerData.level = coinCount;
        playerData.experience = gemCount;

        SaveSystem.SavePlayer(playerData);
    }

    public void IncrementCoinCount()
    {
        coinCount++;
        UpdateGUI();
    }

    public void IncrementGemCount()
    {
        gemCount++;
        UpdateGUI();
    }

    private void UpdateGUI()
    {
        if (coinText != null)
            coinText.text = coinCount.ToString();
    }

    public void FindTotalPickups()
    {
        pickup[] pickups = GameObject.FindObjectsOfType<pickup>();

        foreach (pickup pickupObject in pickups)
        {
            if (pickupObject.pt == pickup.pickupType.coin)
            {
                totalCoins += 1;
            }
        }
    }

    public void LevelComplete()
    {
        levelCompletePanel.SetActive(true);
        leveCompletePanelTitle.text = "LEVEL COMPLETE";
        levelCompleteCoins.text = "COINS COLLECTED: " + coinCount + " / " + totalCoins;

        GuardarDatosJugador();
    }

    public void AgregarPuntos(int puntos)
    {
        coinCount += puntos;
        UpdateGUI();
    }

    public int ObtenerPuntos()
    {
        return coinCount;
    }

    private void OnApplicationQuit()
    {
        GuardarDatosJugador();
    }

    public void ActivarCheckpoint(int id, Vector3 nuevaPosicion)
    {
        playerPosition = nuevaPosicion;
    }

    public void Death()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = playerPosition;
        }

        StartCoroutine(SpawnImmunity());
    }

    IEnumerator SpawnImmunity()
    {
        canTakeDamage = false;
        yield return new WaitForSecondsRealtime(1f);
        canTakeDamage = true;
    }

    public void TakeDamage()
    {
        if (!canTakeDamage) return;
        if (lives <= 0) return;

        canTakeDamage = false;

        lives--;

        lifeUI?.SetLives(lives);

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            Death();
            StartCoroutine(DamageCooldown());
        }
    }

    IEnumerator DamageCooldown()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        canTakeDamage = true;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        coinCount = 0;
        PlayerPrefs.SetInt("monedas", 0);
        PlayerPrefs.Save();

        collectedPickups.Clear();

        UpdateGUI();

        lifeUI?.SetLives(lives);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER\nSin vidas";
        }

        // ⏱ parar cronómetro
        juegoActivo = false;

        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        lives = 5;
        isGameOver = false;
        canTakeDamage = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void EnviarResultadosFinales()
    {
        // ⏱ detener cronómetro al enviar
        juegoActivo = false;

        CargarSesion();

        if (sendToGoogle != null)
        {
            Debug.Log("⏱ Tiempo final enviado: " + tiempoPartida);

            sendToGoogle.EnviarDatos(
                nombreJugador,
                idEmpleado,
                coinCount,
                tiempoPartida
            );
        }
    }

    public void RegisterPickup(string id)
    {
        if (!collectedPickups.Contains(id))
        {
            collectedPickups.Add(id);
        }
    }

    public bool IsPickupCollected(string id)
    {
        return collectedPickups.Contains(id);
    }
}