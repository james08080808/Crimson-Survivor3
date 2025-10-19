using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HelpText : MonoBehaviour
{
    public Text text; // 연결할 텍스트
    public Color originalColor = Color.black; // 원래 색
    public float duration = 0.5f; // 한 번 색 변환 시간

    void Start()
    {
        // 텍스트 색상 초기화
        text.color = originalColor;

        // 무한 반복: 원래색 → 흰색 → 원래색
        text.DOColor(Color.white, duration)
            .SetLoops(-1, LoopType.Yoyo) // Yoyo = 돌아오는 모션
            .SetEase(Ease.Linear);       // 일정 속도
    }
}
