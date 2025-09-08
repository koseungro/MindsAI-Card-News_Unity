using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEditor;
using UnityEngine.UI;

namespace MindsAI
{
    /// <summary>
    /// Card[Audio Clip/ Image] 세트
    /// </summary>
    [Serializable]
    public class CardSet
    {
        public int cardNum;
        public AudioClip clip;
        public Sprite image;
    }

    [Serializable]
    public class CardAudio
    {
        public AudioClip clip;
        // Audio Clip 번호
        public int clipNum;
    }

    [Serializable]
    public class CardImage
    {
        public Sprite image;
        // Image 번호
        public int imageNum;
    }

    /// <summary>
    /// 카드 뉴스용 Resources 로드 클래스
    /// </summary>
    public class ResourcesLoader : MonoBehaviour
    {

        // 카드 Resources
        public List<CardAudio> _audioList = new List<CardAudio>();
        public List<CardImage> _imageList = new List<CardImage>();

        // 카드 Resources Set
        public List<CardSet> _cardSetList = new List<CardSet>();

        // 카드 뉴스 데이터
        public CardData _cardData { get; set; }

        // 불러올 Json 파일명        
        public string _jsonFileName = "";


        private void Awake()
        {
            //// 불러올 Json 파일명 형식(ex.2025-02-07)
            //DateTime currentDate = DateTime.Now;
            //_jsonFileName = currentDate.ToString("yyyy-MM-dd");
            _jsonFileName = "CardNewsJson";
        }


        /// <summary>
        /// 카드 뉴스 Resources 로드(Audio 파일 여러개 버전)
        /// </summary>
        private void LoadCardResources()
        {
            string resourcesPath = Application.dataPath + "/Resources/CardContents/";

            // Audio 파일 불러오기
            string[] audioFiles;
            try
            {
                audioFiles = Directory.GetFiles(resourcesPath + "Audios/", "*.mp3");

                for (int i = 0; i < audioFiles.Length; i++)
                {
                    string targetStr = audioFiles[i].Substring(audioFiles[i].IndexOf("CardNews")); // => CardNews_xx.mp3
                    int targetNum = Convert.ToInt32(targetStr.Replace("CardNews_", string.Empty).Replace(".mp3", string.Empty)); // xx

                    AudioClip clip = Resources.Load<AudioClip>($"CardContents/Audios/CardNews_{targetNum.ToString("D2")}"); // 불러올 파일 확장자 X
                    _audioList.Add(new CardAudio() { clip = clip, clipNum = targetNum });
                    //Debug.Log($"CardContents/Audios/CardNews_{i.ToString("D2")}");
                }

            }
            catch (Exception)
            {
                Debug.Log("[mp3] 파일 형식을 찾을 수 없어 [wav] 파일 형식을 찾습니다.");

                audioFiles = Directory.GetFiles(resourcesPath + "Audios/", "*.wav");

                for (int i = 0; i < audioFiles.Length; i++)
                {
                    string targetStr = audioFiles[i].Substring(audioFiles[i].IndexOf("CardNews")); // CardNews_xx.mp3
                    int targetNum = Convert.ToInt32(targetStr.Replace("CardNews_", string.Empty).Replace(".wav", string.Empty)); // xx

                    AudioClip clip = Resources.Load<AudioClip>($"CardContents/Audios/CardNews_{targetNum.ToString("D2")}"); // 불러올 파일 확장자 X
                    _audioList.Add(new CardAudio() { clip = clip, clipNum = targetNum });
                    //Debug.Log($"CardContents/Audios/CardNews_{i.ToString("D2")}");
                }
            }

            string[] imageFiles;
            // Image 파일 불러오기
            try
            {
                imageFiles = Directory.GetFiles(resourcesPath + "Images/", "*.png");

                for (int i = 0; i < imageFiles.Length; i++)
                {
                    string targetStr = imageFiles[i].Substring(imageFiles[i].IndexOf("CardNews"));
                    int targetNum = Convert.ToInt32(targetStr.Replace("CardNews_", string.Empty).Replace(".png", string.Empty));

                    Sprite sprite = Resources.Load<Sprite>($"CardContents/Images/CardNews_{targetNum.ToString("D2")}");
                    _imageList.Add(new CardImage { image = sprite, imageNum = targetNum });
                }
            }
            catch (Exception)
            {
                Debug.Log("[png] 파일 형식을 찾을 수 없어 [jpg] 파일 형식을 찾습니다.");

                imageFiles = Directory.GetFiles(resourcesPath + "Images/", "*.jpg");

                for (int i = 0; i < imageFiles.Length; i++)
                {
                    string targetStr = imageFiles[i].Substring(imageFiles[i].IndexOf("CardNews"));
                    int targetNum = Convert.ToInt32(targetStr.Replace("CardNews_", string.Empty).Replace(".jpg", string.Empty));

                    Sprite sprite = Resources.Load<Sprite>($"CardContents/Images/CardNews_{targetNum.ToString("D2")}");
                    _imageList.Add(new CardImage { image = sprite, imageNum = targetNum });
                }
            }

            // audioList의 마지막 요소 넘버 vs imageList의 마지막 요소 넘버 크기 비교
            int bigCnt = Math.Max(_audioList[_audioList.Count - 1].clipNum, _imageList[_imageList.Count - 1].imageNum) + 1;

            for (int i = 0; i < bigCnt; i++)
            {
                CardSet cardSet = new CardSet();

                cardSet.cardNum = i;

                // audioClip 추가
                if (_audioList.Find(x => x.clipNum == i) != null)
                    cardSet.clip = _audioList.Find(x => x.clipNum == i).clip;

                else
                    cardSet.clip = null;

                // image 추가
                if (_imageList.Find(x => x.imageNum == i) != null)
                    cardSet.image = _imageList.Find(x => x.imageNum == i).image;
                else
                    cardSet.image = null;

                _cardSetList.Add(cardSet);
            }
        }

