using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kott.Configs.Basics
{
    /// <summary>
    ///     Builds the sample's UI Toolkit UI in code, so the scene stays minimal. Not part of the Configs API: real games
    ///     would author this UI as UXML and USS.
    /// </summary>
    public static class BasicsUI
    {
        /// <summary>Background of panels.</summary>
        public static readonly Color PanelColor = new(0.08f, 0.09f, 0.12f, 0.92f);

        /// <summary>Default text color.</summary>
        public static readonly Color TextColor = new(0.92f, 0.93f, 0.95f);

        /// <summary>
        ///     Creates a fullscreen UI document (1920×1080 reference) under <paramref name="parent" /> and returns its
        ///     root.
        /// </summary>
        public static VisualElement CreateDocument(string name, Transform parent)
        {
            // inactive until configured: the document creates its root when it is enabled
            GameObject documentObject = new(name);
            documentObject.SetActive(false);
            documentObject.transform.SetParent(parent, false);

            UIDocument document = documentObject.AddComponent<UIDocument>();
            document.panelSettings = Resources.Load<PanelSettings>("ConfigsBasicsPanel");
            documentObject.SetActive(true);

            VisualElement root = document.rootVisualElement;
            root.StretchToParentSize();
            return root;
        }

        /// <summary>Creates a horizontally centered column of <paramref name="width" />; children stack top to bottom.</summary>
        public static VisualElement Column(VisualElement parent, float width)
        {
            VisualElement column = new()
            {
                style = { width = width, alignSelf = Align.Center, paddingTop = 40f },
            };
            parent.Add(column);
            return column;
        }

        /// <summary>Creates a horizontal row.</summary>
        public static VisualElement Row(VisualElement parent, Color? background = null)
        {
            VisualElement row = new()
            {
                style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, marginBottom = 12f },
            };
            if (background.HasValue)
            {
                row.style.backgroundColor = background.Value;
                row.style.paddingLeft = row.style.paddingRight = 12f;
                row.style.paddingTop = row.style.paddingBottom = 12f;
            }

            parent.Add(row);
            return row;
        }

        /// <summary>Creates a rich text label that takes the remaining width of a row.</summary>
        public static Label Label(VisualElement parent, string text, int fontSize = 28,
            TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            Label label = new(text)
            {
                style =
                {
                    color = TextColor,
                    fontSize = fontSize,
                    unityTextAlign = alignment,
                    whiteSpace = WhiteSpace.PreWrap,
                    flexGrow = 1f,
                    flexShrink = 1f,
                    marginBottom = 8f,
                },
            };
            parent.Add(label);
            return label;
        }

        /// <summary>Creates a square image of <paramref name="size" /> filled with <paramref name="color" />.</summary>
        public static Image Icon(VisualElement parent, float size, Color color)
        {
            Image image = new()
            {
                scaleMode = ScaleMode.ScaleToFit,
                style = { width = size, height = size, flexShrink = 0f, marginRight = 16f, backgroundColor = color },
            };
            parent.Add(image);
            return image;
        }

        /// <summary>Creates a button that invokes <paramref name="onClick" />; buttons in a row share its width.</summary>
        public static Button Button(VisualElement parent, string text, Action onClick, int fontSize = 26)
        {
            Button button = new(onClick)
            {
                text = text,
                style = { fontSize = fontSize, minHeight = fontSize * 2.2f, flexGrow = 1f, flexBasis = 0f },
            };
            parent.Add(button);
            return button;
        }
    }
}
