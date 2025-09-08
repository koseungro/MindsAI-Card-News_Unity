using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
#endif
using System.Threading;
using System.Threading.Tasks;
using PimDeWitte.UnityMainThreadDispatcher;


namespace MindsAI
{
    public class CardNewA : ContentsManager
    {
        public enum State
        {
            Idle,
            Start,
            Talk, // 상담자가 직접 설명
            OtherVoice, // 타인 목소리 등장
            End, // 마무리 멘트
        }

        RecorderController m_RecorderController;

        private static CardNewA _instance;
        public static CardNewA Instance
        {
            get
            {
                if (_instance == null)
                    _instance = FindFirstObjectByType<CardNewA>();

                return _instance;
            }
        }

        int cardNum = 0;
        public State _curState = State.Idle;

        private bool _runnigCardNews = false;


        public override void Start()
        {
            StartContents();
        }

        private void Update()
        {
            _audioTime = _audioSource.time;

            if (Input.GetKeyDown(KeyCode.Space))
                SkipCard();

        }


        public void StartContents()
        {
            StartCoroutine(StartCardNews());

        }

        float _audioTime = 0;

        /// <summary>
        /// 카드 뉴스 시작
        /// </summary>
        private IEnumerator StartCardNews()
        {
            if (_audioSource == null || _ppt == null)
                yield return null;

            Debug.Log("<color=yellow>카드 뉴스 시작</color>");

            _runnigCardNews = true;

            yield return new WaitForSeconds(1f);

            LoadAudioClip("CardNews");
            _counselor.lipsync.StartSync();
            StartCoroutine(SetFirstPPT());

            while (_audioTime < _audioSource.clip.length) // 본격 CardNews 콘텐츠 Audio 시작
            {
                yield return new WaitUntil(() => _isFading == false);

                CardSet curCardSet = _cardSetList.Find(x => x.cardNum == cardNum);
                if (cardNum != 0)
                {
                    Debug.Log($"Card Num : <color=cyan>[{cardNum}/{_cardSetList.Count - 1}]</color>");

                    SetSprite(curCardSet.image);
                    StartCoroutine(FadeRoutine(0, 1, 1.5f, curCardSet)); // 카드 Image 보여줌
                }

                if (_cardData.cardNewsData.cardSwitchTimeList[cardNum].useStopLipSync == false) // LipSync 정지 미사용
                {
                    if (_counselor.lipsync.active == false)
                        _counselor.lipsync.StartSync();
                    SetAnimation(State.Talk);
                    if (cardNum != _cardSetList.Count - 1)
                        yield return new WaitUntil(() => _audioTime > _cardData.cardNewsData.cardSwitchTimeList[cardNum + 1].switchIntTime);
                }
                else // LipSync 정지 사용
                {
                    List<CardData.StopLipSyncTimeData> switchTimeDataList = _cardData.cardNewsData.cardSwitchTimeList[cardNum].stopLipSyncTimeDataList;
                    for (int i = 0; i < switchTimeDataList.Count; i++)
                    {
                        yield return new WaitUntil(() => _audioTime > switchTimeDataList[i].stopIntTime);
                        _counselor.lipsync.StopSync();
                        SetAnimation(State.OtherVoice);
                        Debug.Log($"<color=cyan>LipSync {switchTimeDataList[i].endIntTime}초 정지</color>");

                        yield return new WaitForSeconds(switchTimeDataList[i].endIntTime);
                        _counselor.lipsync.StartSync();
                        SetAnimation(State.Talk);
                        Debug.Log($"<color=cyan>LipSync 재개</color>");

                    }
                    if (cardNum != _cardSetList.Count - 1)
                        yield return new WaitUntil(() => _audioTime > _cardData.cardNewsData.cardSwitchTimeList[cardNum + 1].switchIntTime);
                }

                if (cardNum + 1 <= _cardSetList.Count - 1)
                {
                    Debug.Log($"카드 교체 Num : <color=yellow>[{cardNum}] -> [{cardNum + 1}]</color>, 카드 교체 시간 : <color=yellow>[{_cardData.cardNewsData.cardSwitchTimeList[cardNum + 1].switchTime}]초</color>");
                    StartCoroutine(FadeRoutine(1, 0, 1.5f, curCardSet)); // 카드 Image 사라짐
                    cardNum++;
                }
                else // 마지막 카드
                {
                    Debug.Log("<color=yellow>마지막 카드 대기</color>");
                    SetAnimation(State.Talk);
                    yield return new WaitUntil(() => _audioSource.isPlaying == false); // audio 끝날 때까지 대기
                    break;
                }
            }

            yield return new WaitForSeconds(0.5f);

            SetAnimation(State.End);
            LoadAudioClip("End");

            yield return new WaitUntil(() => !_audioSource.isPlaying);
            yield return new WaitForSeconds(1f);

            SetAnimation(State.Idle);
            _counselor.lipsync.StopSync();

            _runnigCardNews = false;

            Debug.Log("<color=yellow>카드 뉴스 끝</color>");

            if (_recorder.recorderOn)
            {
                yield return new WaitForSeconds(0.5f);
                Debug.Log("<color=yellow>영상 저장 끝</color>");
                _recorder.m_RecorderController.StopRecording();
            }
        }

