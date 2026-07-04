using UnityEngine;
using UnityEngine.UI;

namespace NovelMinigame.Novel
{
    public class NovelUI : MonoBehaviour
    {
        [Header("Presenter（差し替え可）")]
        [SerializeField] DialoguePresenter presenter;

        [Header("背景")]
        [SerializeField] Image backgroundImage;

        [Header("キャラクター立ち絵")]
        [SerializeField] Image charLeft;
        [SerializeField] Image charCenter;
        [SerializeField] Image charRight;

        [Header("BGM")]
        [SerializeField] AudioSource bgmSource;

        public void ShowDialogue(string character, string text, string expression, string position)
        {
            var sprite = LoadSprite($"Characters/{character}/{expression}");
            if (sprite != null)
                SetCharSprite(position, sprite);

            presenter.Show(character, text, position);
        }

        public void ChangeBackground(string key)
        {
            var sprite = LoadSprite($"Backgrounds/{key}");
            if (sprite != null)
                backgroundImage.sprite = sprite;
        }

        public void ChangeBgm(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                bgmSource.Stop();
                return;
            }
            var clip = Resources.Load<AudioClip>($"BGM/{key}");
            if (clip == null) return;
            bgmSource.clip = clip;
            bgmSource.loop = true;
            bgmSource.Play();
        }

        // CSVの presenter_change コマンドで呼び出す
        public void SwitchPresenter(DialoguePresenter next)
        {
            presenter.Hide();
            presenter = next;
        }

        public void HideAll()
        {
            presenter.Hide();
            charLeft.gameObject.SetActive(false);
            charCenter.gameObject.SetActive(false);
            charRight.gameObject.SetActive(false);
        }

        Sprite LoadSprite(string path)
        {
            var sprite = Resources.Load<Sprite>(path);
            if (sprite == null)
                Debug.LogWarning($"スプライトが見つかりません: {path}");
            return sprite;
        }

        void SetCharSprite(string position, Sprite sprite)
        {
            Image target = position switch
            {
                "left"  => charLeft,
                "right" => charRight,
                _       => charCenter,
            };
            target.gameObject.SetActive(true);
            target.sprite = sprite;
        }
    }
}
