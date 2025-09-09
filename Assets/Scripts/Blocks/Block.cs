using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block
{
    public static float COLLISION_SIZE = 4.0f;

    public struct iPosition
    {
        // 그리드에서의 좌표를 나타내는 구조체
        public int x;
        // X 좌표
        public int z;
        // z 좌표
    }
    public enum Map
    {
        // 블록
        NONE = -1,
        WALL = 0, 
        ROAD,
        NUM

    };

    public static int BLOCK_NUM_X = 5; // 블록을 배치할 수 있는 X방향 최대수
    public static int BLOCK_NUM_Z = 5;
}
