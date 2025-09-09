using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;         // 따라갈 대상 (보통 플레이어)
    public Vector3 offset = new Vector3(0, 10, -10); // 카메라 위치 오프셋
    public float followSpeed = 5f;   // 따라가는 속도

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        transform.LookAt(target); // 항상 타겟을 바라보게 함 (필요 시 제거 가능)
    }
}
