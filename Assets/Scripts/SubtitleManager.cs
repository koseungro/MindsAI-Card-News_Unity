using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Threading;

namespace MindsAI
{
    public class SubtitleManager : Singleton<SubtitleManager>
    {
        public AudioSource _audioSource;

        public GameObject _subtitleBox;
        public Text _subtitleText;

        // 카드 Json 데이터
        public CardData _cardData;
        // 카드 Resources 파일
        public List<CardSet> _cardSetList = new List<CardSet>();

        /// <summary>
        /// 진행 카드 번호
        /// </summary>
        private int _cardNum = 0;

        /// <summary>
        /// 진행 중인 자막 번호
        /// </summary>
        private int _curSubtitleNum = 0;

        /// <summary>
        /// Card Data(Json 정보)/ Card Set(Audio, Image) 데이터 세팅
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cardSetList"></param>
        public void SetCardData(CardData data, List<CardSet> cardSetList)
        {
            _cardData = data;
            _cardSetList = cardSetList;
        }

        ///// <summary>
        ///// 오디오 자막 재생 기능 시작
        ///// </summary>
        ///// <param name="cardNum">현재 진행하길 원하는 카드 번호</param>
        ///// <param name="waitSecond">자막 간 시간</param>
        //private void StartAudioSubtitle(int cardNum, float waitSecond = 1)
        //{
        //    ResetSubtitle();

        //    if (_cardData.cardNewsData.cardContent.Count - 1 < _cardNum)
        //    {
        //        Debug.Log($"<color=red> Audio 자막 기능 종료</color>/ subtitleNum : <color=yellow>[{_cardNum}/ {_cardData.cardNewsData.cardContent.Count - 1}]</color>");
        //        ResetSubtitle();
        //    }
        //    else
        //    {
        //        Debug.Log($"[StartAudioSubtitle/SubtitleManager]\nAudioSubtitleNum : <color=yellow>[{_cardNum}/ {_cardData.cardNewsData.cardContent.Count - 1}]</color>");

        //        IEnumerator SubRoutine = AudioSubtitleRoutine(cardNum, waitSecond);
        //        StartCoroutine(SubRoutine);
        //    }
        //}

        ///// <summary>
        ///// 오디오 클립 갯수만큼 자막 보여주는 루틴
        ///// </summary>
        ///// <param name="cardNum"></param>
        ///// <param name="waitSecond"> 자막 간 대기 시간 </param>
        ///// <returns></returns>
        //IEnumerator AudioSubtitleRoutine(int cardNum, float waitSecond)
        //{
        //    CardData.CardContent curCardContent = _cardData.cardNewsData.cardContent[cardNum];

        //    // 오디오 - 자막 개수 만큼 반복
        //    for (int i = 0; i < curCardContent.subtitles.Count; i++)
        //    {
        //        CardSet curCardSet = _cardSetList.Find(x => x.cardNum == _cardNum);

        //        //_audioSource.clip = curCardSet.audioList[i]; // [2025.02.12 자막기능 미사용으로 주석처리]

        //        _subtitleText.text = curCardContent.subtitles[i];
        //        _subtitleText.SetAllDirty();

        //        yield return new WaitForSeconds(waitSecond);

        //        _subtitleBox.SetActive(true);
        //        _audioSource.Play();

        //        yield return new WaitForSeconds(0.5f); // 자막 없어지기 0.5초
        //        _subtitleBox.SetActive(false);

        //    }

        //    _cardNum++;
        //    StartAudioSubtitle(_cardNum, waitSecond);


        //}

        public void EndSubtitle()
        {
            StopAllCoroutines();
            if (_audioSource != null)
                _audioSource.clip = null;

            ResetSubtitle();
        }



        /// <summary>
        /// 자막 설정 초기화
        /// </summary>
        public void ResetSubtitle()
        {
            Debug.Log("Reset Subtitle");

            _curSubtitleNum = 0;
            _subtitleBox.SetActive(false);

            _subtitleText.text = "";
            _subtitleText.SetAllDirty();

            _audioSource = null;
        }

    }
}
