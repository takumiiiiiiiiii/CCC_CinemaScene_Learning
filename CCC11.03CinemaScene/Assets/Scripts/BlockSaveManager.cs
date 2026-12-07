
using System.IO;
using UnityEngine;

public class BlockSaveManager : MonoBehaviour
{
    // ブロックの種類に応じたPrefabを設定する
    [Header("Block Prefabs")]
    public GameObject blockPrefab_Grass;
    public GameObject blockPrefab_Stone;
    public GameObject blockPrefab_Wood;
    // 親オブジェクトのTransformを設定する
    [Header("Block Parent")]

    public Transform blockParent;

    // json保存をする
    public void SaveBlocks(string path)
    {
       //データのリストを作る
        BlockDataList dataList = new BlockDataList();
        // 親オブジェクト以下のBlockをすべて取得
        Block[] blocks = blockParent.GetComponentsInChildren<Block>();
        //blocks内のすべてのBlockでループ
        foreach (Block block in blocks)
        {
            //各情報を空のdataに書き込む
            BlockData data = new BlockData();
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
        File.WriteAllText(path, json);

        Debug.Log("Save Complete : " + path);
    }


    // JSON読み込み
    public void LoadBlocks(string path)
    {
        // ファイルが存在するか確かめる
        if (!File.Exists(path))
        {
            Debug.LogWarning("Save file not found.");
            return;
        }
        // JSON読み込み
        string json = File.ReadAllText(path);
        // JSONをBlockDataList形式に変換
        BlockDataList dataList =
            JsonUtility.FromJson<BlockDataList>(json);
        // データが正しいか確認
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

        // ブロックを復元
        foreach (BlockData data in dataList.blocks)
        {
            CreateBlock(data);
        }

        Debug.Log("Load Complete : " + path);
    }

    // ブロックを生成する
    private void CreateBlock(BlockData data)
    {
        
        GameObject prefab = null;
        // 種類に応じてPrefabを選択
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
        // Prefabが見つからない場合は警告を出す
        if (prefab == null)
        {
            Debug.LogWarning("Prefab not found : " + data.type);
            return;
        }
        // プレハブを生成
        GameObject obj = Instantiate(
            prefab,
            data.position,
            Quaternion.Euler(data.rotation),
            blockParent
        );
        // スケールを設定
        obj.transform.localScale = data.scale;
        
        // Blockコンポーネントを取得
        Block block = obj.GetComponent<Block>();
        // Blockコンポーネントが存在する場合は種類を設定
        if (block != null)
        {
            block.blockType = data.type;
        }
    }
}
