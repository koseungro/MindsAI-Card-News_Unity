using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Medimind
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class GUIBase : MonoBehaviour
    {
        public RectTransform MyRect
        {
            get
            {
                if (myRect == null)
                    myRect = GetComponent<RectTransform>();
                return myRect;
            }
        }
        
        /// <summary>
        /// GUI의 위치를 RectTransform기준 World좌표로 변환한다.
        /// 단, 아직 부모가 있는 개체에 대해서 정상적인 위치 표현을 하지 못한다.
        /// (부모가 Full Scale이면 정상 표시 됨)
        /// </summary>
        public Rect GUIPosition
        {
            get
            {
                float xSize = MyRect.sizeDelta.x;
                float ySize = MyRect.sizeDelta.y;

                float correctionX = 0.5f;
                float correctionY = 0.5f;

                float correctPivotX = 0.5f;
                float correctPivotY = 0.5f;

                if (MyRect.anchorMin.x != MyRect.anchorMax.x)
                {
                    correctionX = MyRect.anchorMin.x;
                    xSize = (Screen.width * MyRect.anchorMax.x) + xSize;
                }
                else
                {
                    correctPivotX = MyRect.pivot.x;
                }

                if (MyRect.anchorMin.y != MyRect.anchorMax.y)
                {
                    correctionY = MyRect.anchorMin.y;
                    ySize = (Screen.height * MyRect.anchorMax.y) + ySize;
                }
                else
                {
                    correctPivotY = 1 - MyRect.pivot.y;
                }

                float xPos = (Screen.width * correctionX) + MyRect.localPosition.x - (MyRect.sizeDelta.x * correctPivotX);
                float yPos = (Screen.height * correctionY) - MyRect.localPosition.y - (MyRect.sizeDelta.y * correctPivotY);

                return new Rect(xPos, yPos, xSize, ySize);
            }
        }

        protected virtual GUIStyle Style
        {
            get
            {
                if (style == null)
                    style = new GUIStyle();

                return style;
            }
        }
        private RectTransform myRect;

        protected GUIStyle style = new GUIStyle();
        public Color color;

        protected virtual void Awake() { }
        protected virtual void OnGUI() { }
        protected virtual GUIStyle SetState(GUIStyle style) { return style; }
    }
}