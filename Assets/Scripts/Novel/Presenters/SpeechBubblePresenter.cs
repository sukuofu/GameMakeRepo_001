using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace NovelMinigame.Novel
{
    /// <summary>
    /// キャラクターの近くに吹き出しを表示するPresenter。
    /// 吹き出し画像は Resources/UI/SpeechBubble.png（9スライス）を使用。
    /// </summary>
    public class SpeechBubblePresenter : DialoguePresenter
    {
        [Header("吹き出し")]
        [SerializeField] RectTransform bubbleRoot;
        [SerializeField] Image bubbleImage;
        [SerializeField] TextMeshProUGUI bubbleText;

        [Header("オフセット（キャラ頭上からの距離）")]
        [SerializeField] Vector2 offset = new Vector2(0, 80);

        void Start()
        {
            var sprite = Resources.Load<Sprite>("UI/SpeechBubble");
            if (sprite != null)
            {
                bubbleImage.sprite = sprite;
                bubbleImage.type   = Image.Type.Sliced;
            }
            bubbleRoot.gameObject.SetActive(false);
        }

        public override void Show(string character, string text, string position)
        {
            bubbleRoot.gameObject.SetActive(true);
            bubbleText.text = text;

            // アンカーが設定されていればキャラの頭上に配置
            var anchor = GetAnchor(position);
            if (anchor != null)
                bubbleRoot.anchoredPosition = anchor.anchoredPosition + offset;
        }

        public override void Hide()
        {
            bubbleRoot.gameObject.SetActive(false);
        }
    }
}
