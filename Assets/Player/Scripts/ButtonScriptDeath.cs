using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;


public class ButtonScriptDeath : MonoBehaviour
{
    public void ButtonReset()
    {
        SceneManager.LoadScene(SceneManager.GetSceneAt(0).name);
    }
}