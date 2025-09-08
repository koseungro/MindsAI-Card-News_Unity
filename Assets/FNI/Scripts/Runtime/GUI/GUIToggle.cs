using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Medimind
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    public class GUIToggle : GUISelectable
    {
        [System.Serializable]
        public class UnityEventBoolHandler : UnityEvent<bool> { }

        [System.Serializable]
        public class State
        {
            public Texture2D on;
            public Texture2D off;
        }

        [Header("[State]")]
        public State state;

        public bool isOn;
        public UnityEventBoolHandler onValueChanged;

        protected override void Awake()
        {
            base.Awake();

            if (playOnAwake && onValueChanged != null)
                onValueChanged.Invoke(isOn);
        }

        protected override void OnGUI()
        {
            Color defColor = GUI.color;
            GUI.color = color;
            bool isOn = GUI.Toggle(GUIPosition, this.isOn, contents, Style);

            if (isOn != this.isOn)
            {
                this.isOn = isOn;
                if (onValueChanged != null)
                    onValueChanged.Invoke(isOn);
            }

            GUI.color = defColor;
        }

        protected override GUIStyle SetState(GUIStyle style)
        {
            if (state == null || state.on == null || state.off == null) return style;

            style.normal = new GUIStyleState() { background = isOn ? state.on : state.off, textColor = textColor };
            style.hover = new GUIStyleState() { background = isOn ? state.on : state.off, textColor = textColor };
            style.active = new GUIStyleState() { background = isOn ? state.on : state.off, textColor = textColor };

            return style;
        }
    }

}