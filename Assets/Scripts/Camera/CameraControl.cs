using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("타겟")]
    [Tooltip("카메라가 따라갈 대상 오브젝트")]
    public GameObject followTarget;

    [Header("화면 기울기 설정")]
    [Tooltip("카메라 최대 Z축 기울기 (도)")]
    public float maxZRotation = 5f; 

    [Tooltip("회전 보간 속도")]
    public float rotationLerpSpeed = 5f;

    // 내장 변수
    private Vector3 offset;
    private float previousTargetX;

    private void Awake()
    {
        if (followTarget == null)
            followTarget = GameObject.FindGameObjectWithTag("Player");

        offset = transform.position - followTarget.transform.position;
        previousTargetX = followTarget.transform.position.x;
    }

    private void LateUpdate()
    {
        if (followTarget == null) return;

        UpdateCameraPosition();
        UpdateCameraRotation();
    }

    private void UpdateCameraPosition()
    {
        Vector3 targetPos = followTarget.transform.position + offset;
        transform.position = targetPos;
    }

    private void UpdateCameraRotation()
    {
        float currentTargetX = followTarget.transform.position.x;
        float deltaX = currentTargetX - previousTargetX;
        previousTargetX = currentTargetX;

        float targetZRotation = 0f;

        if (deltaX > 0.01f)
        {
            targetZRotation = -maxZRotation; // 우측 이동 → +10도
        }
        else if (deltaX < -0.01f)
        {
            targetZRotation = maxZRotation; // 좌측 이동 → -10도
        }
        else
        {
            targetZRotation = 0f; // 정지 시 0도로 복귀
        }

        Quaternion currentRotation = transform.rotation;
        Quaternion targetRotation = Quaternion.Euler(currentRotation.eulerAngles.x, currentRotation.eulerAngles.y, targetZRotation);

        transform.rotation = Quaternion.Lerp(currentRotation, targetRotation, Time.deltaTime * rotationLerpSpeed);
    }
}
