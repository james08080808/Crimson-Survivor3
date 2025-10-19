using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainBgmManager : MonoBehaviour
{
    public AudioClip bgmClip; // 인스펙터에서 오디오 클립 연결
    private AudioSource bgmPlayer;
    [Range(0f, 1f)]
    public float bgmVolume = 1f;   // 볼륨 조절 변수


    void Start()
    {
        // AudioSource 생성
        bgmPlayer = gameObject.AddComponent<AudioSource>();
        bgmPlayer.clip = bgmClip;
        bgmPlayer.loop = true; // 반복 재생
        bgmPlayer.volume = bgmVolume;   // 볼륨 적용
        bgmPlayer.Play();       // 게임 시작과 동시에 재생
    }

    // 버튼에 연결할 함수
    public void OnGameStart()
    {
        if (bgmPlayer != null && bgmPlayer.isPlaying)
            bgmPlayer.Stop();  // 버튼 클릭 시 BGM 멈춤
    }
}
