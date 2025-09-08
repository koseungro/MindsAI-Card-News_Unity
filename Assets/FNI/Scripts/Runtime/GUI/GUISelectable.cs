using Medimind;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Medimind
{
    public class GUISelectable : GUIBase
    {
        protected override GUIStyle Style
        {
            get
            {
                if (style == null)
                    style = new GUIStyle();

                style.font = font;
                style.fontSize = fontSize;
                style.alignment = alignment;
                style.richText = richText;
                style.fontStyle = fontStyle;
                style.wordWrap = wordWrap;
                style.contentOffset = offset;

                style = SetState(style);

                return style;
            }
        }
        [System.Serializable]
        public class StyleState
        {
            public Texture2D normal;
            public Texture2D hover;
            public Texture2D press;
        }

        [Header("[Text]")]
        [TextArea]
        public string contents;

        [Header("[Character]")]
        public Font font;
        public FontStyle fontStyle;
        public int fontSize = 14;
        public bool richText;
        public Color textColor = new Color(0, 0, 0, 1);

        [Header("[Paragraph]")]
        public TextAnchor alignment;
        public bool wordWrap;
        public Vector2 offset;

        [Header("[Option]")]
        public bool playOnAwake;

        protected override void Awake()
        {
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
    }
}
