using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clone : MonoBehaviour
{
    GameObject target;
    RectTransform rect;
    Vector2 startPos;
    Vector2 endPos;

    public bool isCloneDestroy;

    public void Start()
    {
        isCloneDestroy = true;
    }

    // 사이즈 줄어들며 사라짐
    public IEnumerator LerpCloneOBJ(GameObject original, float speed, bool isSize, Vector2 vector)
    {
        float time = 0;
        float maxtime = 5;

        isCloneDestroy = false;

        Vector3 position = original.transform.position;
        Quaternion rotation = original.transform.rotation;
        Transform parent = original.transform.parent;

        //Instantiate
        target = Instantiate(original, position, rotation, parent) as GameObject;

        //RectTransform
        rect = target.GetComponent<RectTransform>();

        Vector2 pos = rect.anchoredPosition;
        Vector2 scale = rect.sizeDelta;

        while (time < maxtime && target != null)
        {
            time += Time.deltaTime * speed;

            if (!isSize)
                rect.anchoredPosition = Vector3.Lerp(pos, pos + vector, time / maxtime);
            else
                rect.sizeDelta = Vector3.Lerp(scale, scale + vector, time / maxtime);

            yield return null;
        }

        Destroy(target);
        isCloneDestroy = true;
        //Debug.Log(rect.name + " :: " + pos + " > " + (pos + vector) + " / " + parent.name);
    }

    // 아래로 떨어지며 사라짐
    public IEnumerator LerpCloneOBJ(GameObject original, float speed, Vector2 vector, float waitTime = 0)
    {
        float time = 0;
        float maxtime = 5;

        isCloneDestroy = false;

        Vector3 position = original.transform.position;
        Quaternion rotation = original.transform.rotation;
        Transform parent = original.transform.parent;

        //Instantiate
        target = Instantiate(original, position, rotation, parent) as GameObject;

        //RectTransform
        rect = target.GetComponent<RectTransform>();

        startPos = rect.anchoredPosition;
        endPos = startPos + vector; //new Vector2(-1100, -700);

        yield return new WaitForSeconds(waitTime);

        while (time < maxtime)
        {
            time += Time.deltaTime * speed;

            rect.anchoredPosition = Vector3.Lerp(startPos, endPos, time / maxtime);
            yield return new WaitForEndOfFrame();
        }

        Destroy(target);
        isCloneDestroy = true;
    }

    public IEnumerator CloneOBJ(GameObject original, Vector2 vector)
    {
        Vector3 position = original.transform.position;
        Quaternion rotation = original.transform.rotation;
        Transform parent = original.transform.parent;

        //Instantiate
        target = Instantiate(original, position, rotation, parent) as GameObject;

        //RectTransform
        rect = target.GetComponent<RectTransform>();

        startPos = rect.anchoredPosition;
        endPos = startPos + vector; //new Vector2(-1100, -700);

        yield return null;
    }

    public IEnumerator LerpClone(float speed, float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        float time = 0;
        float maxtime = 5;

        while (time < maxtime)
        {
            time += Time.deltaTime * speed;

            if (rect != null)
            {
                rect.anchoredPosition = Vector3.Lerp(startPos, endPos, time / maxtime);
                yield return new WaitForEndOfFrame();
            }
        }

        Destroy(target);
    }

}
