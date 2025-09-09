using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InHTGScene : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void BacktoTitle()
    {
        SceneManager.LoadScene("Login");
    }

    public void GameStart()
    {
        SceneManager.LoadScene("Game");
    }
}
