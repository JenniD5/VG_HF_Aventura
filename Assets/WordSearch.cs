using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class WordSearch : MonoBehaviour
{
    public int rows = 15;
    public int cols = 15;

    public GridLayoutGroup gridParent;
    public GameObject letterPrefab;

    public List<string> wordsToFind;
    private List<string> foundWords = new List<string>();

    char[,] gridLetters;

    List<Letter> currentSelection = new List<Letter>();


    [Header("UI PALABRAS")]
    public Transform wordsPanel;
    public GameObject wordPrefab;

    Dictionary<string, TMP_Text> wordTexts = new Dictionary<string, TMP_Text>();


    [Header("PANEL GANAR")]
    public GameObject winPanel;


    [Header("SIGUIENTE NIVEL")]
    public string nextLevelName;


    void Start()
    {
        gridLetters = new char[rows, cols];

        FillGrid();
        CreateUIGrid();
        SetupGridLayout();
        SetupWordsPanel();

        if (winPanel != null)
            winPanel.SetActive(false);
    }


    void SetupWordsPanel()
    {
        foreach (string word in wordsToFind)
        {
            GameObject obj = Instantiate(wordPrefab, wordsPanel);

            TMP_Text txt = obj.GetComponentInChildren<TMP_Text>();
            txt.text = word;
            txt.color = Color.white;

            wordTexts.Add(word, txt);
        }
    }


    void FillGrid()
    {
        foreach (string word in wordsToFind)
            PlaceWord(word.ToUpper());

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (gridLetters[r, c] == '\0')
                    gridLetters[r, c] = (char)('A' + Random.Range(0, 26));
            }
        }
    }


    void PlaceWord(string word)
    {
        int[,] dirs =
        {
            {1,0},{-1,0},{0,1},{0,-1},
            {1,1},{-1,-1},{1,-1},{-1,1}
        };

        bool placed = false;

        while (!placed)
        {
            int dir = Random.Range(0, 8);

            int dr = dirs[dir,0];
            int dc = dirs[dir,1];

            int r = Random.Range(0, rows);
            int c = Random.Range(0, cols);

            int endR = r + dr * (word.Length - 1);
            int endC = c + dc * (word.Length - 1);

            if (endR < 0 || endR >= rows || endC < 0 || endC >= cols)
                continue;

            bool fits = true;

            for (int i = 0; i < word.Length; i++)
            {
                int rr = r + dr * i;
                int cc = c + dc * i;

                if (gridLetters[rr,cc] != '\0' && gridLetters[rr,cc] != word[i])
                {
                    fits = false;
                    break;
                }
            }

            if (!fits) continue;

            for (int i = 0; i < word.Length; i++)
            {
                int rr = r + dr * i;
                int cc = c + dc * i;

                gridLetters[rr,cc] = word[i];
            }

            placed = true;
        }
    }


    void CreateUIGrid()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                GameObject obj = Instantiate(letterPrefab, gridParent.transform);

                Letter l = obj.GetComponent<Letter>();
                l.Setup(r,c,gridLetters[r,c],this);
            }
        }
    }


    public void StartSelection()
    {
        ClearSelection();
    }


    public void SelectLetter(Letter letter)
    {
        if (!currentSelection.Contains(letter))
            currentSelection.Add(letter);
    }


    public void EndSelection()
    {
        CheckWord();
    }


    void CheckWord()
    {
        if (currentSelection.Count < 2)
        {
            ClearSelection();
            return;
        }

        string word = "";

        foreach (var l in currentSelection)
            word += l.GetLetter();

        string reverse = Reverse(word);

        foreach (string target in wordsToFind)
        {
            if (!foundWords.Contains(target) &&
                (word == target || reverse == target))
            {
                FoundWord(target);
                return;
            }
        }

        ClearSelection();
    }


    string Reverse(string s)
    {
        char[] arr = s.ToCharArray();
        System.Array.Reverse(arr);
        return new string(arr);
    }


    void FoundWord(string word)
    {
        foundWords.Add(word);

        foreach (var l in currentSelection)
            l.Highlight();

        StartCoroutine(AnimateWord(word));

        currentSelection.Clear();

        if (foundWords.Count == wordsToFind.Count)
            WinGame();
    }


    IEnumerator AnimateWord(string word)
    {
        if (!wordTexts.ContainsKey(word)) yield break;

        TMP_Text txt = wordTexts[word];

        float t = 0;

        Vector3 start = txt.transform.localScale;
        Vector3 target = start * 1.3f;

        while (t < 1)
        {
            t += Time.deltaTime * 6;
            txt.transform.localScale = Vector3.Lerp(start, target, t);
            yield return null;
        }

        txt.color = Color.green;

        t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * 6;
            txt.transform.localScale = Vector3.Lerp(target, start, t);
            yield return null;
        }
    }


    void WinGame()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
    }


    public void NextLevel()
    {
        SceneManager.LoadScene(nextLevelName);
    }


    void ClearSelection()
    {
        foreach (var l in currentSelection)
        {
            if (!l.IsFound())
                l.Deselect();
        }

        currentSelection.Clear();
    }


    void SetupGridLayout()
    {
        gridParent.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridParent.constraintCount = cols;

        RectTransform rt = gridParent.GetComponent<RectTransform>();

        float size = Mathf.Min(rt.rect.width / cols, rt.rect.height / rows);

        gridParent.cellSize = new Vector2(size,size);
    }
}