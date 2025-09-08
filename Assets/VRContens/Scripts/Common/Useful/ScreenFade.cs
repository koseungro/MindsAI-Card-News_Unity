using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ScreenFade : MonoBehaviour
{
    public static ScreenFade Instance;

    GameObject m_target;
    MeshRenderer m_mesh;
    Material m_material;
    Color m_fadeColor;

    void Awake()
    {
        Instance = this;
        Init();
    }

    void Init()
    {
        m_target = gameObject;
        m_mesh = m_target.GetComponent<MeshRenderer>();
        m_material = m_mesh.material;

        m_material.color = new Color(0, 0, 0, 1);

        //Transform target = this.transform.root;
        //Debug.Log(target.name + " :: position " + target.position);
    }


    bool isFading = false;

    void OnDestroy()
    {
        if (m_material != null)
        {
            Destroy(m_material);
        }
    }

    // alpha 0(투명:fadeIn) ~ 1(불투명:fadeOut)
    IEnumerator FadeRoutine(float X, float Y, float fadeTime)
    {
        float elapsedTime = 0.0f;

        m_fadeColor.a = X;
        m_material.color = m_fadeColor;
        Color color = m_fadeColor;
        isFading = true;

        if (X > 0)  // 0(투명:fadeIn)
        {
            while (elapsedTime < fadeTime)
            {
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
                color.a = X - Mathf.Clamp01(elapsedTime / fadeTime);
                m_material.color = color;
            }
        }
        if (X < 1)  // 1(불투명:fadeOut)
        {
            while (elapsedTime < fadeTime)
            {
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
                color.a = X + Mathf.Clamp01(elapsedTime / fadeTime);
                m_material.color = color;
            }
        }

        isFading = false;
    }
    public IEnumerator FadeRoutine(float alpha = 0, float fadeTime = 2f)
    {
        float elapsedTime = 0f;

        Color from = m_material.color;
        Color to = new Color(0, 0, 0, alpha);

        isFading = true;
        if (alpha != 0)
            m_mesh.enabled = true;

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;

            m_material.color = Color.Lerp(from, to, Mathf.Clamp01(elapsedTime / fadeTime));
            yield return new WaitForEndOfFrame();
        }

        isFading = false;
        if (alpha == 0)
            m_mesh.enabled = false;
    }


    void OnPostRender()
    {
        if (isFading)
        {
            m_material.SetPass(0);
            GL.PushMatrix();
            GL.LoadOrtho();
            GL.Color(m_material.color);
            GL.Begin(GL.QUADS);
            GL.Vertex3(0f, 0f, -12f);
            GL.Vertex3(0f, 1f, -12f);
            GL.Vertex3(1f, 1f, -12f);
            GL.Vertex3(1f, 0f, -12f);
            GL.End();
            GL.PopMatrix();
        }
    }


}
