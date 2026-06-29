using UnityEngine;
using UnityEngine.UI;

[System.Serializable]

public class Question
{
    public string questionText;      // Pregunta
    public string[] options;         // Opciones
    public int correctAnswerIndex;   // Índice de la respuesta correcta
}

public class QuizManager : MonoBehaviour
{
    [Header("UI References")]
    [Header("Win Panel")]
    public GameObject winPanel;   // Panel que se muestra al ganar
    public Button winButton;      // Botón dentro del panel para ir a otra escena
    public string winSceneName;   // Nombre de la escena a cargar

    public Text questionText;
    public Button[] optionButtons;
    public Text scoreText;
    public Button nextButton;

    [Header("Config")]
    public Question[] questions;

    private int currentQuestionIndex = 0;
    private int score = 0;

    public Button validateButton;


    void Start()
    {
        ShowQuestion();
        nextButton.onClick.AddListener(NextQuestion); // 👈 Asegúrate de esto
    }

    void ShowQuestion()
    {
        if (currentQuestionIndex < questions.Length)
        {
            Question q = questions[currentQuestionIndex];
            questionText.text = q.questionText;

            for (int i = 0; i < optionButtons.Length; i++)
            {
                optionButtons[i].GetComponentInChildren<Text>().text = q.options[i];

                // Resetear color y habilitar botón
                optionButtons[i].GetComponent<Image>().color = Color.white;
                optionButtons[i].interactable = true;

                int optionIndex = i; // Necesario para evitar closure bug
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => CheckAnswer(optionIndex));
            }
        }
        else
        {
            questionText.text = "¡Quiz terminado!";
            foreach (var btn in optionButtons) btn.gameObject.SetActive(false);
            nextButton.gameObject.SetActive(false);
        }
    }

    void CheckAnswer(int index)
    {
        Question q = questions[currentQuestionIndex];

        // Obtener el botón presionado
        Button pressedButton = optionButtons[index];
        Image btnImage = pressedButton.GetComponent<Image>();

        // Si la respuesta es correcta, poner verde, si no, rojo
        if (index == q.correctAnswerIndex)
        {
            score++;
            btnImage.color = Color.green;
        }
        else
        {
            btnImage.color = Color.red;
            // Mostrar también la correcta en verde
            optionButtons[q.correctAnswerIndex].GetComponent<Image>().color = Color.green;
        }

        // Actualizar puntaje
        scoreText.text = "Score: " + score;

        // Deshabilitar todos los botones para que no se pueda elegir otra vez

    }

    void NextQuestion()
    {
        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            // Fin del quiz → mostrar panel de victoria
            if (winPanel != null)
                winPanel.SetActive(true);

            // Desactivar botones de opciones y siguiente
            foreach (var btn in optionButtons) btn.gameObject.SetActive(false);
            nextButton.gameObject.SetActive(false);
            validateButton.gameObject.SetActive(false);
        }
    }
    public void OnWinButtonClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("final2");
    }


}
