using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle : MonoBehaviour
{
    float fallSpeed;    // 아래로 떨어지는 속도
    float driftSpeed;   // 좌우로 흔들리는 속도
    float rotSpeed;     // 회전 속도
    float amplitude;    // 흔들림 크기
    Camera cam;
    float t;

    // Spawner에서 호출
    public void Init(float fall, float drift, float scale, Camera c)
    {
        fallSpeed = fall;
        driftSpeed = drift;
        rotSpeed = Random.Range(-60f, 60f);
        amplitude = Random.Range(0.2f, 1.0f);
        cam = c;

        transform.localScale = Vector3.one * scale;
        t = Random.value * 10f; // 각 눈마다 위상 다르게
    }

    void Update()
    {
        t += Time.deltaTime;

        // 좌우 흔들림 + 낙하
        float dx = Mathf.Sin(t * driftSpeed) * amplitude * Time.deltaTime;
        transform.position += new Vector3(dx, -fallSpeed * Time.deltaTime, 0f);

        // 살짝 회전
        transform.Rotate(0, 0, rotSpeed * Time.deltaTime);

        // 화면 아래로 벗어나면 제거
        if (cam)
        {
            float bottom = cam.transform.position.y - cam.orthographicSize - 1f;
            if (transform.position.y < bottom)
            {
                Destroy(gameObject);
            }
        }
    }
}
