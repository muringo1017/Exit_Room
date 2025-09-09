using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemRoot : MonoBehaviour
{
    public GameObject APrefab = null; // Prefab 'Iron'
    public GameObject BPrefab = null; // Prefab 'Plant'
    public GameObject CPrefab = null; // Prefab 'Apple'
    public GameObject DPrefab = null; // Prefab 'Apple'
    protected List<Vector3> respawn_points; // 출현 지점 List.
    public float step_timer = 0.0f;
    public static float RESPAWN_TIME_A = 8.0f; // 사과 출현 시간 상수.
    public static float RESPAWN_TIME_B = 10.0f; // 철광석 출현 시간 상수.
    public static float RESPAWN_TIME_C = 8.0f; // 식물 출현 시간 상수.
    public static float RESPAWN_TIME_D = 12.0f; // 식물 출현 시간 상수.
    private float respawn_timer_A = 0.0f; // 사과의 출현 시간.
    private float respawn_timer_B = 0.0f; // 철광석의 출현 시간.
    private float respawn_timer_C = 0.0f; // 식물의 출현 시간.
    private float respawn_timer_D = 0.0f; // 식물의 출현 시간.

    public void respawnA()
    {
        // 철광석 프리팹을 인스턴스화.
        GameObject go = GameObject.Instantiate(this.APrefab) as GameObject;
        // 철광석의 출현 포인트를 취득.
        Vector3 pos = GameObject.Find("RespawnA").transform.position;
        // 출현 위치를 조정.
        pos.y = 1.0f;
        pos.x += Random.Range(-1.0f, 1.0f);
        pos.z += Random.Range(-1.0f, 1.0f);
        // 철광석의 위치를 이동.
        go.transform.position = pos;
    }
    // 사과를 출현시킨다.
    public void respawnB()
    {
        // 사과 프리팹을 인스턴스화.
        GameObject go = GameObject.Instantiate(this.BPrefab) as GameObject;
        // 사과의 출현 포인트를 취득.
        Vector3 pos = GameObject.Find("RespawnB").transform.position;
        // 출현 위치를 조정.
        pos.y = 1.0f;
        pos.x += Random.Range(-1.0f, 1.0f);
        pos.z += Random.Range(-1.0f, 1.0f);
        // 사과의 위치를 이동.
        go.transform.position = pos;
    }

    public void respawnC()
    {
        // 사과 프리팹을 인스턴스화.
        GameObject go = GameObject.Instantiate(this.CPrefab) as GameObject;
        // 사과의 출현 포인트를 취득.
        Vector3 pos = GameObject.Find("RespawnC").transform.position;
        // 출현 위치를 조정.
        pos.y = 1.0f;
        pos.x += Random.Range(-1.0f, 1.0f);
        pos.z += Random.Range(-1.0f, 1.0f);
        // 사과의 위치를 이동.
        go.transform.position = pos;
    }

    public void respawnD()
    {
        // 사과 프리팹을 인스턴스화.
        GameObject go = GameObject.Instantiate(this.DPrefab) as GameObject;
        // 사과의 출현 포인트를 취득.
        Vector3 pos = GameObject.Find("RespawnD").transform.position;
        // 출현 위치를 조정.
        pos.y = 1.0f;
        pos.x += Random.Range(-1.0f, 1.0f);
        pos.z += Random.Range(-1.0f, 1.0f);
        // 사과의 위치를 이동.
        go.transform.position = pos;
    }
    void Start()
    {
        // 메모리 영역 확보.
        this.respawn_points = new List<Vector3>();
        // "PlantRespawn" 태그가 붙은 모든 오브젝트를 배열에 저장.
        GameObject[] respawns =
        GameObject.FindGameObjectsWithTag("TypeRespawn");

        // 배열 respawns 내의 개개의 GameObject를 순서래도 처리한다.
        foreach (GameObject go in respawns)
        {
            
            
            // 출현 포인트 List에 위치 정보를 추가.
            this.respawn_points.Add(go.transform.position);
        }


        this.respawnA(); // 철광석을 하나 생성.
        this.respawnB(); // 식물을 하나 생성.
        this.respawnC(); // 식물을 하나 생성.
        this.respawnD(); // 식물을 하나 생성.
    }

    void Update()
    {
        respawn_timer_A += Time.deltaTime;
        respawn_timer_B += Time.deltaTime;
        respawn_timer_C += Time.deltaTime;
        respawn_timer_D += Time.deltaTime;

        if (respawn_timer_A > RESPAWN_TIME_A)
        {
            respawn_timer_A = 0.0f;
            this.respawnA(); // 사과를 출현시킨다.
        }
        if (respawn_timer_B > RESPAWN_TIME_B)
        {
            respawn_timer_B = 0.0f;
            this.respawnB(); // 철광석을 출현시킨다.
        }
        if (respawn_timer_C > RESPAWN_TIME_C)
        {
            respawn_timer_C = 0.0f;
            this.respawnC(); // 철광석을 출현시킨다.
        }
        if (respawn_timer_D > RESPAWN_TIME_D)
        {
            respawn_timer_D = 0.0f;
            this.respawnD(); // 철광석을 출현시킨다.
        }
    }
}
