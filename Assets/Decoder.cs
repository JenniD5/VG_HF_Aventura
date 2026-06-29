using UnityEngine;
using UnityEngine.UI;

public class Decoder : MonoBehaviour
{
    [System.Serializable]
    public class WordSlot
    {
        public Text wordText;        // Texto que muestra la palabra actual
        public string[] options;     // Opciones posibles
        public int currentIndex = 0; // Índice actual
    }

    public WordSlot[] slots;        // Cada palabra de la frase
    public string[] correctPhrase;  // Frase correcta
    public Text resultText;

    void Start()
    {
        // Inicializar con la primera opción de cada slot
        foreach (var slot in slots)
        {
            slot.currentIndex = 0;
            slot.wordText.text = slot.options[0];
        }
    }

    void Update()
    {
        // Recorremos cada slot con teclas (ejemplo: números 1,2,3 controlan cada palabra)
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) // Ejemplo: tecla "1" mueve el primer slot
                ChangeWord(i, 1); // mover hacia abajo
            if (Input.GetKeyDown(KeyCode.Q) && i == 0) // opcional: teclas específicas
                ChangeWord(i, -1);
        }

        // Verificar si la frase está correcta
        if (CheckPhrase())
        {
            resultText.text = "¡Frase descifrada correctamente!";
        }
    }

    void ChangeWord(int slotIndex, int direction)
    {
        WordSlot slot = slots[slotIndex];
        slot.currentIndex = (slot.currentIndex + direction + slot.options.Length) % slot.options.Length;
        slot.wordText.text = slot.options[slot.currentIndex];
    }

    bool CheckPhrase()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].wordText.text != correctPhrase[i])
                return false;
        }
        return true;
    }
}


