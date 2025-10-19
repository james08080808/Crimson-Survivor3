using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LogoMove : MonoBehaviour
{
    public RectTransform logo;

    // Start is called before the first frame update
    void Start()
    {
        // 로고가 1.2배 커졌다가 원래 크기로 돌아오는 연출
        logo.DOScale(1.7f, 1.9f)   // 0.5초 동안 1.2배로
            .SetLoops(-1, LoopType.Yoyo)  // 반복, Yoyo로 왔다갔다
            .SetEase(Ease.InOutSine);     // 부드럽게
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
