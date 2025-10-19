using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 원본 해상도
        int targetWidth = 1280;
        int targetHeight = 800;

        // 비율 줄이기
        float scale = 0.6f;
        int scaledWidth = Mathf.RoundToInt(targetWidth * scale);
        int scaledHeight = Mathf.RoundToInt(targetHeight * scale);

        // 창 크기 설정
        Screen.SetResolution(scaledWidth, scaledHeight, false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
