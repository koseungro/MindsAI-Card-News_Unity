using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;

public class FNI_NextUI : MonoBehaviour
{
    #region Singleton
    public static FNI_NextUI Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    FNI_NextUI[] objects = FindObjectsOfType(typeof(FNI_NextUI)) as FNI_NextUI[];

                    if (objects.Length != 0)
                        _instance = objects[0];

                    if (objects.Length > 1)
                    {
                        Debug.Log("Find : " + _instance.name);
                        Debug.LogError("Singleton: " + objects.Length.ToString() + "가 존재함. " + _instance.name);

                        return _instance;
                    }
                }

                return _instance;
            }
        }
    }
    private static FNI_NextUI _instance;
    private static object _lock = new object();
    #endregion

    public GameObject parent;
    public Button button;
    public Text buttonText;

    private Action clickFeedBack;

    public void Start()
    {
        parent.SetActive(false);
        button.onClick.AddListener(Hide);
    }

    public void ShowUI(string _text, Action _clickFeedBack)
    {
        parent.SetActive(true);
        buttonText.text = _text;
        clickFeedBack = _clickFeedBack;
    }
    public void Hide()
    {
        parent.SetActive(false);

        if (clickFeedBack != null)
            clickFeedBack.Invoke();
    }
}