        private void SkipCard()
        {
            _audioSource.time = _cardData.cardNewsData.cardSwitchTimeList[cardNum + 1].switchIntTime;

            Debug.Log($"Skip Card [{cardNum}] -> [{cardNum+1}]");
        }

        private IEnumerator SetFirstPPT()
        {
            Debug.Log($"<color=cyan>첫 번째 PPT 세팅</color>\nCard Num : <color=cyan>[{0}/{_cardSetList.Count - 1}]</color>");

            CardSet curCardSet = _cardSetList.Find(x => x.cardNum == 0);

            SetSprite(curCardSet.image);

            yield return new WaitForSeconds(_cardData.cardNewsData.cardSwitchTimeList[0].switchIntTime);

            StartCoroutine(FadeRoutine(0, 1, 1.5f, curCardSet)); // 카드 Image 보여줌

        }

        /// <summary>
        /// Audio Clip 불러오기
        /// </summary>
        private void LoadAudioClip(string clipName)
        {
            _audioSource.clip = _cardNewsAudioList.Find(x => x.clip.name == clipName).clip;

            _audioSource.Play(); // ##문제 구간## => Clip의 길이가 길면 버퍼 발생
        }

        /// <summary>
        /// 현재 상황에 맞게 상담자 애니메이션 설정
        /// </summary>
        /// <param name="state"></param>
        private void SetAnimation(State state)
        {
            _curState = state;

            switch (state)
            {
                case State.Idle:
                    _counselorMotion.Play(AnimatorType.idle);
                    break;
                case State.Start:
                    _counselorMotion.Play(AnimatorType.sayHi, ClipType.lookAtFront);
                    break;
                case State.Talk:
                    if (_ppt.sprite != null)
                        _counselorMotion.Play(AnimatorType.talking); // 스크린 + 정면
                    else
                        _counselorMotion.Play(AnimatorType.talking, ClipType.lookAtFront); // 정면만
                    break;
                case State.OtherVoice:
                    _counselorMotion.Play(AnimatorType.inputMotion, ClipType.lookOthers, "screen_talking_breath_idle 0", false);
                    break;
                case State.End:
                    _counselorMotion.Play(AnimatorType.sayHi, ClipType.lookAtFront);
                    break;
                default:
                    break;
            }

        }

        /// <summary>
        /// ppt Canvas에 맞게 이미지 세팅
        /// </summary>
        /// <param name="image"></param>
        private void SetSprite(Sprite image)
        {
            // 중간에 ppt image가 비는 경우
            if (image == null)
            {
                _ppt.sprite = null;
                //SetAnimation(State.Talk);
                return;
            }

            _ppt.sprite = image;
            _ppt.SetNativeSize();

            float rate = 1920 / image.rect.width;
            float width = image.rect.width * rate * 0.9f;
            float height = image.rect.height * rate * 0.9f;

            _ppt.rectTransform.sizeDelta = new Vector2(width, height);

        }


        bool _isFading = false;
        private IEnumerator FadeRoutine(float startAlpha, float endAlpha, float fadeTime, CardSet curCardSet)
        {
            float checkTime = 0;
            if (curCardSet.image != null)
            {
                _isFading = true;
                while (checkTime < 1.0f)
                {
                    checkTime += Time.deltaTime / fadeTime;
                    _canvasPPT.alpha = Mathf.Lerp(startAlpha, endAlpha, checkTime);
                    yield return null;
                }
                _canvasPPT.alpha = endAlpha;
                _isFading = false;
            }
        }
    }

}
