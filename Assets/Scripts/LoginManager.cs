/*using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public InputField usernameInput;
    public InputField passwordInput;
    public Text statusText;

    public void Login()
    {
        StartCoroutine(LoginCoroutine());
    }

    IEnumerator LoginCoroutine()
    {
        WWWForm form = new WWWForm();
        form.AddField("username", usernameInput.text);
        form.AddField("password", passwordInput.text);

        UnityWebRequest www = UnityWebRequest.Post("http://localhost/login.php", form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            statusText.text = "Error de conexión: " + www.error;
        }
        else
        {
            string response = www.downloadHandler.text;
            if (response == "success")
            {
                statusText.text = "Login exitoso";

                // GUARDAR NOMBRE DE USUARIO ACTIVO
                SessionData.currentUsername = usernameInput.text;

                // CARGAR ESCENA DEL JUEGO
                SceneManager.LoadScene("Level");
            }
            else if (response == "failure")
            {
                statusText.text = "Usuario o contraseña incorrectos";
            }
            else
            {
                statusText.text = "Error inesperado: " + response;
            }
        }
    }
}*/

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public InputField usernameInput;
    public InputField passwordInput;
    public Text statusText;

    // Usuario y contraseña fijos
    private string fixedUsername = "admin";
    private string fixedPassword = "1234";

    public void Login()
    {
        // Validar directamente sin conexión
        if (usernameInput.text == fixedUsername && passwordInput.text == fixedPassword)
        {
            statusText.text = "Login exitoso";

            // Guardar nombre de usuario activo
            SessionData.currentUsername = usernameInput.text;

            // Cargar escena del juego
            SceneManager.LoadScene("Level");
        }
        else
        {
            statusText.text = "Usuario o contraseña incorrectos";
        }
    }
}

