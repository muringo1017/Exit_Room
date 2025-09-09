using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameClear : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // 플레이어와 충돌한 경우
        {
            Debug.Log("게임 클리어!");
            // 추가적으로 게임 종료 로직, UI 띄우기 등도 여기에 작성 가능
            SceneManager.LoadScene("GameClear");
        }
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            SceneManager.LoadScene("Game2");
        }
    }
}

