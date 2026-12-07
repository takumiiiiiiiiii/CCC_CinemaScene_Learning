using System;
using System.Collections.Generic;
using UnityEngine;

// ブロックの種類
public enum BlockType
{
    Grass,
    Stone,
    Wood
}

// 1つのブロックの情報
[Serializable]
public class BlockData
{
    public BlockType type;
    public Vector3 position;
    public Vector3 rotation;
    public Vector3 scale;
}

// 複数のブロックをまとめるクラス
[Serializable]
public class BlockDataList
{
    public List<BlockData> blocks = new List<BlockData>();
}