using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ScriptUILogo : MonoBehaviour
{
    public string escenaSiguiente = "Menu";
    public RawImage rawImageVideo;
    public float duracionFade = 1.5f;

    private VideoPlayer videoPlayer;
    private bool yaSaltado = false;

    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer.loopPointReached += AlTerminarVideo;
    }

    void Update()
    {
        if (!yaSaltado && Input.GetKeyDown(KeyCode.Return))
        {
            yaSaltado = true;
            videoPlayer.Stop(); // Detiene el video actual
            StartCoroutine(FadeOutYcambiarEscena());
        }
    }

    void AlTerminarVideo(VideoPlayer vp)
    {
        if (!yaSaltado)
        {
            yaSaltado = true;
            StartCoroutine(FadeOutYcambiarEscena());
        }
    }

    IEnumerator FadeOutYcambiarEscena()
    {
        float tiempo = 0;
        Color colorInicial = rawImageVideo.color;

        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, tiempo / duracionFade);
            rawImageVideo.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alpha);
            yield return null;
        }

        SceneManager.LoadScene(escenaSiguiente);
    }
}
