using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour
{
    public GameObject LoadScreen;
    public Slider Fill;
    public Text carga;

    public void LoadScene(int sceneId)
    {
        StartCoroutine(LoadSceneAsync(sceneId));
    }

    IEnumerator LoadSceneAsync(int sceneId)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        LoadScreen.SetActive(true);
        while (!operation.isDone) // Cambiado a !operation.isDone
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            Fill.value = progressValue;
            carga.text = (progressValue*100).ToString()+"%";
            yield return null;
        }
    }
}