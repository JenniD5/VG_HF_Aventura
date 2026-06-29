using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PhraseDecoder : MonoBehaviour
{
    [System.Serializable]
    public class WordSlot
    {
        public Text wordText;
        public string[] options;
        [HideInInspector] public int currentIndex = 0;
    }

    [System.Serializable]
    public class Round
    {
        public string[] phrase;
        public string hint;
    }

    [Header("Configuración de los slots")]
    [SerializeField] private WordSlot[] slots;

    [Header("Rondas")]
    [SerializeField] private Round[] rounds;

    private int currentRound = 0;
    private string[] correctPhrase;

    [Header("UI")]
    [SerializeField] private Text resultText;
    [SerializeField] private Text hintText;

    [Header("Panel de victoria")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Button nextSceneButton;
    [SerializeField] private string nextSceneName;

    void Start()
    {
        currentRound = 0;

        if (rounds == null || rounds.Length == 0)
        {
            Debug.LogError("No hay rondas configuradas.");
            resultText.text = "Error: no hay rondas configuradas.";
            return;
        }

        // Ocultar panel de victoria
        if (winPanel != null)
            winPanel.SetActive(false);

        // Configurar botón siguiente nivel
        if (nextSceneButton != null)
        {
            nextSceneButton.onClick.RemoveAllListeners();
            nextSceneButton.onClick.AddListener(LoadNextScene);
        }

        StartRound();
    }

    void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("⚠️ nextSceneName no está configurado.");
        }
    }

    void Update()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                ChangeWord(i, 1);

            if (Input.GetKeyDown(KeyCode.Q) && i == 0)
                ChangeWord(0, -1);
        }
    }

    void StartRound()
    {
        if (currentRound >= rounds.Length)
            return;

        correctPhrase = rounds[currentRound].phrase;

        if (correctPhrase == null || correctPhrase.Length == 0)
        {
            Debug.LogError($"Ronda {currentRound} sin frase.");
            resultText.text = "Ronda mal configurada.";
            hintText.text = "";
            return;
        }

        if (slots.Length != correctPhrase.Length)
        {
            Debug.LogWarning($"Slots ({slots.Length}) != palabras de la frase ({correctPhrase.Length}).");
            resultText.text = $"Ajusta slots/phrases (ronda {currentRound + 1}).";
            hintText.text = "";
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].currentIndex = 0;

            if (slots[i].options != null && slots[i].options.Length > 0 && slots[i].wordText != null)
                slots[i].wordText.text = slots[i].options[0];
            else if (slots[i].wordText != null)
                slots[i].wordText.text = "";
        }

        resultText.text = $"Ronda {currentRound + 1}";
        hintText.text = "Pista: " + rounds[currentRound].hint;
    }

    void ChangeWord(int slotIndex, int direction)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return;

        WordSlot slot = slots[slotIndex];

        if (slot.options == null || slot.options.Length == 0 || slot.wordText == null)
            return;

        slot.currentIndex = (slot.currentIndex + direction + slot.options.Length) % slot.options.Length;
        slot.wordText.text = slot.options[slot.currentIndex];
    }

    bool CheckPhrase()
    {
        if (correctPhrase == null || slots.Length != correctPhrase.Length)
            return false;

        bool allCorrect = true;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].wordText == null)
            {
                allCorrect = false;
                continue;
            }

            string slotText = slots[i].wordText.text.Trim().ToUpper();
            string correct = correctPhrase[i].Trim().ToUpper();

            if (slotText != correct)
                allCorrect = false;
        }

        return allCorrect;
    }

    public void ValidatePhrase()
    {
        if (currentRound >= rounds.Length)
            return;

        if (CheckPhrase())
        {
            Debug.Log($"✅ Ronda {currentRound + 1} completada.");

            currentRound++;

            if (currentRound >= rounds.Length)
            {
                if (resultText != null)
                    resultText.text = "¡Juego terminado! Completaste todas las frases.";

                if (hintText != null)
                    hintText.text = "";

                ShowWinPanel();
                return;
            }

            if (resultText != null)
                resultText.text = "¡Frase correcta!";

            StartRound();
        }
        else
        {
            Debug.Log("❌ Frase incorrecta.");

            if (resultText != null)
                resultText.text = "La frase aún no es correcta. ¡Intenta de nuevo!";
        }
    }

    void ShowWinPanel()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            winPanel.transform.SetAsLastSibling();
            Debug.Log("✅ Panel de victoria activado.");
        }
        else
        {
            Debug.LogWarning("⚠️ WinPanel no asignado.");
        }
    }

    // Botones individuales para UI
    public void Slot0Up() => ChangeWord(0, 1);
    public void Slot0Down() => ChangeWord(0, -1);

    public void Slot1Up() => ChangeWord(1, 1);
    public void Slot1Down() => ChangeWord(1, -1);

    public void Slot2Up() => ChangeWord(2, 1);
    public void Slot2Down() => ChangeWord(2, -1);

    public void Slot3Up() => ChangeWord(3, 1);
    public void Slot3Down() => ChangeWord(3, -1);

    // Método para probar victoria en el editor
    public void ForceWinPanel()
    {
        ShowWinPanel();
    }
} 

