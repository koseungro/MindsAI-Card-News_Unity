using System;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static Timer Instance;

    public float time;
    public float maxTime;
    public bool isTimer;
    public bool isTimeOver;

    void Awake()
    {
        Instance = this;

        ResetTimer();
    }

    void Update()
    {
        if (isTimer)
        {
            isTimeOver = false;

            time += Time.deltaTime;

            if (maxTime != -1)      // 2단계 제한시간 없음. 반응시간 저장.
            {
                if (time > maxTime) // 1단계 제한시간 5초. 반응시간 저장.
                {
                    //time = 0;
                    //isTimer = false;
                    isTimeOver = true;
                }
            }
        }
    }

    public void ResetTimer()
    {
        time = 0;
        isTimer = false;
        isTimeOver = false;
    }


    //void TimeOver()
    //{
    //    isTimeOver = true;
    //    Debug.Log("TimeOver !!!");
    //}


}
