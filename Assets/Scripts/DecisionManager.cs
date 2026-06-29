using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class DecisionManager : MonoBehaviour
{
    [System.Serializable]
    public class Decision
    {
        [TextArea(2,4)]
        public string situationText;

        public string optionA;
        public bool isCorrectA;

        public string optionB;
        public bool isCorrectB;
    }

    [Header("Banco de preguntas")]
    public Decision[] allQuestions;
    public int questionsToPlay = 10;

    private List<Decision> selectedQuestions = new List<Decision>();

    private int currentQuestion = 0;
    private int correctAnswers = 0;

    [Header("UI Principal")]
    public Text situationText;
    public Text feedbackText;
    public Text timerText;
    public Text progressText;

    public Button buttonA;
    public Button buttonB;

    public Text buttonAText;
    public Text buttonBText;

    [Header("Panel Final")]
    public GameObject finalPanel;
    public Text finalScoreText;
    public Button nextSceneButton;

    [Header("Tiempo")]
    public float timePerQuestion = 5f;

    [Header("Tiempo entre preguntas")]
    public float delayBetweenQuestions = 7f;

    [Header("Inicio")]
    public Button startButton;
    public float startDelay = 3f;

    [Header("Siguiente Escena")]
    public string nextSceneName;

    private float timer;
    private bool answered = false;

    void Start()
    {
        finalPanel.SetActive(false);
        feedbackText.gameObject.SetActive(false);

        PrepareQuestions();

        // Desactivar botones al inicio
        buttonA.interactable = false;
        buttonB.interactable = false;

        situationText.text = "Presiona INICIAR";

        // Listener del botón
        startButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        // 🔥 AQUÍ desaparece el botón
        startButton.gameObject.SetActive(false);

        StartCoroutine(DelayInicio());
    }

    IEnumerator DelayInicio()
    {
        buttonA.interactable = false;
        buttonB.interactable = false;

        situationText.text = "Prepárate...";
        feedbackText.gameObject.SetActive(false);

        float tiempo = startDelay;

        while (tiempo > 0)
        {
            tiempo -= Time.deltaTime;

            timerText.text = Mathf.Ceil(tiempo).ToString();
            timerText.color = Color.white;

            yield return null;
        }

        LoadQuestion();
    }

    void PrepareQuestions()
    {
        List<Decision> tempList = new List<Decision>(allQuestions);

        ShuffleList(tempList);

        int amount = Mathf.Min(questionsToPlay, tempList.Count);

        selectedQuestions.Clear();

        for (int i = 0; i < amount; i++)
        {
            selectedQuestions.Add(tempList[i]);
        }
    }

    void ShuffleList(List<Decision> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            Decision temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    void LoadQuestion()
    {
        if (currentQuestion >= selectedQuestions.Count)
        {
            ShowFinalResults();
            return;
        }

        Decision d = selectedQuestions[currentQuestion];

        situationText.text = d.situationText;
        buttonAText.text = d.optionA;
        buttonBText.text = d.optionB;

        progressText.text = "Pregunta " + (currentQuestion + 1) + " / " + selectedQuestions.Count;

        feedbackText.gameObject.SetActive(false);

        buttonA.interactable = true;
        buttonB.interactable = true;

        buttonA.GetComponent<Image>().color = Color.white;
        buttonB.GetComponent<Image>().color = Color.white;

        buttonA.onClick.RemoveAllListeners();
        buttonB.onClick.RemoveAllListeners();

        buttonA.onClick.AddListener(() => ChooseAnswer(true));
        buttonB.onClick.AddListener(() => ChooseAnswer(false));

        StopAllCoroutines();
        StartCoroutine(StartTimer());
    }

    IEnumerator StartTimer()
    {
        answered = false;
        timer = timePerQuestion;

        while (timer > 0)
        {
            timer -= Time.deltaTime;

            timerText.text = Mathf.Ceil(timer).ToString();
            timerText.color = timer <= 2f ? Color.red : Color.white;

            if (answered)
                yield break;

            yield return null;
        }

        TimeOut();
    }

    void ChooseAnswer(bool pickedA)
    {
        if (answered) return;

        answered = true;

        Decision d = selectedQuestions[currentQuestion];
        bool correct = pickedA ? d.isCorrectA : d.isCorrectB;

        Button selectedButton = pickedA ? buttonA : buttonB;

        StartCoroutine(ResolveAnswer(selectedButton, correct));
    }

    IEnumerator ResolveAnswer(Button btn, bool correct)
    {
        yield return StartCoroutine(AnswerAnimation(btn, correct));

        feedbackText.gameObject.SetActive(true);

        if (correct)
        {
            feedbackText.text = "✔ Correcto";
            correctAnswers++;
        }
        else
        {
            feedbackText.text = "❌ Incorrecto";
        }

        DisableButtons();

        yield return new WaitForSeconds(delayBetweenQuestions);

        currentQuestion++;
        LoadQuestion();
    }

    IEnumerator AnswerAnimation(Button btn, bool correct)
    {
        Image img = btn.GetComponent<Image>();
        Vector3 originalScale = btn.transform.localScale;

        btn.transform.localScale = originalScale * 1.15f;
        yield return new WaitForSeconds(0.12f);

        btn.transform.localScale = originalScale;

        img.color = correct ? Color.green : Color.red;

        yield return new WaitForSeconds(0.35f);
    }

    void TimeOut()
    {
        answered = true;

        feedbackText.gameObject.SetActive(true);
        feedbackText.text = "⏳ Tiempo agotado";

        DisableButtons();

        StartCoroutine(NextAfterTimeout());
    }

    IEnumerator NextAfterTimeout()
    {
        yield return new WaitForSeconds(delayBetweenQuestions);

        currentQuestion++;
        LoadQuestion();
    }

    void DisableButtons()
    {
        buttonA.interactable = false;
        buttonB.interactable = false;
    }

    void ShowFinalResults()
    {
        StopAllCoroutines();

        finalPanel.SetActive(true);

        finalScoreText.text = "Respuestas correctas: " +
                              correctAnswers +
                              " / " +
                              selectedQuestions.Count;

        situationText.gameObject.SetActive(false);
        feedbackText.gameObject.SetActive(false);
        timerText.gameObject.SetActive(false);
        progressText.gameObject.SetActive(false);

        buttonA.gameObject.SetActive(false);
        buttonB.gameObject.SetActive(false);

        nextSceneButton.onClick.RemoveAllListeners();
        nextSceneButton.onClick.AddListener(GoToNextScene);
    }

    public void GoToNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}