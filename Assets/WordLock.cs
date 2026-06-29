using UnityEngine;
using UnityEngine.UI;

public class WordLock : MonoBehaviour
{
    [System.Serializable]
    public class Wheel
    {
        public string[] options;      // palabras posibles
        public Text displayText;      // referencia al texto que se muestra
        [HideInInspector] public int currentIndex = 0;
    }

    public Wheel[] wheels;           // lista de ruedas configuradas en el inspector
    public string[] correctCombination; // combinación ganadora (ej. {"Seguridad", "Ante", "Todo"})
    public Text unlockMessage;       // mensaje que aparece al desbloquear

    void Start()
    {
        // Inicializar cada rueda con su primera opción
        foreach (var wheel in wheels)
        {
            wheel.currentIndex = 0;
            wheel.displayText.text = wheel.options[0];
        }

        unlockMessage.gameObject.SetActive(false);
    }

    public void NextOption(int wheelIndex)
    {
        Wheel wheel = wheels[wheelIndex];
        wheel.currentIndex = (wheel.currentIndex + 1) % wheel.options.Length;
        wheel.displayText.text = wheel.options[wheel.currentIndex];
        CheckCombination();
    }

    public void PrevOption(int wheelIndex)
    {
        Wheel wheel = wheels[wheelIndex];
        wheel.currentIndex = (wheel.currentIndex - 1 + wheel.options.Length) % wheel.options.Length;
        wheel.displayText.text = wheel.options[wheel.currentIndex];
        CheckCombination();
    }

    void CheckCombination()
    {
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i].options[wheels[i].currentIndex] != correctCombination[i])
                return; // aún no está bien
        }

        // Si llegó aquí, todas las palabras están correctas
        Unlock();
    }

    void Unlock()
    {
        unlockMessage.gameObject.SetActive(true);
        unlockMessage.text = "¡Código desbloqueado! ✅";
        Debug.Log("¡Ganaste!");
        // Aquí puedes añadir sonido, partículas o pasar al siguiente nivel
    }
}