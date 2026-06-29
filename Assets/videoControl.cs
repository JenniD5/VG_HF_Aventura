using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoIntroControl : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject closeButton;
    public RawImage videoDisplay;

    void Start()
    {
        // Si el video ya se mostró antes, eliminar este objeto de inmediato
        if (VideoState.Instance.videoYaMostrado)
        {
            Destroy(gameObject);
            return;
        }

        // Ocultar el botón al inicio
        closeButton.SetActive(false);

        // Reproducir el video
        videoPlayer.Play();

        // Cuando termine el video, mostrar el botón
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        closeButton.SetActive(true);
    }

    public void CloseVideo()
    {
        // Detener video y ocultar pantalla
        videoPlayer.Stop();
        videoDisplay.gameObject.SetActive(false);

        // Ocultar y destruir el botón
        closeButton.SetActive(false);
        Destroy(closeButton);

        // ✅ Marcar que ya se mostró
        VideoState.Instance.videoYaMostrado = true;

        // Destruir el objeto del video
        Destroy(gameObject);
    }
}
