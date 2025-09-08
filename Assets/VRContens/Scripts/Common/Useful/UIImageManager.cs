using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class UIImageManager : MonoBehaviour
{
    public enum ImageType
    {
        Filled, Rotation
    }

    Image m_image;
    Vector3 rotationEuler;

    public ImageType type;
    public float value = 30f;
    public bool isPlaying = true;
    private bool isOK = false;


    void Start()
    {
        m_image = gameObject.GetComponent<Image>();

        if (type == ImageType.Filled)
            m_image.fillAmount = 0;
    }

    void TypeFilled(float waitTime)
    {
        //Reduce fill amount over 30 seconds
        m_image.fillAmount += 1.0f / waitTime * Time.deltaTime;
    }

    void RotationImage(float degrees)
    {
        isOK = true;

        RectTransform rect = m_image.GetComponent<RectTransform>();

        rotationEuler += Vector3.forward * degrees * Time.deltaTime; //increment 30 degrees every second

        rect.localRotation = Quaternion.Euler(rotationEuler);
        //Debug.Log(rotationEuler + " // " + rect.rotation.eulerAngles + " // " + rect.localRotation);
    }

    IEnumerator ChangeSizeDelta(float value)
    {
        RectTransform rect = m_image.GetComponent<RectTransform>();

        float time = 0;
        float oldSize = rect.sizeDelta.x;

        while (time < 3)
        {
            time += Time.deltaTime;

            float newSize = Mathf.Lerp(oldSize, oldSize - value, 0.5f * time);
            rect.sizeDelta = new Vector2(newSize, rect.sizeDelta.y);
            yield return new WaitForEndOfFrame();
        }
    }


    void Update()
    {
        if (isPlaying)
        {
            switch (type)
            {
                case ImageType.Filled:
                    TypeFilled(value); break;

                case ImageType.Rotation:
                    if (!isOK)
                        StartCoroutine(ChangeSizeDelta(120f));
                    RotationImage(value); break;
            }
        }

    }




}
