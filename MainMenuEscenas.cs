using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuEscenas : MonoBehaviour
{
    public void LoadSceneGame()
    {
        TransitionManager.Instance.LoadScene(TransitionManager.SCENE_NAME_GAME);
    }
    public void LoadMenuScene()
    {
        TransitionManager.Instance.LoadScene(TransitionManager.SCENE_NAME_MAIN_MENU);
    }
}
