
// 作成した3種類のブロックを使ってワールドを生成するスクリプト

using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class BlockManager : MonoBehaviour
{
    public Transform blockParent;
    public GameObject blockPrefab_Grass;
    public GameObject blockPrefab_Stone;
    public GameObject blockPrefab_Wood;
    public const int MAP_WIDTH = 32;
    public const int MAP_HEIGHT = 32;
    private const int GENERATE_RATIO_GRASS = 90;

    void Start()
    {
        UnityEngine.Vector3 defaultPos = new UnityEngine.Vector3(0.0f, 0.0f, 0.0f);
        defaultPos.x = -(MAP_WIDTH / 2);
        defaultPos.z = -(MAP_HEIGHT / 2);


        // ここがワールドのブロックのパターンを生成するところ
        for (int i = 0; i < MAP_WIDTH; i++)
        {
            for (int j = 0; j < MAP_HEIGHT; j++)
            {
                UnityEngine.Vector3 pos = defaultPos;
                pos.x += i;
                pos.z += j;

                int rand = UnityEngine.Random.Range(0, 100);
                bool isGrass = false;
                if (rand < GENERATE_RATIO_GRASS)
                {
                    isGrass = true;
                }

                GameObject obj;
                if (isGrass)
                {
                    obj = Instantiate(blockPrefab_Grass, blockParent);
                }
                else
                {
                    obj = Instantiate(blockPrefab_Stone, blockParent);
                }
                obj.transform.position = pos;
            }
        }
    }

    void Update()
    {
    }
}