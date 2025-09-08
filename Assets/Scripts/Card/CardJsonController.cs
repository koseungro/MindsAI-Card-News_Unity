using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using Newtonsoft.Json;
using System.IO;
using System.Text;

namespace MindsAI
{
    /// <summary>
    /// Json Data 처리 클래스
    /// </summary>
    public class CardJsonController
    {
        private static string _jsonPath = Application.dataPath + "/Resources/CardContents/Json/";


        /// <summary>
        /// Json 파일 가져오기
        /// </summary>
        /// <param name="json">파일 이름</param>
        /// <returns></returns>
        public static CardData LoadJsonData(string json)
        {
            CardData cData;

            string jsonPath = _jsonPath + $"{json}.json";
            if (File.Exists(jsonPath) == false || json == "")
            {
                Debug.Log($"Json 파일 경로를 다시 확인해주세요.\n[<color=yellow>{jsonPath}</color>]");
                return null;
            }

            FileStream stream = new FileStream(jsonPath, FileMode.Open);
            byte[] data = new byte[stream.Length]; 
            stream.Read(data, 0, data.Length); // json -> byte 직렬화
            stream.Close();

            string jsonData = Encoding.UTF8.GetString(data); // byte[] -> string
            cData = JsonConvert.DeserializeObject<CardData>(jsonData); // 파싱

            return cData;
        }

        /// <summary>
        /// Json 파일 저장
        /// </summary>
        /// <param name="cData"></param>
        public static void ExportJson(CardData cData)
        {
            FileStream stream = new FileStream(_jsonPath, FileMode.OpenOrCreate);
            CardData cardData = cData;
            string jsonData = JsonConvert.SerializeObject(cardData); // 오브젝트 -> string 직렬화
            byte[] data = Encoding.UTF8.GetBytes(jsonData); // string -> byte[]

            stream.Write(data, 0, data.Length); // 파일 저장(byte[] -> json)
            stream.Close();
        }
    }

}
