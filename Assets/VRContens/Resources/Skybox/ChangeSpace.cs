using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeSpace : MonoBehaviour
{
//    public static ChangeSpace Instance;

//    BaseManager baseManager;

//    Transform m_FBX;
//    Transform m_OVRCam;
//    Transform m_PPT;

//    public Material[] skyboxList = new Material[2];
//    public bool isOn = false;

//    //void Awake()
//    //{
//    //    Instance = this;
//    //    Init();
//    //}

//    void Init()
//    {
//        isOn = true;

//        baseManager = FindAnyObjectByType<BaseManager>();

//        foreach (Material sky in skyboxList)
//            if (sky == null)
//                Debug.LogError("큐브맵을 설정해 주세요");

//        m_FBX = baseManager.FBX.transform;
//        m_OVRCam = baseManager.OVRCenter.transform;
//        m_PPT = baseManager.PPT.transform;

//        SpaceRoom();
//    }

//    void SpaceRoomTV위치변경()
//    {
//        RenderSettings.skybox = skyboxList[0];

//        baseManager.FBX.SetActive(true);

//        //SetTransform
//        Transform m_TV = FindGetComponent.FindChild(baseManager.FBX, "TV").transform;
//        m_TV.SetParent(m_PPT);
//        m_PPT.localPosition = new Vector3(-1.662f, 0.7841187f, 0.103f);
//        m_PPT.localRotation = new Quaternion(0.0f, 0.3f, 0.0f, 1.0f);
//        m_PPT.localScale = Vector3.one;

//        if (!baseManager.FBX.activeSelf)
//            OVRManager.display.RecenterPose();  //Reset Tracker   
//    }

//    void SpaceRoom()
//    {
//        RenderSettings.skybox = skyboxList[0];

//        baseManager.FBX.SetActive(true);
//        SetTransform(true);

//        if (!baseManager.FBX.activeSelf)
//            OVRManager.display.RecenterPose();  //Reset Tracker   
//    }

//    void SpaceLimit(bool isFull = false)
//    {
//        RenderSettings.skybox = skyboxList[1];

//        baseManager.FBX.SetActive(false);
//        SetTransform(false);
//        if (isFull)
//            m_PPT.localPosition = new Vector3(0, -0.08f, 1.1f);
//        //m_PPT.localPosition = new Vector3(0f, -0.05f, 0.7f);

//        if (baseManager.FBX.activeSelf)
//            OVRManager.display.RecenterPose();  //Reset Tracker
//    }


//    void SetTransform(bool isRoom)
//    {
//        switch (isRoom)
//        {
//            case true:
//                m_PPT.SetParent(null);
//                m_PPT.localPosition = new Vector3(-1.638367f, 0.7841187f, 1.214f);
//                break;

//            case false:
//                m_PPT.SetParent(m_OVRCam);
//                m_PPT.localPosition = new Vector3(0, -0.08f, 1.7f);
//                break;
//        }

//        m_PPT.localRotation = Quaternion.identity;
//        m_PPT.localScale = Vector3.one;
//        //Debug.Log("isRoom." + isRoom + " :: " + m_PPT.localPosition);
//    }

//    public void ChangeSkyboxCubemap(int state)
//    {
//        //#if Oculus || UNITY_EDITOR
//        OVRManager.display.RecenterPose();  //OVRCameraRig >> resetTrackerOnLoad
//        //#endif
//        switch (state)
//        {
//            case 0:
//                SpaceRoom(); break;
//            case 1:
//                SpaceLimit(); break;
//            case 2:
//                SpaceLimit(true); break;
//            case 3:
//                SpaceRoomTV위치변경(); break;
//        }
//    }

//    IEnumerator FadeSkyboxCubemap(int state)    //샘플
//    {
//        yield return StartCoroutine(ScreenFade.Instance.FadeRoutine(1));

//        ChangeSkyboxCubemap(state);
//        // 조건추가

//        yield return StartCoroutine(ScreenFade.Instance.FadeRoutine(0));
//    }


//    /// <summary>
//    /// [중요] Vector3 & Quaternion
//    /// </summary>
//    // Vector3 = transform.localEulerAngles;
//    // Quaternion = transform.localRotation;
//    void LateUpdate()
//    {
//        if (!baseManager.FBX.activeSelf)
//        {
//            //Transform target = m_PPT.transform;
//            //target.rotation = Quaternion.LookRotation(target.position - m_OVRCam.position);

//            //Debug.Log(target.localEulerAngles + "// " + m_OVRCam.localEulerAngles);
//            //Debug.Log(target.position + "// " + m_OVRCam.position);

//            m_PPT.transform.localEulerAngles = new Vector3(0, 0, -m_OVRCam.localEulerAngles.z);
//        }

//#if Oculus || UNITY_EDITOR
//        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKeyUp(KeyCode.R))
//        {
//            Debug.Log("//Reset Tracker");
//            OVRManager.display.RecenterPose();
//        }
//#endif
//    }



}