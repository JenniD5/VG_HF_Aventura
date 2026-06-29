using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class WordClue
{
    public string answer;    // en mayúsculas sin espacios (usa Ñ si quieres)
    public int row;          // fila inicial (0-index)
    public int col;          // columna inicial (0-index)
    public bool isAcross;    // true=horizontal, false=vertical
    [TextArea(1,3)]
    public string clue;      // pista
}

public class CrosswordManager : MonoBehaviour
{
    [Header("Board")]
    public int rows = 10;
    public int cols = 10;
    public Transform gridParent;      // PanelGrid con GridLayoutGroup
    public GameObject cellPrefab;

    [Header("UI")]
    public Text acrossCluesText;
    public Text downCluesText;
    public Button checkButton;
    public Button revealButton;
    public Button clearButton;

    [Header("Win")]
        
    public GameObject winPanel;   
    public string nextSceneName;   // 👈 arrástralo desde el inspector

    [Header("Words")]
    public List<WordClue> words = new List<WordClue>();

    // Interno
    CrosswordCell[,] cells;
    int[,] acrossWordId; // -1 si no pertenece a palabra horizontal
    int[,] downWordId;   // -1 si no pertenece a palabra vertical
    List<List<CrosswordCell>> wordCells = new List<List<CrosswordCell>>();

    int selectedWordIndex = -1;
    bool selectedIsAcross = true;

    void Start()
    {
        BuildEmptyGrid();
        PlaceWords();
        NumberAndListClues();

        if (checkButton) checkButton.onClick.AddListener(CheckAll);
        if (revealButton) revealButton.onClick.AddListener(RevealOne);
        if (clearButton) clearButton.onClick.AddListener(ClearAll);

        if (winPanel) winPanel.SetActive(false); // 👈 oculto al inicio
    }

