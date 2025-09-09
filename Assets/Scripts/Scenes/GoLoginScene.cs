using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoLoginScene : MonoBehaviour
{
  

    void Update()
    {
        if(Input.anyKey)
            SceneManager.LoadScene("Login");
    }
}
