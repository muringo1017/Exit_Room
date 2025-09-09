using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockControl : MonoBehaviour
{
    public Block.iPosition i_pos;
    public BlockRoot block_root;

    public bool isWall = false;
    public bool visited = false;
    public BlockControl parent = null;

    

    private void Start()
    {
        CreateSides(); // 자동으로 빗변 충돌기 생성
    }

    public void setMap(Block.Map map)
    {
        isWall = (map == Block.Map.WALL);

        Renderer renderer = GetComponent<Renderer>();
        if (renderer == null) return;

        switch (map)
        {
            case Block.Map.WALL:
                renderer.material.color = Color.black;
                break;
            case Block.Map.ROAD:
                renderer.material.color = Color.white;
                break;
        }
    }

    public void setPathColor()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.yellow;
        }
    }

    private void CreateSides()
    {
        float offset = Block.COLLISION_SIZE / 10.0f; // 중심에서 살짝 바깥쪽
        float size = Block.COLLISION_SIZE * 0.2f;

        CreateSide("Side_A", SideTrigger.SideType.A, 1, new Vector3(0, 0, offset), new Vector2Int(0, 1), new Vector3(4.0f, 2.0f, size));
        CreateSide("Side_B", SideTrigger.SideType.B, 1, new Vector3(offset, 0, 0), new Vector2Int(1, 0), new Vector3(size, 2.0f, 4.0f));
        CreateSide("Side_C", SideTrigger.SideType.C, 1, new Vector3(0, 0, -offset), new Vector2Int(0, -1), new Vector3(4.0f, 2.0f, size));
        CreateSide("Side_D", SideTrigger.SideType.D, 1, new Vector3(-offset, 0, 0), new Vector2Int(-1, 0), new Vector3(size, 2.0f, 4.0f));
    }


    public AudioSource audio;
    public AudioClip clip1;
    public AudioClip clip2;

    private void CreateSide(string name, SideTrigger.SideType type, int value, Vector3 localPos, Vector2Int dir, Vector3 colliderSize)
    {
        GameObject side = new GameObject(name);
        side.transform.parent = this.transform;
        side.transform.localPosition = localPos;

        BoxCollider col = side.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = colliderSize;

        MeshRenderer render = side.AddComponent<MeshRenderer>();
         

        SideTrigger trigger = side.AddComponent<SideTrigger>();
        trigger.type = type;
        trigger.value = value;
        trigger.direction = dir;

        trigger.audio = this.audio; // 상위 오브젝트의 AudioSource
        trigger.clip1 = this.clip1;
        trigger.clip2 = this.clip2;
    }
    
 
}
