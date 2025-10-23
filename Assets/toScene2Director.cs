using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameScene2Director : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "GameScene2";
    private bool isLoading = false; // 중복 로드 방지

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 플레이어만 통과하도록 태그 체크
        if (!isLoading && other.CompareTag("Player"))
        {
            isLoading = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}

