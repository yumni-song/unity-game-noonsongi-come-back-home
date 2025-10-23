using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowSpawner : MonoBehaviour
{
    [Header("Prefab & Camera")]
    public GameObject CirclePrefab;

    [Header("Spawn Control")]
    public float spawnInterval = 0.000001f;   // 생성 간격(초). 값이 작을수록 많이 내림
    public float yOffset = 0.5f;    // 화면 위에서 얼마나 더 위에 만들지
    public float xMargin = 1.0f;    // 좌우 가장자리 바깥쪽 여유

    [Header("Variation")]
    public Vector2 fallSpeedRange = new Vector2(1.0f, 2.5f);  // 낙하 속도 랜덤 범위
    public Vector2 driftSpeedRange = new Vector2(0.6f, 1.5f);  // 흔들림 속도
    public Vector2 scaleRange = new Vector2(0.2f, 0.6f);  // 크기

    Camera cam;
    float timer;

    void Awake()
    {
        cam = Camera.main;
        if (!cam) Debug.LogWarning("Main Camera를 찾을 수 없습니다.");
    }

    void Update()
    {
        timer += Time.deltaTime;
        while (timer >= spawnInterval)
        {
            SpawnOne();
            timer -= spawnInterval;
        }
    }

    void SpawnOne()
    {
        if (!cam) cam = Camera.main;

        Vector3 camPos = cam.transform.position;
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        float x = Random.Range(camPos.x - halfW - xMargin, camPos.x + halfW + xMargin);
        float y = camPos.y + halfH + yOffset;

        GameObject go = Instantiate(CirclePrefab, new Vector3(x, y, 0f), Quaternion.identity);

        // 눈 개별 설정
        var flake = go.GetComponent<Circle>();
        if (!flake) flake = go.AddComponent<Circle>();
        flake.Init(
            Random.Range(fallSpeedRange.x, fallSpeedRange.y),
            Random.Range(driftSpeedRange.x, driftSpeedRange.y),
            Random.Range(scaleRange.x, scaleRange.y),
            cam
        );
    }
}
