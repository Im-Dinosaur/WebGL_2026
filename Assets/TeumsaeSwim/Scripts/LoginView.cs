using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TeumsaeSwim
{
    public sealed class LoginView : MonoBehaviour
    {
        [SerializeField] private Font koreanFont;
        [SerializeField] private SwimArt homeArt;
        [SerializeField] private Sprite homeBackground;
        [SerializeField] private Sprite titleLogo;
        private GameUIIconComponent soundIcon;
        private bool muted;
        private Text status;
        private AuthManager auth;

        private void Start()
        {
            auth = AuthManager.Instance;
            auth.StatusChanged += SetStatus;
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var events = new GameObject("Login input", typeof(EventSystem), typeof(InputSystemUIInputModule));
                events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            if (homeArt != null && homeBackground != null && titleLogo != null)
            {
                BuildOceanLogin();
                return;
            }
            BuildFallback();
        }

        private void BuildOceanLogin()
        {
            var theme = gameObject.AddComponent<GameUIStyleComponent>();
            theme.setHomeArt(homeBackground, titleLogo);
            theme.initialize(homeArt);
            RectTransform root = theme.sheet(theme.screen("Home", true), "Guest login layout");
            theme.logo(root, new Vector2(0, 318), new Vector2(405, 132));
            theme.text(root, "숨고, 헤엄쳐 탈출해요", new Vector2(0, 233), new Vector2(400, 32), 23,
                GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);

            // Same saved mute preference that GameAudioComponent reads when play begins.
            muted = PlayerPrefs.GetInt("teumsae.muted", 0) == 1;
            Button sound = theme.button(root, "", new Vector2(195, 395), new Vector2(46, 46), ToggleMute);
            sound.GetComponent<Image>().color = new Color32(161, 232, 226, 255);
            sound.targetGraphic.color = new Color32(13, 46, 66, 255);
            soundIcon = theme.icon(sound.GetComponent<RectTransform>(), muted ? SwimUIIcon.Muted : SwimUIIcon.Sound,
                new Vector2(0, 1), 24, GameUIStyleComponent.cream);

            RectTransform panel = theme.card(root, "Guest login panel", new Vector2(0, -157), new Vector2(410, 188),
                new Color32(8, 34, 57, 237), new Color32(101, 241, 226, 230)).rectTransform;
            Button guest = theme.button(panel, "게스트 로그인", new Vector2(0, 11), new Vector2(372, 74), auth.GuestLogin, true, 30);
            guest.GetComponent<Image>().color = new Color32(255, 220, 125, 255);
            guest.transform.Find("Face").GetComponent<Image>().color = new Color32(187, 106, 24, 255);
            guest.targetGraphic.color = new Color32(255, 183, 62, 255);
            guest.GetComponentInChildren<Text>().color = new Color32(55, 26, 8, 255);
            Image shine = theme.picture(guest.targetGraphic.rectTransform, "Amber highlight", "pill", new Vector2(0, 26),
                new Vector2(308, 3), new Color32(255, 226, 134, 212));
            shine.transform.SetAsFirstSibling();
            status = theme.text(panel, "같은 브라우저에서는 같은 손님으로 로그인해요.", new Vector2(0, -54),
                new Vector2(375, 46), 15, GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
        }

        private void ToggleMute()
        {
            muted = !muted;
            PlayerPrefs.SetInt("teumsae.muted", muted ? 1 : 0);
            PlayerPrefs.Save();
            soundIcon.configure(muted ? SwimUIIcon.Muted : SwimUIIcon.Sound, GameUIStyleComponent.cream);
        }

        private void BuildFallback()
        {
            var root = new GameObject("Login Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480, 854);
            scaler.matchWidthOrHeight = .5f;
            var bg = MakeRect(root.transform, "Background", Vector2.zero, new Vector2(480, 854));
            bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one; bg.offsetMin = bg.offsetMax = Vector2.zero;
            bg.gameObject.AddComponent<Image>().color = new Color32(10, 42, 61, 255);
            MakeText(root.transform, "숨바꼬기", new Vector2(0, 155), 38, new Color32(255, 242, 203, 255));
            MakeText(root.transform, "작은 물고기의 바닷속 탈출", new Vector2(0, 100), 19, new Color32(164, 205, 208, 255));
            var buttonRect = MakeRect(root.transform, "Guest login", new Vector2(0, -10), new Vector2(340, 68));
            var image = buttonRect.gameObject.AddComponent<Image>();
            image.color = new Color32(255, 177, 93, 255);
            var button = buttonRect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(auth.GuestLogin);
            var caption = MakeText(buttonRect, "게스트 로그인", Vector2.zero, 24, new Color32(22, 54, 65, 255));
            caption.raycastTarget = false;
            status = MakeText(root.transform, "같은 브라우저에서는 같은 손님으로 로그인해요.", new Vector2(0, -90), 15, Color.white);
        }

        private void SetStatus(string message) { if (status != null) status.text = message; }
        private void OnDestroy() { if (auth != null) auth.StatusChanged -= SetStatus; }

        private static RectTransform MakeRect(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            var rt = obj.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f);
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        private Text MakeText(Transform parent, string value, Vector2 pos, int size, Color color)
        {
            var rt = MakeRect(parent, value, pos, new Vector2(440, 60));
            var label = rt.gameObject.AddComponent<Text>();
            label.font = koreanFont;
            label.text = value;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }
    }
}
