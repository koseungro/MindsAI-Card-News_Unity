using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

namespace MindsAI
{
    /// <summary>
    /// 카드 데이터 클래스
    /// </summary>
    [Serializable]
    public class CardData
    {
        public string title { get; set; }
        public CardNewsData cardNewsData { get; set; }

        /// <summary>
        /// 카드 뉴스 정보
        /// </summary>
        [Serializable]
        public class CardNewsData
        {
            public List<CardSwitchTime> cardSwitchTimeList { get; set; }
        }


        /// <summary>
        /// 카드 이미지 변경 시간 데이터
        /// </summary>
        [Serializable]
        public class CardSwitchTime
        {
            public int cardNum { get; set; }
            public string switchTime { get; set; } // 해당 카드(Image) Show할 시간
            public bool useStopLipSync { get; set; } // LipSync 정지 기능 사용 여부
            public List<StopLipSyncTime> stopLipSyncTimeList { get; set; }

            // Json에는 없는 데이터(파싱된 인스턴스용)
            public int switchIntTime { get; set; }
            public List<StopLipSyncTimeData> stopLipSyncTimeDataList { get; set; }
        }

        /// <summary>
        /// LipSync 정지 기능 관련 세부 설정
        /// </summary>
        [Serializable]
        public class StopLipSyncTime
        {
            public string stopTime { get; set; } // LipSync 정지할 시간
            public string endTime { get; set; } // LipSync 정지를 끝내고 다시 시작할 시간
        }

        /// <summary>
        /// string(json) => int(instance) 변환용
        /// </summary>
        public class StopLipSyncTimeData
        {
            public int stopIntTime { get; set; }
            public int endIntTime { get; set; }
        }

        /// <summary>
        /// Json 데이터의 시:분:초 형식의 시간을 Int로 변환
        /// </summary>
        public void ConvertTimeToInt()
        {
            for (int i = 0; i < cardNewsData.cardSwitchTimeList.Count; i++)
            {
                TimeSpan switchTime = TimeSpan.Parse(cardNewsData.cardSwitchTimeList[i].switchTime);
                cardNewsData.cardSwitchTimeList[i].switchIntTime = (int)switchTime.TotalSeconds;

                if (cardNewsData.cardSwitchTimeList[i].useStopLipSync)
                {
                    cardNewsData.cardSwitchTimeList[i].stopLipSyncTimeDataList = new List<StopLipSyncTimeData>();
                    for (int j = 0; j < cardNewsData.cardSwitchTimeList[i].stopLipSyncTimeList.Count; j++)
                    {
                        TimeSpan stopTime = TimeSpan.Parse(cardNewsData.cardSwitchTimeList[i].stopLipSyncTimeList[j].stopTime);
                        TimeSpan endTime = TimeSpan.Parse(cardNewsData.cardSwitchTimeList[i].stopLipSyncTimeList[j].endTime)- stopTime;

                        cardNewsData.cardSwitchTimeList[i].stopLipSyncTimeDataList.Add(new StopLipSyncTimeData()
                        {
                            stopIntTime = (int)stopTime.TotalSeconds, endIntTime = (int)endTime.TotalSeconds
                        });
                    }
                }
            }
        }

        public void PrintCardData()
        {
            Debug.Log($"Title name : <color=yellow>[{title}]</color>\n Content cnt : {cardNewsData.cardSwitchTimeList.Count}");
        }

    }

}