    // 1) Construir grilla vacía
    void BuildEmptyGrid()
    {
        cells = new CrosswordCell[rows, cols];
        acrossWordId = new int[rows, cols];
        downWordId = new int[rows, cols];

        float cellSize = 50f;

        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                var go = Instantiate(cellPrefab, gridParent);
                var cell = go.GetComponent<CrosswordCell>();
                cell.row = r;
                cell.col = c;
                cell.SetBlock(true);
                cells[r, c] = cell;

                acrossWordId[r, c] = -1;
                downWordId[r, c] = -1;

                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(c * cellSize, -r * cellSize);
                rt.sizeDelta = new Vector2(cellSize, cellSize);

                var btn = go.GetComponent<Button>();
                if (btn != null)
                {
                    int rr = r, cc = c;
                    btn.onClick.AddListener(() => OnCellClicked(rr, cc));
                }
            }
    }

    // 2) Colocar palabras
    void PlaceWords()
    {
        wordCells.Clear();

        for (int w = 0; w < words.Count; w++)
        {
            WordClue wc = words[w];
            string ans = wc.answer.Trim().ToUpperInvariant();

            var list = new List<CrosswordCell>();
            for (int i = 0; i < ans.Length; i++)
            {
                int r = wc.row + (wc.isAcross ? 0 : i);
                int c = wc.col + (wc.isAcross ? i : 0);
                if (r < 0 || c < 0 || r >= rows || c >= cols)
                {
                    Debug.LogError($"Palabra '{wc.answer}' se sale del tablero en ({r},{c})");
                    continue;
                }

                var cell = cells[r, c];
                if (!cell.isBlock && cell.solution != '\0' && cell.solution != ans[i])
                {
                    Debug.LogError($"Conflicto de cruce en ({r},{c}): '{cell.solution}' vs '{ans[i]}'");
                }

                cell.SetSolutionChar(ans[i]);
                list.Add(cell);

                if (wc.isAcross) acrossWordId[r, c] = w;
                else downWordId[r, c] = w;
            }
            wordCells.Add(list);
        }
    }

    // 3) Numeración y pistas
    void NumberAndListClues()
    {
        int number = 1;
        Dictionary<(int, int), int> startNumber = new Dictionary<(int, int), int>();
        System.Text.StringBuilder across = new System.Text.StringBuilder();
        System.Text.StringBuilder down = new System.Text.StringBuilder();

        for (int w = 0; w < words.Count; w++)
        {
            var wc = words[w];
            int r = wc.row, c = wc.col;
            var key = (r, c);
            if (!startNumber.ContainsKey(key))
            {
                startNumber[key] = number++;
                cells[r, c].SetNumber(startNumber[key].ToString());
            }
            int n = startNumber[key];
            if (wc.isAcross) across.AppendLine($"{n}. {wc.clue}");
            else down.AppendLine($"{n}. {wc.clue}");
        }

        if (acrossCluesText) acrossCluesText.text = across.ToString();
        if (downCluesText) downCluesText.text = down.ToString();
    }

    // 4) Selección
    public void OnCellClicked(int r, int c)
    {
        int aw = acrossWordId[r, c];
        int dw = downWordId[r, c];

        if (aw == -1 && dw == -1) return;

        if (aw != -1 && dw != -1)
        {
            if (selectedWordIndex == aw && selectedIsAcross) { selectedWordIndex = dw; selectedIsAcross = false; }
            else { selectedWordIndex = aw; selectedIsAcross = true; }
        }
        else if (aw != -1) { selectedWordIndex = aw; selectedIsAcross = true; }
        else { selectedWordIndex = dw; selectedIsAcross = false; }

        HighlightSelected();
        FocusFirstEmptyOrNext(r, c);
    }

    void HighlightSelected()
    {
        foreach (var list in wordCells)
            foreach (var cell in list)
                cell.SetHighlight(false);

        if (selectedWordIndex < 0) return;
        foreach (var cell in wordCells[selectedWordIndex])
            cell.SetHighlight(true);
    }

    void FocusFirstEmptyOrNext(int r, int c)
    {
        if (selectedWordIndex < 0) return;
        var list = wordCells[selectedWordIndex];

        foreach (var cell in list)
        {
            if (cell.GetUserChar() == '\0') { cell.Focus(); return; }
        }
        foreach (var cell in list)
        {
            if (cell.row == r && cell.col == c) { cell.Focus(); return; }
        }
        list[0].Focus();
    }

    // 5) Auto-avance
    public void OnCellTyped(CrosswordCell cell)
    {
        if (selectedWordIndex < 0) return;
        var list = wordCells[selectedWordIndex];

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == cell)
            {
                int next = i + 1;
                if (next < list.Count) list[next].Focus();
                break;
            }
        }

        // 👇 Cada vez que el jugador escribe, revisamos si ganó
       // if (CheckWin()) ShowWinPanel();
    }

    // 6) Revisar
    public void CheckAll()
    {
        bool allCorrect = true; // asumimos que todo está bien

        foreach (var cell in cells)
        {
            if (cell.isBlock) continue;
            char u = cell.GetUserChar();
            if (u == '\0') 
            { 
                cell.SetHighlight(false); 
                cell.GetComponent<Image>().color = Color.white; 
                allCorrect = false;
                continue; 
            }

            if (u == cell.solution)
                cell.GetComponent<Image>().color = new Color(0.75f, 1f, 0.75f);  // verde
            else
            {
                cell.GetComponent<Image>().color = new Color(1f, 0.75f, 0.75f);    // rojo
                allCorrect = false;
            }
        }

    // 👇 mostrar panel si todo está correcto
        if (allCorrect) ShowWinPanel();
    }

    // 7) Revelar
    public void RevealOne()
    {
        if (selectedWordIndex < 0) return;
        var list = wordCells[selectedWordIndex];
        foreach (var cell in list)
        {
            if (cell.GetUserChar() != cell.solution)
            {
                if (cell.input) cell.input.text = cell.solution.ToString();
                OnCellTyped(cell);
                return;
            }
        }
    }

    // 8) Limpiar
    public void ClearAll()
    {
        foreach (var cell in cells)
        {
            if (cell.isBlock) continue;
            if (cell.input) cell.input.text = "";
            cell.GetComponent<Image>().color = Color.white;
        }
        if (winPanel) winPanel.SetActive(false); // 👈 también ocultamos el panel al limpiar
    }

    // --- NUEVO: verificación completa ---
    bool CheckWin()
    {
        foreach (var cell in cells)
        {
            if (cell.isBlock) continue;
            if (cell.GetUserChar() != cell.solution) return false;
        }
        return true;
    }

    void ShowWinPanel()
    {
        if (winPanel && !winPanel.activeSelf)
        {
            winPanel.SetActive(true);
            Debug.Log("¡Ganaste el crucigrama!");
        }
    }

    public void GoToNextGame()
    {
       if (!string.IsNullOrEmpty(nextSceneName))
        {
            Debug.Log("Cambiando a la siguiente escena: " + nextSceneName);
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("No se ha asignado nombre de la siguiente escena en el Inspector.");
        }
    }

    // Ejemplo simple de función para cargar otro crucigrama en la misma escena
    void LoadNextCrossword()
    {
        // Aquí puedes limpiar la grilla, reemplazar palabras, pistas, etc.
        // Por simplicidad, se vuelve a colocar las palabras actuales
        PlaceWords();
        NumberAndListClues();
        Debug.Log("Siguiente crucigrama cargado.");
    }

    // ... TODO tu código tal cual (NO cambia nada arriba)

// 🔽 AGREGA ESTO AL FINAL DE LA CLASE (antes de la última llave)
    public void MoveFromCell(CrosswordCell current, int dx, int dy)
    {
        int newRow = current.row + dy;
        int newCol = current.col + dx;

        // límites del tablero
        if (newRow < 0 || newCol < 0 || newRow >= rows || newCol >= cols)
            return;

        var nextCell = cells[newRow, newCol];

        // evitar bloques
        if (nextCell.isBlock) return;

        // mantener tu lógica de selección
        OnCellClicked(newRow, newCol);

        nextCell.Focus();
    }
}

