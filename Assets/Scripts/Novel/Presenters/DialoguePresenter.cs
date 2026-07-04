using UnityEngine;

namespace NovelMinigame.Novel
{
    /// <summary>
    /// セリフ表示の「見せ方」を定義する抽象基底。
    /// 差し替えたい場合はこれを継承して NovelUI の Presenter スロットに差し込む。
    /// </summary>
    public abstract class DialoguePresenter : MonoBehaviour
    {
        // キャラ立ち絵の位置アンカー（吹き出し系Presenterが位置計算に使う）
        [SerializeField] protected RectTransform anchorLeft;
        [SerializeField] protected RectTransform anchorCenter;
        [SerializeField] protected RectTransform anchorRight;

        public abstract void Show(string character, string text, string position);
        public abstract void Hide();

        protected RectTransform GetAnchor(string position) => position switch
        {
            "left"  => anchorLeft,
            "right" => anchorRight,
            _       => anchorCenter,
        };
    }
}
