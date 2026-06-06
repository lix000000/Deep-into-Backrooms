using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 第一人称玩家控制器
/// 负责玩家移动、视角控制、奔跑、蹲伏等功能
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float walkSpeed = 3.0f;
    [SerializeField] private float runSpeed = 6.0f;
    [SerializeField] private float crouchSpeed = 1.5f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundCheckDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;
    
    [Header("视角设置")]
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float minVerticalAngle = -90f;
    [SerializeField] private float maxVerticalAngle = 90f;
    [SerializeField] private Camera playerCamera;
    
    [Header("体力系统")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 15f;
    [SerializeField] private float staminaRegenRate = 20f;
    [SerializeField] private float staminaRegenDelay = 2f;
    
    [Header("蹲伏设置")]
    [SerializeField] private float standingHeight = 1.8f;
    [SerializeField] private float crouchingHeight = 1.0f;
    [SerializeField] private float crouchTransitionSpeed = 10f;
    
    [Header("相机震动")]
    [SerializeField] private float walkBobFrequency = 10f;
    [SerializeField] private float walkBobAmplitude = 0.05f;
    [SerializeField] private float runBobFrequency = 14f;
    [SerializeField] private float runBobAmplitude = 0.1f;
    
    // 组件引用
    private CharacterController controller;
    private PlayerInput playerInput;
    private FlashlightController flashlightController;
    private SanitySystem sanitySystem;
    
    // 移动状态
    private Vector3 velocity;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float xRotation = 0f;
    private bool isGrounded;
    private bool isRunning;
    private bool isCrouching;
    private float currentStamina;
    private float staminaRegenTimer;
    private float bobTimer;
    
    // 属性访问器
    public bool IsRunning => isRunning;
    public bool IsCrouching => isCrouching;
    public bool IsGrounded => isGrounded;
    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;
    public float StaminaPercent => currentStamina / maxStamina;
    
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        flashlightController = GetComponent<FlashlightController>();
        sanitySystem = GetComponent<SanitySystem>();
        
        currentStamina = maxStamina;
        
        // 锁定鼠标光标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    private void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleLook();
        HandleStamina();
        HandleCrouch();
        HandleCameraBob();
        
        // 应用重力
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    
    /// <summary>
    /// 地面检测
    /// </summary>
    private void HandleGroundCheck()
    {
        isGrounded = Physics.CheckSphere(transform.position, groundCheckDistance, groundMask);
    }
    
    /// <summary>
    /// 处理移动输入和移动逻辑
    /// </summary>
    private void HandleMovement()
    {
        // 计算移动速度
        float targetSpeed = walkSpeed;
        
        if (isRunning && currentStamina > 0)
        {
            targetSpeed = runSpeed;
        }
        else if (isCrouching)
        {
            targetSpeed = crouchSpeed;
        }
        
        // 计算移动方向
        Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(moveDirection * targetSpeed * Time.deltaTime);
    }
    
    /// <summary>
    /// 处理视角旋转
    /// </summary>
    private void HandleLook()
    {
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;
        
        // 垂直旋转（上下看）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minVerticalAngle, maxVerticalAngle);
        
        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        // 水平旋转（左右看）
        transform.Rotate(Vector3.up * mouseX);
    }
    
    /// <summary>
    /// 处理体力系统
    /// </summary>
    private void HandleStamina()
    {
        if (isRunning && moveInput != Vector2.zero)
        {
            // 消耗体力
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(0, currentStamina);
            staminaRegenTimer = staminaRegenDelay;
            
            // 体力耗尽自动停止奔跑
            if (currentStamina <= 0)
            {
                isRunning = false;
            }
        }
        else
        {
            // 恢复体力
            staminaRegenTimer -= Time.deltaTime;
            if (staminaRegenTimer <= 0)
            {
                currentStamina += staminaRegenRate * Time.deltaTime;
                currentStamina = Mathf.Min(maxStamina, currentStamina);
            }
        }
    }
    
    /// <summary>
    /// 处理蹲伏状态
    /// </summary>
    private void HandleCrouch()
    {
        float targetHeight = isCrouching ? crouchingHeight : standingHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);
    }
    
    /// <summary>
    /// 处理相机晃动效果
    /// </summary>
    private void HandleCameraBob()
    {
        if (moveInput != Vector2.zero && isGrounded)
        {
            float frequency = isRunning ? runBobFrequency : walkBobFrequency;
            float amplitude = isRunning ? runBobAmplitude : walkBobAmplitude;
            
            bobTimer += Time.deltaTime * frequency;
            float bobOffset = Mathf.Sin(bobTimer) * amplitude;
            
            Vector3 localPos = playerCamera.transform.localPosition;
            localPos.y = bobOffset;
            playerCamera.transform.localPosition = localPos;
        }
        else
        {
            bobTimer = 0;
        }
    }
    
    #region 输入回调函数
    
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    
    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
    
    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isRunning = true;
        }
        else if (context.canceled)
        {
            isRunning = false;
        }
    }
    
    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isCrouching = !isCrouching;
        }
    }
    
    public void OnFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed && flashlightController != null)
        {
            flashlightController.ToggleFlashlight();
        }
    }
    
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryInteract();
        }
    }
    
    #endregion
    
    /// <summary>
    /// 尝试与物体交互
    /// </summary>
    private void TryInteract()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, 3f))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Interact(this.gameObject);
            }
        }
    }
    
    /// <summary>
    /// 恢复体力
    /// </summary>
    public void RestoreStamina(float amount)
    {
        currentStamina = Mathf.Min(maxStamina, currentStamina + amount);
    }
    
    /// <summary>
    /// 消耗体力
    /// </summary>
    public bool ConsumeStamina(float amount)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;
            return true;
        }
        return false;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, groundCheckDistance);
    }
}

/// <summary>
/// 可交互物体接口
/// </summary>
public interface IInteractable
{
    void Interact(GameObject player);
}
