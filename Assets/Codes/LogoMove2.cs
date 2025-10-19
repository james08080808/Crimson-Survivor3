using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class LogoMove2 : MonoBehaviour
{
    public RectTransform Loselogo;

    private void OnEnable()
    {
        Loselogo.DOShakePosition(
            duration: 0.6f,
            strength: new Vector3(3f, 2f, 0f),
            vibrato: 10,
            randomness: 90f
        ).SetUpdate(true);
    }
}
