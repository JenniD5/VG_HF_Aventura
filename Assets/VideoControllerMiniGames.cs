using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class VideoControllerMiniGames : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string videoFileName = "quiz.mp4";

    private bool videoIniciado = false;

    IEnumerator Start()
    {
        // Autoasignar VideoPlayer
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        // Esperar VideoState
        while (VideoState.Instance == null)
            yield return null;

        // Si ya se mostró el video, salir
        if (VideoState.Instance.videoYaMostrado)
        {
            Destroy(gameObject);
            yield break;
        }

        // Obtener cámara
        Camera cam = Camera.main ?? FindObjectOfType<Camera>();
        if (cam == null)
        {
            Debug.LogError("❌ No se encontró cámara.");
            yield break;
        }

        // Asegurar cámara 2D
        cam.orthographic = true;

        // Ruta del video
        string fileName = videoFileName.EndsWith(".mp4")
            ? videoFileName
            : videoFileName + ".mp4";

        string path = System.IO.Path.Combine(Application.streamingAssetsPath, fileName);

        // Configuración del VideoPlayer (SIN materiales)
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = path;
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;

        // 🔥 RENDER DIRECTO A CÁMARA
        videoPlayer.renderMode = VideoRenderMode.CameraNearPlane;
        videoPlayer.targetCamera = cam;

        // 🔥 ESTA ES LA ÚNICA LÍNEA CLAVE PARA PANTALLA COMPLETA
        videoPlayer.aspectRatio = VideoAspectRatio.Stretch;

        videoPlayer.errorReceived += (vp, msg) =>
        {
            Debug.LogError("❌ Error de video: " + msg);
        };

        // Preparar video
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
            yield return null;

        // Reproducir
        videoPlayer.Play();
        videoIniciado = true;

        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        if (!videoIniciado) return;

        videoPlayer.Stop();

        if (VideoState.Instance != null)
            VideoState.Instance.videoYaMostrado = true;

        Destroy(gameObject);
    }
}

