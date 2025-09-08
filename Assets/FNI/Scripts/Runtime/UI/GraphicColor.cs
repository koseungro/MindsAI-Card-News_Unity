using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GraphicColor : MonoBehaviour
{
    private Graphic Target
    {
        get
        {
            if (target == null)
                target = GetComponent<Graphic>();

            return target;
        }
    }
    private Graphic target;

    public Color[] colors;

    private void OnEnable()
    {
        Set(0);
    }
    public void Set(int num)
    {
        Set(colors[num]);
    }
    public void Set(Color color)
    {
        Target.color = color;
    }
}
