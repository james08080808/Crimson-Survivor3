
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class LogoMove1 : MonoBehaviour
{
    private void OnEnable()
    {
        // 처음 크기를 0.5로 설정
        transform.localScale = Vector3.one * 0.1f;

        // 0.5 → 1.2 → 1 순서대로 애니메이션 실행
        transform.DOScale(1.7f, 0.7f)
                 .SetEase(Ease.OutQuad)
                 .SetUpdate(true) // 일시정지 상태에서도 실행됨
                 .OnComplete(() =>
                    transform.DOScale(1.5f, 0.5f)
                             .SetEase(Ease.InOutQuad)
                             .SetUpdate(true));
    }
}

