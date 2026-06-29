using UnityEngine;
using UnityEngine.UI;

public class CrosswordCell : MonoBehaviour
{
    [Header("Refs")]
    public Image bgImage;
    public InputField input;
    public Text numberLabel;

    [Header("Runtime")]
    public int row;
    public int col;
    public bool isBlock = true;
    public char solution = '\0';

    [Header("Colors")]
    public Color normalColor = Color.white;          // celdas activas
    public Color blockColor = new Color(0.8f,0.8f,0.8f); // celdas bloqueadas (gris claro)
    public Color highlightColor = new Color(1f, 0.95f, 0.6f); // amarillito
    public float blockOpacity = 0.3f;                // opcional: transparencia de celdas bloqueadas

    void Awake()
    {
        if (bgImage == null) bgImage = GetComponent<Image>();
        if (input != null)
        {
            input.characterLimit = 1;
            input.onValueChanged.AddListener(OnValueChanged);
        }

        SetBlock(true);
    }

    public void SetBlock(bool block)
    {
        isBlock = block;

        if (block)
        {
            // fondo de bloque con opacidad
            Color c = blockColor;
            c.a = blockOpacity;
            if (bgImage != null) bgImage.color = c;

            if (input != null)
            {
                input.text = "";
                input.interactable = false;
                input.gameObject.SetActive(false);
            }
            if (numberLabel) numberLabel.text = "";
        }
        else
        {
            if (bgImage != null)
            {
                Color c = normalColor;
                c.a = 1f;
                bgImage.color = c;
            }

            if (input != null)
            {
                input.gameObject.SetActive(true);
                input.interactable = true;
                input.text = "";
            }
        }
    }

    public void SetSolutionChar(char c)
    {
        solution = char.ToUpperInvariant(c);
        SetBlock(false);
    }

    public void SetNumber(string num)
    {
        if (numberLabel) numberLabel.text = num;
    }

    public void SetHighlight(bool on)
    {
        if (isBlock) return;

        if (bgImage != null)
            bgImage.color = on ? highlightColor : normalColor;
    }

    public char GetUserChar()
    {
        if (input == null || string.IsNullOrEmpty(input.text)) return '\0';
        return char.ToUpperInvariant(input.text[0]);
    }

    public void Focus()
    {
        if (input && input.interactable)
        {
            input.Select();
            input.ActivateInputField();
        }
    }

    void OnValueChanged(string v)
    {
        if (string.IsNullOrEmpty(v)) return;

        input.text = v.Substring(0, 1).ToUpperInvariant();
        input.caretPosition = input.text.Length;

        var mgr = FindObjectOfType<CrosswordManager>();
        if (mgr != null) mgr.OnCellTyped(this);
    }

    // Método para cambiar la opacidad desde afuera si quieres
    public void SetOpacity(float alpha)
    {
        alpha = Mathf.Clamp01(alpha);
        if (bgImage != null)
        {
            Color c = bgImage.color;
            c.a = alpha;
            bgImage.color = c;
        }

        if (input != null && input.textComponent != null)
        {
            Color tc = input.textComponent.color;
            tc.a = alpha;
            input.textComponent.color = tc;
        }

        if (numberLabel != null)
        {
            Color nc = numberLabel.color;
            nc.a = alpha;
            numberLabel.color = nc;
        }
    }
}
