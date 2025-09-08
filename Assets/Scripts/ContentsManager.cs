using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Collections;
using Vrcorder;

namespace MindsAI
{
    public class ContentsManager : MonoBehaviour
    {
        public VideoRecorder _recorder;

        private ResourcesLoader _cardResourcesLoader;

        public CharacterAnimator _counselor;
        public CharacterPlayMotion _counselorMotion;
        public AudioSource _audioSource;
        public CanvasGroup _canvasPPT;
        public Image _ppt;

        public List<CardAudio> _cardNewsAudioList;
        // 카드 세트 리스트
        public List<CardSet> _cardSetList;
        public CardData _cardData;

        private void Awake()
        {
            _cardResourcesLoader = GetComponent<ResourcesLoader>();
            _recorder = GetComponent<VideoRecorder>();

            CardDataSetting();
            _counselor.Init();
        }

        public virtual void Start()
        {

        }

        /// <summary>
        /// 카드 뉴스 Resources 로드 & CardSet List 세팅
        /// </summary>
        public virtual void CardDataSetting()
        {
            _cardResourcesLoader.LoadCardResourcesAll();
            _cardResourcesLoader.LoadCardJson();

            _cardNewsAudioList = _cardResourcesLoader._audioList;
            _cardSetList = _cardResourcesLoader._cardSetList;
            _cardData = _cardResourcesLoader._cardData;
        }

    }

}
