using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FindGetComponent
{
    public static GameObject FindChild(string parentName, string findName)
    {
        GameObject parent = GameObject.Find(parentName);
        GameObject target = null;

        Transform[] list = parent.transform.GetComponentsInChildren<Transform>(true); // true 비활성화까지 모두 찾아줌

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i].name == findName)
            {
                target = list[i].gameObject;
                break;
            }
        }

        return target;
    }

    public static GameObject FindChild(GameObject parent, string findName)
    {
        GameObject target = null;

        Transform[] list = parent.transform.GetComponentsInChildren<Transform>(true);

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i].name == findName)
            {
                target = list[i].gameObject;
                break;
            }
        }

        return target;
    }

}
