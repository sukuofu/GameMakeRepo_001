using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using NovelMinigame.Core;

namespace NovelMinigame.Novel
{
    public class NovelManager : MonoBehaviour
    {
        [SerializeField] NovelUI ui;
        [SerializeField] DialoguePresenter[] registeredPresenters; // 名前で引けるPresenterリスト

        List<ScenarioLine> _lines = new();
        int _index;
        bool _waitingForInput;

        void Start()
        {
            var gm = GameManager.Instance;
            var fileName = (gm == null || string.IsNullOrEmpty(gm.NextScenarioFile))
                ? "chapter01"
                : gm.NextScenarioFile;

            LoadScenario(fileName);
            StartCoroutine(PlayRoutine());
        }

        void Update()
        {
            if (_waitingForInput &&
                (Mouse.current.leftButton.wasPressedThisFrame ||
                 Keyboard.current.spaceKey.wasPressedThisFrame))
            {
                _waitingForInput = false;
            }
        }

        void LoadScenario(string fileName)
        {
            var path = Path.Combine(Application.streamingAssetsPath, "Scenarios", fileName + ".csv");
            _lines.Clear();

            if (!File.Exists(path))
            {
                Debug.LogError($"シナリオファイルが見つかりません: {path}");
                return;
            }

            var rows = File.ReadAllLines(path, System.Text.Encoding.UTF8);
            // 1行目はヘッダーとしてスキップ
            for (int i = 1; i < rows.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(rows[i])) continue;
                var cols = rows[i].Split(',');
                _lines.Add(ScenarioLine.FromCsvRow(cols));
            }
        }

        IEnumerator PlayRoutine()
        {
            _index = 0;
            while (_index < _lines.Count)
            {
                var line = _lines[_index];

                switch (line.Type)
                {
                    case "dialogue":
                        ui.ShowDialogue(line.Character, line.Text, line.Expression, line.Position);
                        _waitingForInput = true;
                        yield return new WaitUntil(() => !_waitingForInput);
                        break;

                    case "background":
                        ui.ChangeBackground(line.Background);
                        break;

                    case "bgm":
                        ui.ChangeBgm(line.Bgm);
                        break;

                    case "presenter_change":
                        HandlePresenterChange(line.Text);
                        break;

                    case "scene_change":
                        HandleSceneChange(line.Text);
                        yield break;

                    case "end":
                        ui.HideAll();
                        yield break;
                }

                _index++;
            }
        }

        void HandlePresenterChange(string presenterName)
        {
            if (registeredPresenters == null) return;
            foreach (var p in registeredPresenters)
            {
                if (p != null && p.name == presenterName)
                {
                    ui.SwitchPresenter(p);
                    return;
                }
            }
            Debug.LogWarning($"Presenter が見つかりません: {presenterName}");
        }

        void HandleSceneChange(string target)
        {
            if (GameManager.Instance == null) return;

            // target例: "minigame:chapter01_after" や "illustration:illust_01:chapter01_after"
            var parts = target.Split(':');
            switch (parts[0])
            {
                case "minigame":
                    GameManager.Instance.GoToMinigame(parts.Length > 1 ? parts[1] : "");
                    break;
                case "illustration":
                    var key    = parts.Length > 1 ? parts[1] : "";
                    var ret    = parts.Length > 2 ? parts[2] : "";
                    GameManager.Instance.GoToIllustration(key, ret);
                    break;
                default:
                    GameManager.Instance.GoToNovel(parts[0]);
                    break;
            }
        }
    }
}
