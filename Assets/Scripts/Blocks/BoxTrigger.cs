using System.Collections;
using UnityEngine;

public class BoxTrigger : MonoBehaviour
{
    public enum SideType { A, B, C, D }

    public int xIndex;                   // 박스의 X 좌표 인덱스
    public BlockRoot blockRoot;         // BlockRoot 연결
    public SideType requiredType;       // 필요한 자원 타입 (A, B, C, D)
    public int requiredValue = 1;       // 필요한 자원 양

    private Coroutine activationCoroutine;



    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        if (activationCoroutine == null)
            activationCoroutine = StartCoroutine(ActivateAfterDelay(player, 1f));
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (activationCoroutine != null)
        {
            StopCoroutine(activationCoroutine);
            activationCoroutine = null;
        }
    }
    public AudioSource audio;
    public AudioClip clip1;
    public AudioClip clip2;


    private IEnumerator ActivateAfterDelay(PlayerController player, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (!HasEnough(player, requiredType, requiredValue))
        {
            
            Debug.Log($"[BoxTrigger] 자원 부족: {requiredType} >= {requiredValue} 필요");
            audio.PlayOneShot(clip2);
            // 🔔 UI 토스트 메시지 표시
            UI_Toast toast = Managers.UIManager.ShowPopupUI<UI_Toast>();

            toast.SetText($"{requiredType} 자원이 부족합니다", 1.0f);


            yield break;
        }

        // 자원 차감
        Consume(player, requiredType, requiredValue);

        int zIndex = 0;

        if (blockRoot != null &&
            xIndex >= 0 && xIndex < Block.BLOCK_NUM_X &&
            zIndex >= 0 && zIndex < Block.BLOCK_NUM_Z)
        {
            var targetBlock = blockRoot.blocks[xIndex, zIndex];

            if (targetBlock != null)
            {
                targetBlock.gameObject.SetActive(true);

                // ✅ 메시지 출력
                string msg;
                if (targetBlock.isWall)
                {
                  audio.PlayOneShot(clip2);
                    msg = "벽이 활성화되었습니다!";
                }
                else
                {
                   audio.PlayOneShot(clip1);
                    msg = "블럭이 활성화되었습니다!";
                }
                UI_Toast toast = Managers.UIManager.ShowPopupUI<UI_Toast>();
                toast.SetText(msg, 2f);

                Debug.Log($"[BoxTrigger] Block({xIndex},{zIndex}) 활성화됨 - 자원 차감");

                // ✅ 이 BoxTrigger 비활성화
                this.gameObject.SetActive(false);
            }

        }

        activationCoroutine = null;
    }

    private bool HasEnough(PlayerController player, SideType type, int required)
    {
        switch (type)
        {
            case SideType.A: return player.ability.a >= required;
            case SideType.B: return player.ability.b >= required;
            case SideType.C: return player.ability.c >= required;
            case SideType.D: return player.ability.d >= required;
        }
        return false;
    }

    private void Consume(PlayerController player, SideType type, int amount)
    {
        switch (type)
        {
            case SideType.A: player.ability.a -= amount; break;
            case SideType.B: player.ability.b -= amount; break;
            case SideType.C: player.ability.c -= amount; break;
            case SideType.D: player.ability.d -= amount; break;
        }
    }
}
