using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;

public class VideoIntroController : MonoBehaviour
{
    [Header("Referencias (se autoasignan si están vacías)")]
    public VideoPlayer videoPlayer;       // Componente VideoPlayer
    public RawImage videoDisplay;         // Donde se mostrará el video
    public GameObject closeButton;        // (Opcional) botón de cerrar
    public string videoFileName = "intro.mp4"; // Nombre del archivo en StreamingAssets

    IEnumerator Start()
    {
        // ✅ Autoasignar referencias si faltan
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoDisplay == null)
            videoDisplay = FindAnyObjectByType<RawImage>();

        if (closeButton != null)
            closeButton.SetActive(false);

        // Si el video ya se mostró antes, eliminar este objeto
        if (VideoState.Instance != null && VideoState.Instance.videoYaMostrado)
        {
            Destroy(gameObject);
            yield break;
        }

        // Asegurar extensión .mp4
        string fileName = videoFileName.EndsWith(".mp4") ? videoFileName : videoFileName + ".mp4";

        // Ruta completa del video
        string path = System.IO.Path.Combine(Application.streamingAssetsPath, fileName);
        Debug.Log("🎬 Cargando video desde: " + path);

        // Configurar VideoPlayer
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = path;
        videoPlayer.playOnAwake = false;

        // Manejo de errores
        videoPlayer.errorReceived += (vp, msg) =>
        {
            Debug.LogError("❌ Error al reproducir el video: " + msg);
        };

        // Preparar video
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
            yield return null;

        // Mostrar textura
        if (videoDisplay != null)
        {
            videoDisplay.texture = videoPlayer.texture;
            videoDisplay.gameObject.SetActive(true);
        }

        // Reproducir
        videoPlayer.Play();
        Debug.Log("▶️ Reproduciendo video...");

        // Cerrar automáticamente al terminar
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("⏹️ Video terminado — cerrando automáticamente.");
        CloseVideo();
    }

    public void CloseVideo()
    {
        if (videoPlayer != null)
            videoPlayer.Stop();

        if (videoDisplay != null)
            videoDisplay.gameObject.SetActive(false);

        if (closeButton != null)
            closeButton.SetActive(false);

        // Guardar estado
        if (VideoState.Instance != null)
            VideoState.Instance.videoYaMostrado = true;

        // Destruir el objeto
        Destroy(gameObject);

        Debug.Log("✅ Video cerrado correctamente.");
    }
}
