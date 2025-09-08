using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    public GameObject progressBar;
    RectTransform progressBarRect;
    GameObject pointImg;

    public ArrayList cloneOBJ = new ArrayList();

    float Height;
    float Width;


    public void Init()
    {
        progressBar = GameObject.Find("ProgressBar");
        progressBarRect = progressBar.GetComponent<RectTransform>();
        pointImg = FindGetComponent.FindChild(progressBar, "Point_1");

        SetLengthProgressBar();
    }

    public void SetLengthProgressBar(int posX = 600, int sizeX = -1200)
    {
        progressBarRect.anchoredPosition = new Vector2(posX, -1020);
        progressBarRect.sizeDelta = new Vector2(sizeX, 31);

        Height = progressBarRect.rect.height;
        Width = progressBarRect.rect.width;
    }

    public void ResetProgressBar()
    {
        foreach (GameObject clone in cloneOBJ)
        {
            Destroy(clone.gameObject);
            //Debug.Log("Destroy " + clone.name);
        }

        Button original = pointImg.GetComponent<Button>();

        original.image.sprite = original.spriteState.disabledSprite;
    }

    public void SetProgressBar(int totalQuestionNum)
    {
        float gap = Width / (totalQuestionNum - 1);
        Debug.Log("ProgressBar >> " + Width + " = " + gap + " * (" + totalQuestionNum + "-1)");

        for (int i = 1; i < totalQuestionNum; i++)
        {
            GameObject target = Instantiate(pointImg) as GameObject;    //Instantiate == 복제
            target.name = "Point_" + (i + 1); //string.Format("Point_{0:D2}", (i + 1));

            cloneOBJ.Add(target);

            RectTransform rect = target.GetComponent<RectTransform>();
            rect.SetParent(transform);

            rect.anchoredPosition3D = new Vector3(i * gap, 0, 0);
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
        }
    }

    public void ChangeProgress(int curQuestionNum)
    {
        Button target = null;

        Transform[] list = progressBar.transform.GetComponentsInChildren<Transform>(true);

        for (int i = 0; i < list.Length; i++)
        {
            string targetName = "Point_" + curQuestionNum;

            if (list[i].name == targetName)
            {
                target = list[i].GetComponent<Button>();
                //Debug.Log("ProgressBar >> ChangeProgress >> " + list[i].name + " / " + targetName);

                target.image.sprite = target.spriteState.highlightedSprite;

                for (int j = 1; j < i; j++)
                {
                    Button beforeBtn = list[j].GetComponent<Button>();
                    beforeBtn.image.sprite = beforeBtn.spriteState.highlightedSprite;
                }
            }

        }
    }


}
