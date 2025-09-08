using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 카메라 시점 이동 관리 클래스
/// </summary>
public class CameraMoving : MonoBehaviour
{
    public enum CameraView
    {
        full,
        counselor,
        screen
    }

    public class CameraPos
    {
        public Vector3 pos;
        public Quaternion rot;
    }

    public Camera _mainCamera;

    public bool _isPressedA;

    public CameraView _curCameraView = CameraView.full;

    public Dictionary<CameraView, CameraPos> _cameraDic;

    void Start()
    {
        _cameraDic = new Dictionary<CameraView, CameraPos>()
        {
            {CameraView.full, new CameraPos() { pos = new Vector3(-2.115f,0.774f,-0.715f), rot = Quaternion.Euler(0,17.5f,0) } },
            {CameraView.counselor, new CameraPos() { pos = new Vector3(-1.501f,0.932f,-0.2f), rot = Quaternion.Euler(0,50,0) } },
            {CameraView.screen, new CameraPos() { pos = new Vector3(-2.115f,0.932f,-0.054f), rot = Quaternion.Euler(0,0,0) } }
        };
    }

    void Update()
    {
        _isPressedA = Input.GetKey(KeyCode.A);

        if (!_isPressedA && Input.GetKeyDown(KeyCode.Alpha1))
            MoveCamera(CameraView.full);
        if (!_isPressedA && Input.GetKeyDown(KeyCode.Alpha2))
            MoveCamera(CameraView.counselor);
        if (!_isPressedA && Input.GetKeyDown(KeyCode.Alpha3))
            MoveCamera(CameraView.screen);

        if (_isPressedA && Input.GetKeyDown(KeyCode.Alpha1))
            MoveCamera_Anim(CameraView.full);
        if (_isPressedA && Input.GetKeyDown(KeyCode.Alpha2))
            MoveCamera_Anim(CameraView.counselor);
        if (_isPressedA && Input.GetKeyDown(KeyCode.Alpha3))
            MoveCamera_Anim(CameraView.screen);
    }

    /// <summary>
    /// 카메라 뷰 이동
    /// </summary>
    /// <param name="view"></param>
    private void MoveCamera(CameraView view)
    {
        Debug.Log($"Move Camera : <color=yellow>[{view}]</color>");
        _curCameraView = view;

        _mainCamera.transform.position = _cameraDic[view].pos;
        _mainCamera.transform.rotation = _cameraDic[view].rot;
    }

    /// <summary>
    /// 카메라 뷰 이동(애니메이션 효과)
    /// </summary>
    /// <param name="view"></param>
    private void MoveCamera_Anim(CameraView view)
    {
        if (_nowCameraMoving)
            return;

        Debug.Log($"Move Camera Animation : <color=yellow>[{view}]</color>");
        _curCameraView = view;

        StartCoroutine(CameraAnimation(view));
    }

    bool _nowCameraMoving;

    IEnumerator CameraAnimation(CameraView view)
    {
        _nowCameraMoving = true;

        float checkTime = 0f;
        Vector3 curPos = _mainCamera.transform.position;
        Quaternion curRot = _mainCamera.transform.rotation;

        while (checkTime < 1.0f)
        {
            checkTime += Time.deltaTime;

            _mainCamera.transform.position = Vector3.Lerp(curPos, _cameraDic[view].pos, checkTime);
            _mainCamera.transform.rotation = Quaternion.Lerp(curRot, _cameraDic[view].rot, checkTime);
            yield return null;
        }

        _mainCamera.transform.position = _cameraDic[view].pos;
        _mainCamera.transform.rotation = _cameraDic[view].rot;

        _nowCameraMoving = false;
    }
}
