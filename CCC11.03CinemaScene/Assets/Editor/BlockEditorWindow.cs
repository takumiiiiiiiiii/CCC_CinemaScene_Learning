
using UnityEngine;
using UnityEditor;
using System.IO;
using System;

public class BlockEditorWindow : EditorWindow
{
    private BlockSaveManager saveManager;

    // Unityメニューに登録
    [MenuItem("Window/Block Editor")]
    // ShowWindowメソッドを呼び出してウィンドウを表示
    public static void ShowWindow()
    {
        GetWindow<BlockEditorWindow>("Block Editor");
    }

    private void OnEnable()
    {
        // シーン内のBlockSaveManagerを取得
        saveManager = FindFirstObjectByType<BlockSaveManager>();
    }

    
    private void OnGUI()
    {
        //プレイ中のみ利用できるようにする
        if (!EditorApplication.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "Playモード中に使用してください。",
                MessageType.Info
            );
            return;
        }

        // BlockSaveManagerが未取得なら再取得
        if (saveManager == null && EditorApplication.isPlaying)
        {
            saveManager = FindFirstObjectByType<BlockSaveManager>();
        }

        // BlockEditorWindowのタイトル
        GUILayout.Label("Block Editor", EditorStyles.boldLabel);

        EditorGUILayout.Space(10);//スペース

        // BlockSaveManagerの設定
        saveManager = (BlockSaveManager)EditorGUILayout.ObjectField(
            "Save Manager",
            saveManager,
            typeof(BlockSaveManager),
            true
        );

        EditorGUILayout.Space(10);//スペース

        // Saveボタン
        if (GUILayout.Button("Save", GUILayout.Height(35)))
        {
            Save();
        }

        // Loadボタン
        if (GUILayout.Button("Load", GUILayout.Height(35)))
        {
            Load();
        }
    }

//保存するディレクトリのパスを返す(なかったら新しく作る)
    private string GetStageDataDirectory()
    {
        string path = Path.Combine(
            Application.dataPath,
            "StageData"
        );

        // フォルダがなければ作成
        Directory.CreateDirectory(path);

        return path;
    }
// 保存処理
    private void Save()
    {
        //saveManagerがNullの場合
        if (saveManager == null)
        {
            Debug.LogWarning("BlockSaveManager not found.");
            return;
        }

        //ファイル保存ダイアログを開く
        string path = EditorUtility.SaveFilePanel(
            "Save Block Data",
            GetStageDataDirectory(),//保存するディレクトリのパス
            "Stage_001",
            "json"
        );
        //パスに何も入っていなければ処理を抜ける
        if (string.IsNullOrEmpty(path))
        {
            return;
        }
        //ブロックを保存する
        saveManager.SaveBlocks(path);
    }


    // 読み込み処理
    private void Load()
    {
        //saveManagerがNullの場合
        if (saveManager == null)
        {
            Debug.LogWarning("BlockSaveManager not found.");
            return;
        }

        //ファイル保存ダイアログを開く
        string path = EditorUtility.OpenFilePanel(
            "Load Block Data",
            GetStageDataDirectory(),
            "json"
        );
        //パスに何も入っていなければ処理を抜ける
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        // 読み込み確認
        if (!EditorUtility.DisplayDialog(
            "Load Block Data",
            "現在配置されているブロックを削除して読み込みますか？",
            "Load",
            "Cancel"))
        {
            return;
        }
        //ブロックを読み込む
        saveManager.LoadBlocks(path);
    }
}
