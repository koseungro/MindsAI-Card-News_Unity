using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CharacterAnimator : MonoBehaviour
{
    [Header(">오디오종료여부")]
    public bool isEndAudio;
    public bool isAudioPlay = false;

    [Header(">현재 재생")]
    public int curNarIndex;               // 현재 재생할 클립 인덱스


    public Animator animator;             // 모션을 위한 애니메이터
    public AnimationClip[] animationClips;

    [Header(">오디오 플레이여부")]
    public AudioSource narration;         // 나레이션 오디오소스


    public AudioClip[] narrationClips;    // 나레이션 클립

    public GameObject face;
    [HideInInspector]
    public CharacterFaceController lipsync;
    private CharacterFaceController facialExpression;

    float curPlaybackTime;


    private void Update()
    {
        //오디오 플레이 여부 체크 
        if(narration)
        {
            if(narration.isPlaying)
            {
                isAudioPlay = true;
            }
            else
            {
                isAudioPlay = false;
            }
        }

    }


    public void Init()
    {
        animator = gameObject.GetComponentInChildren<Animator>();
        narration = gameObject.GetComponentInChildren<AudioSource>();
        lipsync = face.GetComponent<CharacterFaceController>();
        facialExpression = face.GetComponent<CharacterFaceController>();

        // 애니메이션 등록
        RuntimeAnimatorController runAnim = animator.runtimeAnimatorController;
        animationClips = runAnim.animationClips;

        curNarIndex = 0;
    }

    public void PlayNarration(out float PlaybackTime)
    {
        isEndAudio = false;

        // 나레이션 플레이 ........
        narration.clip = narrationClips[curNarIndex];
        narration.Play();
        lipsync.StartSync();

        PlaybackTime = narration.clip.length;
        curNarIndex++;
    }

    public void PlayNarration(int index, out float PlaybackTime)
    {
        isEndAudio = false;

        curNarIndex = index;
        narration.clip = narrationClips[curNarIndex];
        narration.Play();
        lipsync.StartSync();

        PlaybackTime = narration.clip.length;
        curNarIndex++;
    }

    public void StopNarration()
    {
        if (narration.clip != null)
            Debug.Log("<color=#ff00ff> StopNarration >> </color>" + narration.clip.name);

        isEndAudio = true;

        narration.Stop();
        narration.clip = null;
        lipsync.StopSync();
    }

    //IEnumerator KeepSyncRoutine()
    //{
    //    lipsync.StartSync();
    //    yield return new WaitForSeconds(narration.clip.length);
    //    lipsync.StopSync();
    //}

    public void PlayFacialExpression(string face, int weight, float time = 1f)
    {
        facialExpression.Face(face, weight, time);
    }
    public void PlayFacialExpression(FaceType face, int weight, float time = 1f)
    {
        facialExpression.Face(face, weight, time);
    }

    // Animations Events에서 신호
    public void FaceEvent(int index = 0)
    {
        if (index == 0)
            index = Random.Range(1, 8);
        //Debug.Log(" FaceEvent >> " + index);

        float delayTime = 0;
        switch (index)
        {
            case 1:
                PlayFacialExpression(FaceType.Sad, 90, 0.5f);
                delayTime = 1f;
                break;
            case 2:
                PlayFacialExpression(FaceType.Smile, 65, 0.3f);
                delayTime = 0.7f;
                break;
            case 3:
                PlayFacialExpression(FaceType.Eye_brow_Up, 100, 0.05f);
                delayTime = 0.1f;
                break;
            case 4:
                PlayFacialExpression(FaceType.Smile, 10, 0.2f);
                PlayFacialExpression(FaceType.Sad, 0, 0.2f);
                PlayFacialExpression(FaceType.Eye_brow_Down, 35, 0.1f);
                delayTime = 0.5f;
                break;
            case 5:
                PlayFacialExpression(FaceType.Smile, 30, 0.1f);
                PlayFacialExpression(FaceType.Sad, 50, 0.1f);
                PlayFacialExpression(FaceType.Eye_brow_Up, 80, 0.3f);
                delayTime = 0.5f;
                break;
            case 6:
                PlayFacialExpression(FaceType.Angry, 30, 0.2f);
                PlayFacialExpression(FaceType.Eye_brow_Down, 50, 0.2f);
                delayTime = 1f;
                break;
            case 7:
                PlayFacialExpression(FaceType.Smile, 80, 0.2f);
                PlayFacialExpression(FaceType.Angry, 30, 0.2f);
                PlayFacialExpression(FaceType.Sad, 40, 0.2f);
                delayTime = 0.5f;
                break;
        }

        StartCoroutine(WaitForSeconds(delayTime));
    }
    IEnumerator WaitForSeconds(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        facialExpression.ResetFace(0.3f);
    }

}

public enum FaceType
{
    Angry = 1, Sad = 2, Smile = 3,
    Eye_brow_Up = 4, Eye_brow_Down = 5
}