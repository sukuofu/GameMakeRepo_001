using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace NovelMinigame.Novel
{
    /// <summary>
    /// 画面下部に固定されるテキストボックス形式のPresenter。
    /// Resources/UI/TextBox.png と Resources/UI/NameBox.png を自動適用する。
    /// </summary>
    public class StandardTextBoxPresenter : DialoguePresenter
    {
        [Header("テキストボックス")]
        [SerializeField] GameObject textBoxRoot;
        [SerializeField] Image textBoxImage;
        [SerializeField] Image nameBoxImage;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI dialogueText;

        void Start()
        {
            ApplyUiSprite(textBoxImage, "UI/TextBox");
            ApplyUiSprite(nameBoxImage, "UI/NameBox");
        }

        public override void Show(string character, string text, string position)
        {
            textBoxRoot.SetActive(true);
            nameText.text    = character;
            dialogueText.text = text;
        }

        public override void Hide()
        {
            textBoxRoot.SetActive(false);
        }

        void ApplyUiSprite(Image target, string path)
        {
            if (target == null) return;
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null) return;
            target.sprite = sprite;
            target.type   = Image.Type.Sliced;
        }
    }
}
