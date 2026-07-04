using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

namespace NovelMinigame.Editor
{
    public static class SceneBuilder
    {
        [MenuItem("NovelMinigame/Build NovelScene")]
        public static void BuildNovelScene()
        {
            // 新規シーン作成
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // --- カメラ ---
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camGo.tag = "MainCamera";

            // --- Canvas ---
            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            // --- 背景 ---
            var bgGo = CreateImage(canvasGo, "Background", Color.black);
            var bgRect = bgGo.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            // --- キャラ立ち絵 ---
            var charLeft   = CreateCharImage(canvasGo, "CharLeft",   new Vector2(-500, 0));
            var charCenter = CreateCharImage(canvasGo, "CharCenter",  new Vector2(0,    0));
            var charRight  = CreateCharImage(canvasGo, "CharRight",   new Vector2(500,  0));
            charLeft.SetActive(false);
            charCenter.SetActive(false);
            charRight.SetActive(false);

            // --- テキストボックス ---
            var textBox = new GameObject("TextBox");
            textBox.transform.SetParent(canvasGo.transform, false);
            var textBoxImg = textBox.AddComponent<Image>();
            textBoxImg.color = new Color(0, 0, 0, 0.75f);
            var tbRect = textBox.GetComponent<RectTransform>();
            tbRect.anchorMin = new Vector2(0f, 0f);
            tbRect.anchorMax = new Vector2(1f, 0f);
            tbRect.pivot     = new Vector2(0.5f, 0f);
            tbRect.anchoredPosition = new Vector2(0, 20);
            tbRect.sizeDelta = new Vector2(-40, 280);

            // キャラ名ボックス（背景 + テキスト）
            var nameBoxGo = new GameObject("NameBox");
            nameBoxGo.transform.SetParent(textBox.transform, false);
            var nameBoxImg = nameBoxGo.AddComponent<Image>();
            nameBoxImg.color = new Color(0f, 0f, 0f, 0.85f);
            var nameBoxRect = nameBoxGo.GetComponent<RectTransform>();
            nameBoxRect.anchorMin = new Vector2(0, 1);
            nameBoxRect.anchorMax = new Vector2(0, 1);
            nameBoxRect.pivot     = new Vector2(0, 1);
            nameBoxRect.anchoredPosition = new Vector2(20, 46);
            nameBoxRect.sizeDelta = new Vector2(280, 52);

            var nameGo = new GameObject("NameText");
            nameGo.transform.SetParent(nameBoxGo.transform, false);
            var nameTmp = nameGo.AddComponent<TextMeshProUGUI>();
            nameTmp.text = "キャラ名";
            nameTmp.fontSize = 30;
            nameTmp.color = Color.white;
            nameTmp.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
            var nameRect = nameGo.GetComponent<RectTransform>();
            nameRect.anchorMin = Vector2.zero;
            nameRect.anchorMax = Vector2.one;
            nameRect.offsetMin = new Vector2(12, 4);
            nameRect.offsetMax = new Vector2(-12, -4);

            // セリフテキスト
            var dialogueGo = new GameObject("DialogueText");
            dialogueGo.transform.SetParent(textBox.transform, false);
            var dialogueTmp = dialogueGo.AddComponent<TextMeshProUGUI>();
            dialogueTmp.text = "ここにセリフが入ります。";
            dialogueTmp.fontSize = 28;
            dialogueTmp.color = Color.white;
            var dRect = dialogueGo.GetComponent<RectTransform>();
            dRect.anchorMin = Vector2.zero;
            dRect.anchorMax = Vector2.one;
            dRect.offsetMin = new Vector2(20, 20);
            dRect.offsetMax = new Vector2(-20, -20);

            // --- EventSystem ---
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // --- NovelManager GameObject ---
            var managerGo = new GameObject("NovelManager");
            var novelUI = managerGo.AddComponent<NovelMinigame.Novel.NovelUI>();

            // AudioSource for BGM
            var audioSource = managerGo.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            // StandardTextBoxPresenter を同じ GameObject に追加
            var stdPresenter = managerGo.AddComponent<NovelMinigame.Novel.StandardTextBoxPresenter>();
            var soStd = new SerializedObject(stdPresenter);
            soStd.FindProperty("textBoxRoot").objectReferenceValue  = textBox;
            soStd.FindProperty("textBoxImage").objectReferenceValue = textBoxImg;
            soStd.FindProperty("nameBoxImage").objectReferenceValue = nameBoxImg;
            soStd.FindProperty("nameText").objectReferenceValue     = nameTmp;
            soStd.FindProperty("dialogueText").objectReferenceValue = dialogueTmp;
            soStd.FindProperty("anchorLeft").objectReferenceValue   = charLeft.GetComponent<RectTransform>();
            soStd.FindProperty("anchorCenter").objectReferenceValue = charCenter.GetComponent<RectTransform>();
            soStd.FindProperty("anchorRight").objectReferenceValue  = charRight.GetComponent<RectTransform>();
            soStd.ApplyModifiedProperties();

            // NovelUI のフィールドをセット
            var soUI = new SerializedObject(novelUI);
            soUI.FindProperty("presenter").objectReferenceValue       = stdPresenter;
            soUI.FindProperty("backgroundImage").objectReferenceValue = bgGo.GetComponent<Image>();
            soUI.FindProperty("charLeft").objectReferenceValue        = charLeft.GetComponent<Image>();
            soUI.FindProperty("charCenter").objectReferenceValue      = charCenter.GetComponent<Image>();
            soUI.FindProperty("charRight").objectReferenceValue       = charRight.GetComponent<Image>();
            soUI.FindProperty("bgmSource").objectReferenceValue       = audioSource;
            soUI.ApplyModifiedProperties();

            var novelMgr = managerGo.AddComponent<NovelMinigame.Novel.NovelManager>();
            var soMgr = new SerializedObject(novelMgr);
            soMgr.FindProperty("ui").objectReferenceValue = novelUI;
            soMgr.ApplyModifiedProperties();

            // --- GameManager GameObject ---
            var gmGo = new GameObject("GameManager");
            gmGo.AddComponent<NovelMinigame.Core.GameManager>();

            // シーン保存
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/NovelScene.unity");
            Debug.Log("NovelScene を作成・保存しました: Assets/Scenes/NovelScene.unity");
        }

        static GameObject CreateImage(GameObject parent, string name, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        static GameObject CreateCharImage(GameObject parent, string name, Vector2 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var img = go.AddComponent<Image>();
            img.color = Color.white;
            img.preserveAspect = true;
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(500, 700);
            return go;
        }

    }
}
