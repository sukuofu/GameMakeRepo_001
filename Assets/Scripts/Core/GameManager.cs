using UnityEngine;
using UnityEngine.SceneManagement;

namespace NovelMinigame.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        // 次シーンへ渡す情報
        public string NextScenarioFile { get; private set; }
        public string ReturnSceneAfterMinigame { get; private set; }

        void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ノベルシーンへ遷移
        public void GoToNovel(string scenarioFileName)
        {
            NextScenarioFile = scenarioFileName;
            SceneManager.LoadScene("NovelScene");
        }

        // ミニゲームシーンへ遷移（終了後にどのノベルに戻るか指定）
        public void GoToMinigame(string returnScenarioFileName)
        {
            ReturnSceneAfterMinigame = returnScenarioFileName;
            SceneManager.LoadScene("MinigameScene");
        }

        // イラスト閲覧シーンへ遷移
        public void GoToIllustration(string illustrationKey, string returnScenarioFileName)
        {
            ReturnSceneAfterMinigame = returnScenarioFileName;
            PlayerPrefs.SetString("IllustrationKey", illustrationKey);
            SceneManager.LoadScene("IllustrationScene");
        }
    }
}
