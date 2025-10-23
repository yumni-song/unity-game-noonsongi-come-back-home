using UnityEngine;
using UnityEngine.SceneManagement; // 씬 불러올 때 필요

public class RestartGame : MonoBehaviour
{
    public void Restart()
    {
        // 전체 오브젝트와 상태를 초기화하며 GameScene1부터 다시 시작
        SceneManager.LoadScene("GameScene1", LoadSceneMode.Single);
        Time.timeScale = 1f; // 혹시 일시정지 상태면 해제
    }
}

