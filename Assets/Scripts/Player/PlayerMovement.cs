using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Animator animator;
    private CapsuleCollider capsuleCollider;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 0.5f;
    [SerializeField] private float leftLimit = -12f;
    [SerializeField] private float rightLimit = 12f;
    [SerializeField] private float jumpHeightOffset = 1f;

    private Vector2 inputValue;

    private Coroutine jumpColliderCoroutine = null;
    private bool isJumping = false;

    private Coroutine slideCoroutine = null;
    private bool isSliding = false;  // 슬라이딩 상태 변수 추가

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    private void FixedUpdate()
    {
        MoveForward();  // 항상 앞으로 이동
        MoveHorizontal();
    }

    private void MoveForward()
    {
        Vector3 forwardMove = new Vector3(0, 0, runSpeed) * moveSpeed * Time.fixedDeltaTime;
        Vector3 newPosition = rb.position + forwardMove;
        rb.MovePosition(newPosition);
    }

    private void MoveHorizontal()
    {
        if (isSliding) return;  // 점프 또는 슬라이딩 중일 때 좌우 이동 제한

        float horizontal = inputValue.x * moveSpeed * Time.fixedDeltaTime;
        Vector3 horizontalMove = new Vector3(horizontal, 0, 0);
        Vector3 newPosition = rb.position + horizontalMove;

        // 좌우 한계 내로 제한
        newPosition.x = Mathf.Clamp(newPosition.x, leftLimit, rightLimit);
        rb.MovePosition(newPosition);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        inputValue = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && !isJumping && !isSliding)
        {
            isJumping = true;
            animator.SetTrigger("Jump");
            rb.useGravity = false;  // 중력 끄기
            if (jumpColliderCoroutine != null)
                StopCoroutine(jumpColliderCoroutine);

            jumpColliderCoroutine = StartCoroutine(JumpColliderRoutine());
        }
    }

    public void OnSlide(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && !isJumping && !isSliding)
        {
            isSliding = true;  // 슬라이딩 상태 시작
            animator.SetTrigger("Slide");
            if (slideCoroutine != null)
                StopCoroutine(slideCoroutine);

            slideCoroutine = StartCoroutine(SlideRoutine());
        }
    }

    private IEnumerator JumpColliderRoutine()
    {
        float jumpDuration = animator.GetCurrentAnimatorStateInfo(0).length;
        float elapsed = 0f;
        Vector3 originalCenter = capsuleCollider.center;

        capsuleCollider.center = originalCenter + new Vector3(0, jumpHeightOffset / 2f, 0);

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 점프 종료 후 원래 위치 복귀
        capsuleCollider.center = originalCenter;

        jumpColliderCoroutine = null;
        isJumping = false;
        rb.useGravity = true;   // 중력 다시 켜기
    }

    private IEnumerator SlideRoutine()
    {
        // 애니메이션 길이 가져오기
        float slideDuration = animator.GetCurrentAnimatorStateInfo(0).length;

        // 콜라이더 높이와 중심 값을 임시 저장
        float originalHeight = capsuleCollider.height;
        Vector3 originalCenter = capsuleCollider.center;

        // 콜라이더 높이 0으로 설정, 중심 Y값도 0으로 낮춤 (몸체 충돌 영역 없앰)
        capsuleCollider.height = 0f;
        capsuleCollider.center = new Vector3(originalCenter.x, 0.26f, originalCenter.z);

        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;

            yield return null;
        }

        // 애니메이션 종료 후 콜라이더 높이와 중심 원래대로 복원
        capsuleCollider.height = originalHeight;
        capsuleCollider.center = originalCenter;

        slideCoroutine = null;
        isSliding = false;  // 슬라이딩 상태 종료, 입력 재개 가능
    }
}
