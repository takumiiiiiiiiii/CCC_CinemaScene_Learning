
using System.IO;
using UnityEngine;

public class BlockSaveManager : MonoBehaviour
{
    [Header("Block Prefabs")]
    public GameObject blockPrefab_Grass;
    public GameObject blockPrefab_Stone;
    public GameObject blockPrefab_Wood;

    [Header("Block Parent")]
    public Transform blockParent;

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "stage.json");


    // JSONに保
    public void SaveBlocks()
    {
        BlockDataList dataList = new BlockDataList();

        // 親オブジェクト以下のBlockをすべて取得
        Block[] blocks = blockParent.GetComponentsInChildren<Block>();
        //blocks内のすべてのBlockでループ
        foreach (Block block in blocks)
        {
            BlockData data = new BlockData();
            //各情報を空のdataに書き込む
            data.type = block.blockType;
            data.position = block.transform.position;
            data.rotation = block.transform.eulerAngles;
            data.scale = block.transform.localScale;
            //データリストに追加
            dataList.blocks.Add(data);
        }

        // JSONに変換
        string json = JsonUtility.ToJson(dataList, true);

        // ファイルに書き込み
        File.WriteAllText(SavePath, json);

        Debug.Log("Save Complete : " + SavePath);
    }


    // JSONを読み込んで復元
    public void LoadBlocks()
    {
        //ファイルが存在するか確かめる
        if (!File.Exists(SavePath))
        {
            Debug.LogWarning("Save file not found.");
            return;
        }

        // JSON読み込み
        string json = File.ReadAllText(SavePath);

        BlockDataList dataList =
            JsonUtility.FromJson<BlockDataList>(json);

        if (dataList == null || dataList.blocks == null)
        {
            Debug.LogWarning("Invalid save data.");
            return;
        }

        // 現在のブロックを削除
        foreach (Transform child in blockParent)
        {
            Destroy(child.gameObject);
        }

        // 保存データからブロックを再生成
        foreach (BlockData data in dataList.blocks)
        {
            CreateBlock(data);
        }

        Debug.Log("Load Complete");
    }


    // 種類に応じてPrefabを生成
    private void CreateBlock(BlockData data)
    {
        GameObject prefab = null;
        //オブジェクトのタイプを切り替え
        switch (data.type)
        {
            case BlockType.Grass:
                prefab = blockPrefab_Grass;
                break;

            case BlockType.Stone:
                prefab = blockPrefab_Stone;
                break;

            case BlockType.Wood:
                prefab = blockPrefab_Wood;
                break;
        }
        //プレハブが空の場合
        if (prefab == null)
        {
            Debug.LogWarning("Prefab not found : " + data.type);
            return;
        }

        //プレハブを生成する
        GameObject obj = Instantiate(
            prefab,
            data.position,
            Quaternion.Euler(data.rotation),
            blockParent
        );
        //スケールを適用する
        obj.transform.localScale = data.scale;

        //ブロックタイプを設定する
        Block block = obj.GetComponent<Block>();
        if (block != null)
        {
            block.blockType = data.type;
        }
    }
}
