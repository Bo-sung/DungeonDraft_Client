using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Tracking Settings")]
    [Tooltip("추적할 대상 (비어있으면 'Player' 태그를 자동으로 찾습니다)")]
    public Transform target;
    
    [Tooltip("플레이어 기준 카메라 오프셋 (기본값: 탑다운/쿼터뷰 시점)")]
    public Vector3 offset = new Vector3(0f, 15f, -10f);
    
    [Tooltip("카메라 이동 부드러움 정도 (낮을수록 더 빠르게 따라갑니다)")]
    public float smoothTime = 0.2f;

    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        // 시작 시 타겟이 지정되어 있지 않다면 Player 태그를 가진 오브젝트를 자동으로 찾습니다.
        if (target == null)
        {
            FindPlayerTarget();
        }

        // 시작할 때 딜레이 없이 바로 타겟 위치로 이동시켜 줍니다.
        if (target != null)
        {
            transform.position = target.position + offset;
            transform.LookAt(target.position);
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            // 플레이어가 나중에 스폰될 수 있으므로 지속적으로 찾습니다.
            FindPlayerTarget();
            if (target == null) return;
        }

        // 목표 위치 계산 (타겟 위치 + 오프셋)
        Vector3 targetPosition = target.position + offset;
        
        // 부드럽게 목표 위치로 이동
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    private void FindPlayerTarget()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            target = playerObj.transform;
            DLog.Info("[CameraController] 플레이어 타겟을 자동으로 찾았습니다.");
        }
    }
}
