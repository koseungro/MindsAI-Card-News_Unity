using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;

namespace Medimind
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class GUIButton : GUISelectable
    {
        [System.Serializable]
        public class State
        {
            public Texture2D normal;
            public Texture2D hover;
            public Texture2D press;
        }

        [Header("[State]")]
        public State state;
        [Header("[Event]")]
        public UnityEvent onclick;

        protected override void Awake()
        {
            base.Awake();

            if (playOnAwake && onclick != null)
                onclick.Invoke();
        }

        protected override GUIStyle SetState(GUIStyle style)
        {
            style.normal = new GUIStyleState() { background = state.normal, textColor = textColor };
            style.hover  = new GUIStyleState() { background = state.hover,  textColor = textColor };
            style.active = new GUIStyleState() { background = state.press,  textColor = textColor };

            return style;
        }

        protected override void OnGUI()
        {
            Color defColor = GUI.color;
            GUI.color = color;
            if (GUI.Button(GUIPosition, contents, Style))
            {
                if (onclick != null)
                    onclick.Invoke();
            }

            GUI.color = defColor;
        }
    }

}