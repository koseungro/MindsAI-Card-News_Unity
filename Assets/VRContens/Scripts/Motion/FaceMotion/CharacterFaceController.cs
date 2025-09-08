using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterFaceController : MonoBehaviour
{
    public SkinnedMeshRenderer m_face;


    void Start()
    {
        if (m_face == null)
            m_face = gameObject.GetComponent<SkinnedMeshRenderer>();

        if (lipPower == 0)
            lipPower = 400;

        StartCoroutine(BlinkRoutine());
        FaceShapesList();
    }

    // 반복적인 눈깜박임 설정
    IEnumerator BlinkRoutine()
    {
        while (true)
        {
            int maxWeight = 100;

            #region 참조
            //int weightSpeed = 1000; // weigth 증가 속도(초당)
            //for (int i = 0; i<= maxWeight; i+=(int)(Time.deltaTime* weightSpeed))
            //{
            //	Face.SetBlendShapeWeight(0,i);
            //	yield return new WaitForEndOfFrame();
            //}
            //for(int i = maxWeight; i>=0; i-=(int)(Time.deltaTime* weightSpeed))
            //{
            //	Face.SetBlendShapeWeight(0,i);
            //	yield return new WaitForEndOfFrame();
            //}
            #endregion

            float duration = 0.1f; // 눈 감거나 뜨는 데 걸리는 시간

            // 눈감는 동작
            for (float elaplsedTime = 0; elaplsedTime <= duration; elaplsedTime += Time.deltaTime)
            {
                int curWeight = (int)(Mathf.Lerp(0, maxWeight, elaplsedTime / duration));
                m_face.SetBlendShapeWeight(0, curWeight);
                yield return new WaitForEndOfFrame();
            }
            m_face.SetBlendShapeWeight(0, maxWeight);

            // 눈 뜨는 동작
            for (float elaplsedTime = 0; elaplsedTime <= duration; elaplsedTime += Time.deltaTime)
            {
                int curWeight = (int)(Mathf.Lerp(maxWeight, 0, elaplsedTime / duration));
                m_face.SetBlendShapeWeight(0, curWeight);
                yield return new WaitForEndOfFrame();
            }
            m_face.SetBlendShapeWeight(0, 0);

            int delay = Random.Range(1, 4);
            yield return new WaitForSeconds(delay);
        }
    }

    // 립싱크
    #region
    public int lipPower;
    float[] m_CharcterLipSync = new float[1024]; // audio samples
    public bool active = false;
    Coroutine syncCoroutine;

    int CharacterLipSyncVolume()
    {
        AudioListener.GetOutputData(m_CharcterLipSync, 0); // fill array with samples
        float rmsValue;   // sound level - RMS
        float sum = 0;
        for (int i = 0; i < m_CharcterLipSync.Length; i++)
        {
            sum += m_CharcterLipSync[i] * m_CharcterLipSync[i]; // sum squared samples
        }
        rmsValue = Mathf.Sqrt(sum / m_CharcterLipSync.Length);
        // rms = square root of average
        //dbValue = 20*Mathf.Log10(rmsValue/refValue); // calculate dB
        //if (dbValue < -160) dbValue = -160; // clamp it to -160dB min

        return (int)(rmsValue * lipPower);
    }

    public void StopSync()
    {
        active = false;

        if (syncCoroutine != null) StopCoroutine(syncCoroutine);

        m_face.SetBlendShapeWeight(1, 0);
        m_face.SetBlendShapeWeight(2, 0);
        m_face.SetBlendShapeWeight(3, 0);
    }
    public void StartSync()
    {
        active = true;

        if (gameObject.transform.root.gameObject.activeSelf)    //Actor가 active 상태일 때만 립싱크하도록
            syncCoroutine = StartCoroutine(SyncRoutine());
    }

    public List<int> lipShapes = new List<int>();
    IEnumerator SyncRoutine()
    {
        while (active)
        {
            for (int i = 0; i < 1; i++)
            {
                int durationFrame = Random.Range(40, 80);
                int lipShapeIndex = lipShapes[Random.Range(0, lipShapes.Count)];

                for (int curFrame = 0; curFrame <= durationFrame && active; curFrame++)
                {
                    m_face.SetBlendShapeWeight(lipShapeIndex, CharacterLipSyncVolume());
                    yield return new WaitForEndOfFrame();
                }
                m_face.SetBlendShapeWeight(lipShapeIndex, 0);
            }
        }

        yield return null;
    }
    #endregion

    // 얼굴표정
    #region
    Mesh faceMesh;
    public List<string> faceShapes = new List<string>();
    private List<int> faceShapesWeight = new List<int>();

    void FaceShapesList()
    {
        faceMesh = m_face.sharedMesh;
        faceShapes.Clear();

        for (int i = 0; i < faceMesh.blendShapeCount; i++)
        {
            string name = faceMesh.GetBlendShapeName(i);
            faceShapes.Add(name);
            int weight = (int)m_face.GetBlendShapeWeight(i);
            faceShapesWeight.Add(weight);
            //Debug.Log(i + " // " + faceMesh.GetBlendShapeName(i) + " / " + m_face.GetBlendShapeWeight(i));

            if (faceShapes[i] == "A" || faceShapes[i] == "I" || faceShapes[i] == "O"
                || faceShapes[i] == "a" || faceShapes[i] == "i" || faceShapes[i] == "o"
                || faceShapes[i] == "E" || faceShapes[i] == "EO")
            {
                lipShapes.Add(i);
            }
        }
    }

    public void ResetFace()
    {
        for (int i = 0; i < faceShapes.Count; i++)
            m_face.SetBlendShapeWeight(i, 0);
    }
    public void ResetFace(float time)
    {
        for (int i = 0; i < faceShapes.Count; i++)
            StartCoroutine(FaceRoutine(i, faceShapesWeight[i], time));
    }

    public void Face(string face, int weight, float time = 1f)
    {
        int faceindex = 0;

        for (int i = 0; i < faceShapes.Count; i++)
        {
            if (face == faceShapes[i])
            {
                faceindex = i;
                //Debug.Log(faceShapes[i] + " Index :: " + i);
            }
        }

        StartCoroutine(FaceRoutine(faceindex, weight, time));
    }
    public void Face(FaceType face, int weight, float time = 1f)
    {
        int faceindex = 0;

        for (int i = 0; i < faceShapes.Count; i++)
        {
            if (face.ToString() == faceShapes[i])
            {
                faceindex = i;
                //Debug.Log(faceShapes[i] + " Index :: " + i);
            }
        }

        StartCoroutine(FaceRoutine(faceindex, weight, time));
    }

    IEnumerator FaceRoutine(int curFace, float to, float fadeTime)
    {
        float time = 0;
        float from = m_face.GetBlendShapeWeight(curFace);

        while (time < fadeTime)
        {
            time += Time.deltaTime;

            m_face.SetBlendShapeWeight(curFace, Mathf.Lerp(from, to, time / fadeTime));
            yield return new WaitForEndOfFrame();
        }
    }
    #endregion

}