        /// <summary>
        /// 카드 뉴스 Resources 로드(Audio 파일 1개 버전)
        /// </summary>
        public void LoadCardResourcesAll()
        {
            string resourcesPath = Application.dataPath + "/Resources/CardContents/";

            // Audio 파일 불러오기
            string[] audioFiles;
            try
            {
                audioFiles = Directory.GetFiles(resourcesPath + "Audios/", "*.mp3");

                for (int i = 0; i < audioFiles.Length; i++)
                {
                    string loadPath = audioFiles[i].Substring(audioFiles[i].IndexOf("CardContents")).Replace(".mp3", string.Empty);
                    AudioClip clip = Resources.Load<AudioClip>(loadPath);
                    _audioList.Add(new CardAudio() { clip = clip, clipNum = i });
                }

            }
            catch (Exception)
            {
                Debug.Log("[mp3] 파일 형식을 찾을 수 없어 [wav] 파일 형식을 찾습니다.");
                audioFiles = Directory.GetFiles(resourcesPath + "Audios/", "*.wav");

                for (int i = 0; i < audioFiles.Length; i++)
                {
                    string loadPath = audioFiles[i].Substring(audioFiles[i].IndexOf("CardContents")).Replace(".wav", string.Empty);
                    AudioClip clip = Resources.Load<AudioClip>(loadPath);
                    _audioList.Add(new CardAudio() { clip = clip, clipNum = i });
                }
            }

            // Image 파일 불러오기
            string[] imageFiles = Directory.GetFiles(resourcesPath + "Images/", "*.png");
            for (int i = 0; i < imageFiles.Length; i++)
            {
                string targetStr = imageFiles[i].Substring(imageFiles[i].IndexOf("CardNews"));
                int targetNum;
                try
                {
                    targetNum = Convert.ToInt32(targetStr.Replace("CardNews_", string.Empty).Replace(".png", string.Empty));

                }
                catch (Exception)
                {
                    Debug.Log("[png] 파일 형식을 찾을 수 없어 [jpg] 파일 형식을 찾습니다.");
                    targetNum = Convert.ToInt32(targetStr.Replace("CardNews_", string.Empty).Replace(".jpg", string.Empty));

                }

                Sprite sprite = Resources.Load<Sprite>($"CardContents/Images/CardNews_{targetNum.ToString("D2")}");
                _imageList.Add(new CardImage { image = sprite, imageNum = targetNum });
            }

            for (int i = 0; i < _imageList.Count; i++)
            {
                CardSet cardSet = new CardSet();

                cardSet.cardNum = i;

                // image 추가
                if (_imageList.Find(x => x.imageNum == i) != null)
                    cardSet.image = _imageList.Find(x => x.imageNum == i).image;
                else
                    cardSet.image = null;

                _cardSetList.Add(cardSet);
            }
        }

        /// <summary>
        /// 카드 뉴스 Json 데이터 파싱
        /// </summary>
        /// <returns></returns>
        public void LoadCardJson()
        {
            if (_jsonFileName != "")
                _cardData = CardJsonController.LoadJsonData(_jsonFileName);

            if (_cardData != null)
            {
                _cardData.ConvertTimeToInt();
                _cardData.PrintCardData();
            }
            else
                Debug.Log("<color=red>Card Data Json이 정상적으로 로드되지 않았습니다.</color");
        }

    }

}
