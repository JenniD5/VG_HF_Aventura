using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class SendToGoogle : MonoBehaviour
{
    private string URL = "https://script.google.com/macros/s/AKfycbxJOX91lIx0ZycKbTFPzMgEwKtqPje-QM-_vSyN74-CPvLRLAvIfS6GpgpIvFGoaUlpig/exec";

    public void EnviarDatos(string nombre, string empleado, int monedas, float tiempo)
    {
        StartCoroutine(Post(nombre, empleado, monedas, tiempo));
    }

    IEnumerator Post(string nombre, string empleado, int monedas, float tiempo)
    {
        // 📦 crear datos
        Data dataObj = new Data(nombre, empleado, monedas, tiempo);
        string json = JsonUtility.ToJson(dataObj);

        UnityWebRequest www = new UnityWebRequest(URL, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);

        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();

        // ⚠️ importante para Google Apps Script
        www.SetRequestHeader("Content-Type", "text/plain");

        // 🚀 enviar
        yield return www.SendWebRequest();

        // 🟢 RESPUESTA EXITOSA
        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Datos enviados correctamente a Google Sheets");
            Debug.Log("📨 Respuesta servidor: " + www.downloadHandler.text);

            // (opcional) aquí puedes activar UI en juego
            OnSuccess();
        }
        else
        {
            Debug.LogError("❌ Error al enviar datos");
            Debug.LogError("Error técnico: " + www.error);

            // (opcional) reintento o aviso UI
            OnFail(www.error);
        }
    }

    void OnSuccess()
    {
        // aquí puedes mostrar mensaje en pantalla si quieres
        Debug.Log("🎉 Registro guardado con éxito");
    }

    void OnFail(string error)
    {
        // aquí puedes mostrar UI de error o reintento
        Debug.LogWarning("⚠️ No se pudo enviar a Google Sheets: " + error);
    }

    [System.Serializable]
    public class Data
    {
        public string nombre;
        public string empleado;
        public int monedas;
        public float tiempo;

        public Data(string n, string e, int m, float t)
        {
            nombre = n;
            empleado = e;
            monedas = m;
            tiempo = t;
        }
    }
}
