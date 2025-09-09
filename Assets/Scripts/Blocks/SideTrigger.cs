using System.Collections;
using UnityEngine;

public class SideTrigger : MonoBehaviour
{
    public enum SideType { A, B, C, D }

    public SideType type;
    public int value; // 요구 자원
    public Vector2Int direction;

    private BlockControl parentBlock;
    private Coroutine activationCoroutine;


    public AudioSource audio;
    public AudioClip clip1;
    public AudioClip clip2;

    private void Start()
    {
        parentBlock = GetComponentInParent<BlockControl>();

        if (audio == null)
            audio = GetComponent<AudioSource>() ?? GetComponentInChildren<AudioSource>() ?? GetComponentInParent<AudioSource>();

        if (clip1 == null)
        {
            clip1 = Managers.ResourceManager.Load<AudioClip>("Perfect");
            if (clip1 == null)
                Debug.LogWarning("[SideTrigger] Perfect 오디오 클립 로딩 실패");
        }

        if (clip2 == null)
        {
            clip2 = Managers.ResourceManager.Load<AudioClip>("Oops");
            if (clip2 == null)
                Debug.LogWarning("[SideTrigger] Oops 오디오 클립 로딩 실패");
        }

    }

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

    private IEnumerator ActivateAfterDelay(PlayerController player, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (!HasEnough(player, type, value))
        {
            // 🔴 자원 부족 메시지
            UI_Toast toast = Managers.UIManager.ShowPopupUI<UI_Toast>();
            audio.PlayOneShot(clip2);
            toast.SetText($"{type} 자원이 부족합니다", 2f);
            yield break;
        }

        // 자원 차감
        Consume(player, type, value);

        int nx = parentBlock.i_pos.x + direction.x;
        int nz = parentBlock.i_pos.z + direction.y;

        if (nx >= 0 && nz >= 0 &&
            nx < Block.BLOCK_NUM_X && nz < Block.BLOCK_NUM_Z)
        {
            var neighbor = parentBlock.block_root.blocks[nx, nz];
            if (neighbor != null)
            {
                neighbor.gameObject.SetActive(true);

                string msg;
                if (neighbor.isWall)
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

                Debug.Log($"[Side {type}] Block({nx},{nz}) 활성화됨, 자원 {value} 차감");

                // 트리거 비활성화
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
