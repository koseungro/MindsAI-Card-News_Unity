using MEC;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;


public enum AnimatorType
{
    empty,
    sayHi,
    talking,
    idle,
    showScreen,
    inputMotion
}
public enum ClipType
{
    lookAtScreen,
    lookAtFront,
    talking,
    idle,
    lookOthers,
    None
}

public class CharacterPlayMotion : MonoBehaviour
{
    public CharacterAnimator Dr;

    public AnimationClip[] aniClipsLookAtScreen;
    public AnimationClip[] aniClipsLookAtFront;
    public AnimationClip[] aniClipsTalking;
    public AnimationClip[] aniClipsIdle;
    public AnimationClip[] aniClipsLookOthers;

    private CoroutineHandle run;
    private bool activeActor;



    AnimationClip[] GetClip(ClipType type)
    {
        AnimationClip[] curClips = null;

        switch (type)
        {
            case ClipType.lookAtScreen:
                curClips = aniClipsLookAtScreen; break;
            case ClipType.lookAtFront:
                curClips = aniClipsLookAtFront; break;
            case ClipType.talking:
                curClips = aniClipsTalking; break;
            case ClipType.idle:
                curClips = aniClipsIdle; break;
            case ClipType.lookOthers:
                curClips = aniClipsLookOthers; break;
        }

        return curClips;
    }

    IEnumerator<float> SetAnimatorPlay(AnimationClip[] clips)
    {
        activeActor = true;
        yield return Timing.WaitForOneFrame;

        while (activeActor)
        {
            int randomNumber = Random.Range(0, clips.Length);
            string motion = clips[randomNumber].name;
            float PlaybackTimeMotion = clips[randomNumber].length;
            //Debug.Log("         animationClips >> " + randomNumber + " : " + motion + " : " + PlaybackTimeMotion);

            Dr.animator.CrossFade(motion, 0.25f);
            //Debug.Log(activeActor + " <color=#ff0000>motion >> </color> " + motion + " // " + PlaybackTimeMotion);

            while (activeActor && 0.01f < PlaybackTimeMotion)
            {
                PlaybackTimeMotion -= Time.deltaTime;
                //Debug.Log(motion + "  // " + PlaybackTimeMotion);

                yield return Timing.WaitForOneFrame;
            }
        }
        yield return Timing.WaitForOneFrame;
    }

    IEnumerator SayHi(ClipType type)
    {
        activeActor = false;
        AnimationClip[] clips = GetClip(type);
        if (type == ClipType.None)
            clips = aniClipsTalking;

        Timing.KillCoroutines(run);
        yield return Timing.WaitForOneFrame;

        Dr.animator.CrossFade("talking_hello", 0.1f);
        yield return new WaitForSeconds(Dr.animator.GetCurrentAnimatorStateInfo(0).length);

        run = Timing.RunCoroutine(SetAnimatorPlay(clips));
        yield return Timing.WaitUntilDone(run);
    }
    IEnumerator SetStateIdle()
    {
        activeActor = false;
        AnimationClip[] clips = aniClipsIdle;

        Timing.KillCoroutines(run);
        yield return Timing.WaitForOneFrame;

        run = Timing.RunCoroutine(SetAnimatorPlay(clips));
        yield return Timing.WaitUntilDone(run);
    }
    IEnumerator SetStateTalking(ClipType type)
    {
        activeActor = false;
        AnimationClip[] clips = GetClip(type);
        if (type == ClipType.None)
            clips = aniClipsTalking;

        Timing.KillCoroutines(run);
        yield return Timing.WaitForOneFrame;

        run = Timing.RunCoroutine(SetAnimatorPlay(clips));
        yield return Timing.WaitUntilDone(run);
    }
    IEnumerator SetInputMotion(string motion, ClipType type, bool useRandom = true)
    {
        activeActor = false;
        AnimationClip[] clips = GetClip(type);
        if (type == ClipType.None)
            clips = aniClipsIdle;

        Timing.KillCoroutines(run);
        yield return Timing.WaitForOneFrame;

        Dr.animator.CrossFade(motion, 0.2f);
        yield return new WaitForSeconds(Dr.animator.GetCurrentAnimatorStateInfo(0).length);

        if (useRandom)
        {
            run = Timing.RunCoroutine(SetAnimatorPlay(clips));

            yield return Timing.WaitUntilDone(run);
        }
    }
    IEnumerator SetStateShowScreen(bool speed)
    {
        if (speed)
        {
            activeActor = false;

            Timing.KillCoroutines(run);
            yield return Timing.WaitForOneFrame;

            Dr.animator.CrossFade("screen_talking_idle_Breath", 0.1f);
            Dr.animator.SetBool("isIdle", true);
        }
        else
        {
            if (Dr.animator.GetCurrentAnimatorStateInfo(0).IsName("screen_talking_breath_idle"))
            {
                Dr.animator.SetBool("isIdle", false);
                yield return new WaitForSeconds(Dr.animator.GetCurrentAnimatorStateInfo(0).length);

                Timing.KillCoroutines(run);
                yield return Timing.WaitForOneFrame;

                run = Timing.RunCoroutine(SetAnimatorPlay(aniClipsTalking));
                yield return Timing.WaitUntilDone(run);
            }
        }
    }

