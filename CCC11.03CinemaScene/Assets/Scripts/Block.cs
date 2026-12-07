using System.Diagnostics;
using System.Numerics;
using UnityEngine;

public class Block : MonoBehaviour
{
    public BlockType blockType;    
    public Transform blockParent;
    public GameObject blockPrefab_Grass;
    public GameObject blockPrefab_Stone;
    public GameObject blockPrefab_Wood;

    private Renderer cubeRenderer;
    private Color originalColor;
    private Collider blockCollider;
    

    void Awake()
    {
        cubeRenderer = GetComponent<Renderer>();
        originalColor = cubeRenderer.material.color;
        blockCollider = GetComponent<Collider>();
    }

    private void OnMouseOver()
    {
        cubeRenderer.material.color = Color.red;
        if (Input.GetMouseButtonDown(1))
        {
            Destroy(this.gameObject);
            
        }
    }

    //マウスカーソルがSphereの上から離れた時の処理
    private void OnMouseExit()
    {
        cubeRenderer.material.color = originalColor;
        
    }

    private void OnMouseDown()
    {
        // 左クリックでBlock_Woodを生成
        UnityEngine.Debug.Log("OnMouseDown");
        //CreateCube(blockPrefab_Wood);
        // カメラからマウス位置に向けてRayを飛ばす
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        // このブロックのColliderに当たった位置・法線を取得
        if (blockCollider.Raycast(ray, out RaycastHit hit, 1000f))
        {
            // 法線方向に1マス移動した位置を設置場所にする
            UnityEngine.Vector3 spawnPosition = transform.position + hit.normal;

            UnityEngine.Debug.Log("Normal : " + hit.normal);
            UnityEngine.Debug.Log("SpawnPosition : " + spawnPosition);

            // 1のキーが押されている時に左クリックでBlock_Woodを生成
            if (Input.GetKey(KeyCode.Alpha1))
            {
                CreateCube(blockPrefab_Grass,spawnPosition,BlockType.Grass);
            }
            // 2のキーが押されている時に左クリックでBlock_Woodを生成
            if (Input.GetKey(KeyCode.Alpha2))
            {
                CreateCube(blockPrefab_Stone, spawnPosition,BlockType.Stone);
            }
            // 3のキーが押されている時に左クリックでBlock_Woodを生成
            if (Input.GetKey(KeyCode.Alpha3))
            {
                CreateCube(blockPrefab_Wood, spawnPosition,BlockType.Wood);
            }
        }
    }

    void CreateCube(GameObject prefab, UnityEngine.Vector3 spawnPosition,BlockType type)
    {
        if (cubeRenderer != null)
        {
            cubeRenderer.material.color = originalColor;
        }
        GameObject obj = Instantiate(
            prefab,
            spawnPosition,
            UnityEngine.Quaternion.identity,
            transform.parent
        );

        // 生成したブロックの種類を設定
        Block block = obj.GetComponent<Block>();

        if (block != null)
        {
            block.blockType = type;
        }
    }
}
