using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Letter : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler
{
    public int row;
    public int col;

    Text letterText;
    Image background;
    WordSearch manager;

    bool isSelected = false;
    bool isFound = false;

    static bool isDragging = false;

    void Awake()
    {
        letterText = GetComponentInChildren<Text>();
        background = GetComponent<Image>();
    }

    public void Setup(int r, int c, char letter, WordSearch m)
    {
        row = r;
        col = c;
        manager = m;
        letterText.text = letter.ToString();
    }

    public char GetLetter()
    {
        return letterText.text[0];
    }

    public void Select()
    {
        if (isFound) return;

        isSelected = true;
        background.color = Color.yellow;
    }

    public void Deselect()
    {
        if (isFound) return;

        isSelected = false;
        background.color = Color.white;
    }

    public void Highlight()
    {
        isFound = true;
        background.color = Color.green;
    }

    public bool IsFound()
    {
        return isFound;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isFound) return;

        isDragging = true;

        manager.StartSelection();
        Select();
        manager.SelectLetter(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isDragging && !isSelected && !isFound)
        {
            Select();
            manager.SelectLetter(this);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        manager.EndSelection();
    }
}