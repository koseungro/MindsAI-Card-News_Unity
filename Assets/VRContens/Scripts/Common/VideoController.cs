using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    private VideoPlayer m_videoPlayer;
    private AudioSource m_audioSource;
    private GameObject blank;

    [Tooltip("직접 등록해 주세요.")]
    public VideoClip[] videoToPlay;
    public RenderTexture renderTexture;
    //public Slider slider;


    public void Init(float volume, int videoIndex)
    {
        m_videoPlayer = gameObject.AddComponent<VideoPlayer>();     //transform.GetComponent<VideoPlayer>();
        blank = FindGetComponent.FindChild(m_videoPlayer.gameObject, "Image");  //blank.SetActive(false);에서 찾을수 있도록
        blank.SetActive(true);

        IOnEnable();

        LoadVideoClip(volume, videoIndex);
    }

    private bool isDone;
    private bool isPause;
    public bool isVideoPaused;   // 외부에서 멈춤 상태인지 한번 더 체크위함

    public bool IsPlaying { get { return m_videoPlayer.isPlaying; } }
    public bool IsPause { get { return isPause; } }
    public bool IsLooping { get { return m_videoPlayer.isLooping; } }
    public bool IsPrepared { get { return m_videoPlayer.isPrepared; } }
    public bool IsDone { get { return isDone; } }
    public float CurTime { get { return (float)m_videoPlayer.time; } }
    public ulong FullTime { get { return (ulong)(m_videoPlayer.frameCount / m_videoPlayer.frameRate); } }
    public float NTime { get { return (CurTime / FullTime) * 100; } }
    public float Volume
    {
        get { return m_videoPlayer.GetTargetAudioSource(0).volume; }
        set { m_videoPlayer.GetTargetAudioSource(0).volume = value; }
    }
    void IOnEnable()
    {
        m_videoPlayer.errorReceived += ErrorReceived;       // 에러 발생시 호출
        m_videoPlayer.frameReady += FrameReady;             // 새 프레임이 준비되면 호출
        m_videoPlayer.sendFrameReadyEvents = false;         // frameReady 이벤트를 사용 가능하게 합니다.
        m_videoPlayer.loopPointReached += LoopPointReached; // 플레이가 완료되면(루프 포인트에 도달하면) 호출
        m_videoPlayer.prepareCompleted += PrepareCompleted; // 로딩이 완료되면 호출
        m_videoPlayer.seekCompleted += SeekCompleted;       // 검색 작업이 완료되면 호출
        m_videoPlayer.started += Started;                   // 플레이를 시작하면 호출
    }
    void IOnDisable()
    {
        m_videoPlayer.errorReceived -= ErrorReceived;
        m_videoPlayer.frameReady -= FrameReady;
        m_videoPlayer.loopPointReached -= LoopPointReached;
        m_videoPlayer.prepareCompleted -= PrepareCompleted;
        m_videoPlayer.seekCompleted -= SeekCompleted;
        m_videoPlayer.started -= Started;
    }

    #region 이벤트호출
    void ErrorReceived(VideoPlayer v, string msg)
    {
        Debug.LogError("ErrorReceived >> " + msg);
    }
    void FrameReady(VideoPlayer v, long frame)
    {
        Debug.Log("FrameReady >> 새 프레임이 준비되면 호출 :: " + frame);
    }
    void LoopPointReached(VideoPlayer v)
    {
        isDone = true;
    }
    void PrepareCompleted(VideoPlayer v)
    {
        isDone = false;
        //Debug.Log("         PrepareCompleted 로딩완료 :: " + IsPrepared);
    }
    void SeekCompleted(VideoPlayer v)
    {
        isDone = false;
        //Debug.Log("         SeekCompleted 검색완료 :: " + IsPrepared);
    }
    void Started(VideoPlayer v)
    {

    }
    #endregion

    #region LoadVideo
    public void Destroy()
    {
        Destroy(m_videoPlayer);
        Destroy(m_audioSource);

        renderTexture.DiscardContents();
        renderTexture = null;
        GetComponent<RawImage>().texture = null;

        m_videoPlayer.playbackSpeed = 1;

        ResetBlank();

        Debug.Log("         VideoPlayer Destroy!!");
    }
    void LoadVideoURL(string folder, string name, float volume)
    {
        SetVideoPlayer(volume);
        LoadRenderTexture();

        m_videoPlayer.source = VideoSource.Url;
        string temp = Application.dataPath + folder + name; /*.mp4, .avi, .mov*/
        if (m_videoPlayer.url == temp) return;

        m_videoPlayer.url = temp;
        m_videoPlayer.Prepare();    // 재생 엔진 사전 준비를 시작합니다.
    }
    void LoadVideoClip(float volume, int index)
    {
        SetVideoPlayer(volume);
        LoadRenderTexture();

        m_videoPlayer.source = VideoSource.VideoClip;
        m_videoPlayer.clip = videoToPlay[index];

        m_videoPlayer.Prepare();    // 재생 엔진 사전 준비를 시작합니다.
    }
    void LoadRenderTexture()
    {
        m_videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        m_videoPlayer.aspectRatio = VideoAspectRatio.FitInside;

        renderTexture = new RenderTexture(1920, 1080, 16, RenderTextureFormat.ARGB32);
        renderTexture.Create();
        renderTexture.name = "newRenderTexture";
        m_videoPlayer.targetTexture = renderTexture;
        GetComponent<RawImage>().texture = renderTexture;
    }
    void SetVideoPlayer(float value)
    {
        m_audioSource = gameObject.AddComponent<AudioSource>();
        m_audioSource.volume = value;

        m_audioSource.playOnAwake = false;
        m_videoPlayer.playOnAwake = false;
        m_videoPlayer.waitForFirstFrame = true;

        m_videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        m_videoPlayer.EnableAudioTrack(0, true);
        m_videoPlayer.SetTargetAudioSource(0, m_audioSource);
    }
    #endregion

    public void PlayVideo()
    {
        if (!IsPrepared) return;

        m_videoPlayer.playOnAwake = true;
        m_videoPlayer.Play();
        isPause = false;
        isVideoPaused = false;
    }
    public void PauseVideo()
    {
        if (!IsPrepared) return;
        m_videoPlayer.Pause();
        isPause = true;
    }
    public void StopVideo()
    {
        if (!IsPrepared) return;
        m_videoPlayer.Stop();
        isPause = false;
    }
    public void RestartVideo()
    {
        if (!IsPrepared) return;
        PauseVideo();
        Seek(0);
    }
    public void LoopVideo(bool toggle)
    {
        if (!IsPrepared) return;
        m_videoPlayer.isLooping = toggle;
    }
    public void Seek(float nTime)
    {
        if (!m_videoPlayer.canSetTime) return;
        if (!IsPrepared) return;

        nTime = Mathf.Clamp(nTime, 0, 1);
        m_videoPlayer.time = nTime * FullTime;
    }


    // 재생속도 조절
    public void IncrementPlaybackSpeed()
    {
        if (!m_videoPlayer.canSetPlaybackSpeed) return;

        m_videoPlayer.playbackSpeed += 1;
        m_videoPlayer.playbackSpeed = Mathf.Clamp(m_videoPlayer.playbackSpeed, 0, 10);
    }
    public void DecrementPlaybackSpeed()
    {
        if (!m_videoPlayer.canSetPlaybackSpeed) return;

        m_videoPlayer.playbackSpeed -= 1;
        m_videoPlayer.playbackSpeed = Mathf.Clamp(m_videoPlayer.playbackSpeed, 0, 10);
    }

    #region Blank
    public IEnumerator ShowVideoRoutine(float time)
    {
        while (!IsPrepared)
            yield return null;

        m_videoPlayer.time = time;
        PauseVideo();
        yield return new WaitForSeconds(0.1f);

        yield return StartCoroutine(ChangeSizeDelta(blank, 10));
        blank.SetActive(false);

        isVideoPaused = true;
        //Debug.Log("isPrepared :: " + m_videoPlayer.isPrepared + " || canSetTime :: " + m_videoPlayer.canSetTime + " / " + time);
    }
    IEnumerator ChangeSizeDelta(GameObject target, float speed)
    {
        RectTransform rect = target.GetComponent<RectTransform>();

        Vector2 oriSize = rect.sizeDelta;
        Vector2 newSize = new Vector2(-920, -1080);

        float time = 0;

        while (time < 0.5)
        {
            time += Time.deltaTime;

            rect.sizeDelta = Vector2.Lerp(oriSize, newSize, speed * time);
            yield return new WaitForEndOfFrame();
        }
    }
    void ResetBlank()
    {
        blank.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
        blank.SetActive(true);
    }
    #endregion

    //특정시간까지 플레이
    public IEnumerator CallbackTimeRoutine(float time)
    {
        while (NTime < time)
            yield return null;
        yield return new WaitForSeconds(0.1f);
        Debug.Log("     Callback StopTime!! :: " + NTime);

        isVideoPaused = true;
    }


    void Update()
    {
#if Oculus || UNITY_EDITOR
        if (Input.GetKey(KeyCode.RightShift) && Input.GetKeyUp(KeyCode.P) && IsPlaying)
        {
            if (m_videoPlayer.playbackSpeed < 5)
                m_videoPlayer.playbackSpeed++;
            else
                m_videoPlayer.playbackSpeed = 1;
            return;
            //Debug.Log(m_videoPlayer.name + " / " + m_videoPlayer.isPlaying + " / " + m_videoPlayer.isPrepared);
        }
#endif
        //if (!IsPrepared) return;
        //slider.value = (float)NTime;
    }
}

//IEnumerator PlayVideo(float value)
//{
//    m_videoPlayer = gameObject.AddComponent<VideoPlayer>();
//    m_audioSource = gameObject.AddComponent<AudioSource>();
//    m_audioSource.volume = value;

//    m_videoPlayer.playOnAwake = false;
//    m_audioSource.playOnAwake = false;
//    m_audioSource.Pause();

//    m_videoPlayer.source = VideoSource.VideoClip;
//    m_videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;

//    m_videoPlayer.EnableAudioTrack(0, true);
//    m_videoPlayer.SetTargetAudioSource(0, m_audioSource);

//    m_videoPlayer.clip = videoToPlay;
//    m_videoPlayer.Prepare();

//    while (!m_videoPlayer.isPrepared)
//    {
//        Debug.Log("Preparing Video");
//        yield return new WaitForSeconds(1);
//        break;
//    }
//    Debug.Log("Done Preparing Video");

//    m_videoPlayer.renderMode = VideoRenderMode.RenderTexture;
//    m_videoPlayer.aspectRatio = VideoAspectRatio.FitInside;

//    m_videoPlayer.targetTexture = renderTexture;
//    GetComponent<RawImage>().texture = renderTexture;
//}