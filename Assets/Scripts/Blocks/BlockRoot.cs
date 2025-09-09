using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockRoot : MonoBehaviour
{
    public GameObject BlockPrefab = null;
    public BlockControl[,] blocks;
    public GameObject originObject;

    public void initialSetUp()
    {
        while (!TryGenerateMapAndFindPath())
        {
            Debug.Log("경로 없음! 다시 생성 중...");
        }
    }

    private bool TryGenerateMapAndFindPath()
    {
        // 기존 블록 삭제
        if (blocks != null)
        {
            foreach (var b in blocks)
            {
                if (b != null) Destroy(b.gameObject);
            }
        }

        blocks = new BlockControl[Block.BLOCK_NUM_X, Block.BLOCK_NUM_Z];
        
        

        for (int z = 0; z < Block.BLOCK_NUM_Z; z++)
        {
            for (int x = 0; x < Block.BLOCK_NUM_X; x++)
            {
                GameObject game_object = Instantiate(this.BlockPrefab);
                game_object.SetActive(false);
                BlockControl block = game_object.GetComponent<BlockControl>();
                blocks[x, z] = block;

                block.i_pos.x = x;
                block.i_pos.z = z;
                block.block_root = this;

                block.transform.position = calcBlockPosition(block.i_pos);

                int value = Random.Range(0, 2); // 0 = 벽, 1 = 길
                block.setMap((Block.Map)value);
                block.name = $"block({x},{z})";

                if (block.isWall)
                {
                    block.transform.localScale = new Vector3(4, 2, 4);
                }
             
            }
        }

        return FindPathBFS(); // BFS 성공 시 true
    }

    private bool FindPathBFS()
    {
        int[] dx = { 0, 0, -1, 1 };
        int[] dz = { -1, 1, 0, 0 };

        Queue<BlockControl> queue = new Queue<BlockControl>();

        foreach (var b in blocks)
        {
            b.visited = false;
            b.parent = null;
        }

        BlockControl start = blocks[0, 0];

        if (start.isWall) return false;

        start.visited = true;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            BlockControl current = queue.Dequeue();

            if (current.i_pos.x == Block.BLOCK_NUM_X - 1 &&
                current.i_pos.z == Block.BLOCK_NUM_Z - 1)
            {
        
                return true;
            }

            for (int i = 0; i < 4; i++)
            {
                int nx = current.i_pos.x + dx[i];
                int nz = current.i_pos.z + dz[i];

                if (nx < 0 || nz < 0 || nx >= Block.BLOCK_NUM_X || nz >= Block.BLOCK_NUM_Z)
                    continue;

                BlockControl next = blocks[nx, nz];
                if (!next.visited && !next.isWall)
                {
                    next.visited = true;
                    next.parent = current;
                    queue.Enqueue(next);
                }
            }
        }

        return false;
    }

    void Update()
    {
        OnAllObejct();
    }

    public Vector3 calcBlockPosition(Block.iPosition i_pos)
    {
        Vector3 origin = this.transform.position; // BlockRoot 위치를 기준으로 함
        origin.x += i_pos.x * Block.COLLISION_SIZE;
        origin.z += i_pos.z * Block.COLLISION_SIZE;
        return origin;
    }
    public void DeactivateBlock(int x, int z)
    {
        if (x >= 0 && z >= 0 && x < Block.BLOCK_NUM_X && z < Block.BLOCK_NUM_Z)
        {
            var block = blocks[x, z];
            if (block != null)
            {
                block.gameObject.SetActive(false);
            }
        }
    }

    public void ActivateBlock(int x, int z)
    {
        if (x >= 0 && z >= 0 && x < Block.BLOCK_NUM_X && z < Block.BLOCK_NUM_Z)
        {
            var block = blocks[x, z];
            if (block != null)
            {
                block.gameObject.SetActive(true);
            }
        }
    }

    public void OnAllObejct()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            for (int z = 0; z < Block.BLOCK_NUM_Z; z++)
            {
                for (int x = 0; x < Block.BLOCK_NUM_X; x++)
                {
                    var block = blocks[x, z];
                    if (block != null)
                    {
                        block.gameObject.SetActive(true);
                    }
                }
            }

            Debug.Log("[BlockRoot] 모든 블럭 활성화됨!");
        }
    }
}
