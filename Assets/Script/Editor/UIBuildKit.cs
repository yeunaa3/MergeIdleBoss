using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.EditorTools
{
    /// <summary>Helper dung UGUI trong Editor de sinh prefab theo phong cach Bang Go & Giay Da (Empire Warriors / Kingdom Rush).</summary>
    public static class UIBuildKit
    {
        // Bang mau Phang Hien Dai — Nau Ca Cao & Ruy-bang Xanh La Tuoi (tre trung, toi gian, de nhin!)
        public static readonly Color Ink = Color.white;                                // Chu chinh trang sach tren nen nau ca cao
        public static readonly Color SubInk = new Color(0.88f, 0.95f, 1f, 1f);      // Chu phu hong-kem diu mat
        public static readonly Color Cream = new Color(0.35f, 0.38f, 0.42f, 1f);       // Nen ca cao am
        public static readonly Color Green = new Color(0.16f, 0.77f, 0.33f, 1f);       // Xanh la tuoi tre trung (#28C454)
        public static readonly Color Red = new Color(0.92f, 0.32f, 0.36f, 1f);         // Do san ho hien dai
        public static readonly Color Orange = new Color(0.96f, 0.65f, 0.16f, 1f);      // Vang cam am
        public static readonly Color RoyalBlue = new Color(0.42f, 0.46f, 0.52f, 1f);   // Xanh duong tuoi
        public static readonly Color RoyalPurple = new Color(0.58f, 0.38f, 0.96f, 1f); // Tim pastel hien dai
        public static readonly Color Dark = new Color(0.12f, 0.13f, 0.15f, 0.94f);     // Nau socola dam

        /// <summary>Sprite 9-slice (asset that) dung cho Button & Popup. Builder gan truoc khi dung.</summary>
        public static Sprite PanelSprite;
        public static Sprite WoodFrameSprite;
        public static Sprite ParchmentCardSprite;
        public static Sprite CreamCardSprite;

        // Bang mau chu tren the KEM (tab Nang cap / Tuong / Nhiem vu / popup nho)
        public static readonly Color BrownInk = new Color(0.290f, 0.204f, 0.094f, 1f);   // #4A3418
        public static readonly Color BrownSub = new Color(0.541f, 0.455f, 0.259f, 1f);   // #8A7442
        public static readonly Color AccentInk = new Color(0.710f, 0.396f, 0.114f, 1f);  // #B5651D
        public static readonly Color GoodInk = new Color(0.180f, 0.545f, 0.227f, 1f);    // #2E8B3A
        public static readonly Color BrownTrack = new Color(0.804f, 0.729f, 0.549f, 1f); // #CDBA8C
        public static readonly Color GoldSel = new Color(0.961f, 0.725f, 0.227f, 1f);    // #F5B93A
        public static Sprite DarkWoodInsetSprite;
        public static Sprite RibbonBannerSprite;
        public static Sprite BevelButtonSprite;
        public static Sprite CloseSealSprite;
        public static Sprite CurrencyBarSprite;
        public static Sprite GreenPlusSprite;

        static Font _font;
        static Font _titleFont;

        /// <summary>Font chinh cho chu than / nut / so (Georgia Bold — serif co dien sac net).</summary>
        public static Font Font
        {
            get
            {
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
            set { _font = value; }
        }

        /// <summary>Font tieu de hoang gia cho Ruy-bang & Ten Popup (Palatino Linotype Bold — trung co fantasy).</summary>
        public static Font TitleFont
        {
            get
            {
                if (_titleFont == null) return Font;
                return _titleFont;
            }
            set { _titleFont = value; }
        }

        public static RectTransform MakeNode(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // layer UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>Dat anchor theo ti le 0..1 + padding (pixel canvas) vao trong.</summary>
        public static void Anchor(RectTransform rt, float minX, float minY, float maxX, float maxY,
            float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static void Stretch(RectTransform rt, float pad = 0f)
        {
            Anchor(rt, 0f, 0f, 1f, 1f, pad, pad, pad, pad);
        }

        /// <summary>Dat kich thuoc co dinh quanh diem anchor (ax, ay).</summary>
        public static void Place(RectTransform rt, float ax, float ay, float w, float h)
        {
            rt.anchorMin = new Vector2(ax, ay);
            rt.anchorMax = new Vector2(ax, ay);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = Vector2.zero;
        }

        public static RectTransform Zone(string name, Transform parent, float x0, float y0, float x1, float y1)
        {
            RectTransform rt = MakeNode(name, parent);
            Anchor(rt, x0, y0, x1, y1);
            return rt;
        }

        public static Image MakeImage(Transform parent, string name, Sprite sprite, Color color,
            Image.Type type = Image.Type.Simple, bool raycast = false)
        {
            RectTransform rt = MakeNode(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = type;
            img.raycastTarget = raycast;
            return img;
        }

        public static Text MakeText(Transform parent, string name, string text, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, bool outline = true, bool fit = true, bool useTitleFont = false)
        {
            RectTransform rt = MakeNode(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = useTitleFont ? TitleFont : Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.raycastTarget = false;
            t.supportRichText = false;
            if (fit)
            {
                t.resizeTextForBestFit = true;
                t.resizeTextMinSize = 12;
                t.resizeTextMaxSize = size;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.verticalOverflow = VerticalWrapMode.Truncate;
            }
            else
            {
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.verticalOverflow = VerticalWrapMode.Overflow;
            }
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.12f, 0.07f, 0.03f, 0.88f);
                o.effectDistance = new Vector2(1.6f, -1.6f);
            }
            return t;
        }

        /// <summary>Nut bam phang hien dai bo tron mem, chu trang sach khong vien den roi mat!</summary>
        public static Button MakeButton(Transform parent, string name, string label, Color color, int fontSize,
            out Text labelText)
        {
            Sprite sp = BevelButtonSprite != null ? BevelButtonSprite : PanelSprite;
            Image img = MakeImage(parent, name, sp, color, Image.Type.Sliced, true);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            // Nut con bam duoc = mau sang; nut da bam xong / het kha dung (interactable = false) = TOI ro rang
            var cb = btn.colors;
            cb.disabledColor = new Color(0.34f, 0.34f, 0.37f, 1f);
            btn.colors = cb;
            labelText = MakeText(img.transform, "Label", label, fontSize, Color.white, TextAnchor.MiddleCenter, false, true, true);
            labelText.fontStyle = FontStyle.Bold;
            Anchor(labelText.rectTransform, 0f, 0f, 1f, 1f, 8f, 7f, 8f, 5f);
            return btn;
        }

        /// <summary>Khung Popup Nau Ca Cao phang bo tron mem + Dai Ruy-Bang Xanh La Tuoi noi bat o dinh!</summary>
        public static Image MakeWoodPopup(Transform parent, float w, float h, string ribbonTitle, int titleSize, out Text titleText)
        {
            Sprite frameSp = WoodFrameSprite != null ? WoodFrameSprite : PanelSprite;
            Image panel = MakeImage(parent, "Panel", frameSp, Color.white, Image.Type.Sliced, true);
            Place(panel.rectTransform, 0.5f, 0.485f, w, h);

            // Dai Ruy-bang Xanh La Tuoi bo mem troi nhe tren dinh khung ca cao (chuan anh mau INVENTORY!)
            Sprite ribSp = RibbonBannerSprite != null ? RibbonBannerSprite : PanelSprite;
            Image ribbon = MakeImage(panel.transform, "TitleRibbon", ribSp, Color.white, Image.Type.Sliced, false);
            Anchor(ribbon.rectTransform, 0.14f, 0.920f, 0.86f, 1.045f);

            titleText = MakeText(ribbon.transform, "Title", ribbonTitle, titleSize, Color.white, TextAnchor.MiddleCenter, false, true, true);
            titleText.fontStyle = FontStyle.Bold;
            Anchor(titleText.rectTransform, 0.16f, 0.14f, 0.84f, 0.88f);
            return panel;
        }

        /// <summary>Nut dong X hinh tron nau ca cao gon sach o goc Tren-Phai khung!</summary>
        public static Button MakeCloseSeal(Transform parent, string name = "CloseSeal")
        {
            Sprite sealSp = CloseSealSprite != null ? CloseSealSprite : PanelSprite;
            Image img = MakeImage(parent, name, sealSp, Color.white, Image.Type.Simple, true);
            Place(img.rectTransform, 0.975f, 0.975f, 66f, 66f);
            img.preserveAspect = true;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            Text x = MakeText(img.transform, "X", "X", 28, Color.white, TextAnchor.MiddleCenter, false, false, true);
            x.fontStyle = FontStyle.Bold;
            Stretch(x.rectTransform);
            return btn;
        }

        /// <summary>Thanh tien do: nen go toi + fill (anchorMax.x = ti le) + chu o giua.</summary>
        public static RectTransform MakeBar(Sprite panel, Transform parent, string name, Color fillColor, int fontSize,
            out RectTransform fill, out Text label)
        {
            Sprite bgSp = DarkWoodInsetSprite != null ? DarkWoodInsetSprite : panel;
            Image bg = MakeImage(parent, name, bgSp, Color.white, Image.Type.Sliced);
            Image f = MakeImage(bg.transform, "Fill", panel, fillColor, Image.Type.Sliced);
            Anchor(f.rectTransform, 0f, 0f, 1f, 1f, 5f, 5f, 5f, 5f);
            fill = f.rectTransform;
            label = MakeText(bg.transform, "Label", string.Empty, fontSize, Color.white, TextAnchor.MiddleCenter, true, true, true);
            label.fontStyle = FontStyle.Bold;
            Stretch(label.rectTransform, 4f);
            return bg.rectTransform;
        }
    }
}