    AnimatorType curAni = AnimatorType.empty;
    public void Play(AnimatorType type, ClipType clip = ClipType.None, string motion = "", bool useRandom = true)
    {
        if (curAni == type || curAni == AnimatorType.showScreen)
            return;

        curAni = type;

        switch (type)
        {
            case AnimatorType.sayHi:
                StartCoroutine(SayHi(clip)); break;

            case AnimatorType.idle:
                StartCoroutine(SetStateIdle()); break;

            case AnimatorType.talking:
                StartCoroutine(SetStateTalking(clip)); break;

            case AnimatorType.inputMotion:
                StartCoroutine(SetInputMotion(motion, clip, useRandom)); break;
        }
    }
    public void Play(AnimatorType type, bool speed)
    {
        if (type == AnimatorType.showScreen)
            StartCoroutine(SetStateShowScreen(speed));
    }


    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            StartCoroutine(SayHi(ClipType.lookAtScreen));
            Debug.Log("isIdle         SayHi");
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            StartCoroutine(SetStateTalking(ClipType.talking));
            Debug.Log("isIdle         Talking");
        }

        if (activeActor)
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                StartCoroutine(SetStateIdle());
                Debug.Log(activeActor + "         Idle");
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                StartCoroutine(SetStateIdle());
                Debug.Log(activeActor + "         Idle");
            }
        }

    }


}

/*
float PlaybackTimeMotion;
string CurrentAnimatorName;

void Init()
{
    Dr = GameObject.Find("Counselor").GetComponent<CharacterAnimator>();

    aniClipsTalking = new AnimationClip[8];
    aniClipsIdle = new AnimationClip[3];

    for (int i = 0; i < aniClipsTalking.Length; i++)
    {
        if (aniClipsTalking[i] == null)
        {
            Debug.LogError("aniClipsTalking == null");
            SetAnimationClips();
            return;
        }
    }
    for (int i = 0; i < aniClipsIdle.Length; i++)
    {
        if (aniClipsIdle[i] == null)
        {
            Debug.LogError("aniClipsIdle == null");
            SetAnimationClips();
            return;
        }
    }
}

void SetAnimationClips()
{
    aniClipsTalking = new AnimationClip[8];
    aniClipsIdle = new AnimationClip[3];
    int countIdle = 0;
    int countTalk = 0;

    for (int i = 0; i < Dr.animationClips.Length; i++)
    {
        if (Dr.animationClips[i].name.Contains("breath"))
        {
            aniClipsIdle[countIdle] = Dr.animationClips[i];
            countIdle++;
        }
        else if (Dr.animationClips[i].name.Contains("idle"))
        {
            aniClipsTalking[countTalk] = Dr.animationClips[i];
            countTalk++;
        }
    }
}
void GetAnimationClip(string aniName)
{
    foreach (AnimationClip clip in Dr.animationClips)
    {
        // 주의 : Animator State & State Motion 이름 같아야!!
        if (clip.name.Contains(aniName))
        {
            CurrentAnimatorName = clip.name;
            PlaybackTimeMotion = clip.length;
        }
    }
}

bool EndAnimationDone(string aniName)
{
    GetAnimationClip(aniName);

    return Dr.animator.GetCurrentAnimatorStateInfo(0).IsName(CurrentAnimatorName) &&
         Dr.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
}
*/
