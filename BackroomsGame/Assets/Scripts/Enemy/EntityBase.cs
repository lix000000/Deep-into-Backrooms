using UnityEngine;

/// <summary>
/// 实体基类 - 所有怪物的父类
/// 提供基础的AI行为框架
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public abstract class EntityBase : MonoBehaviour
{
    [Header("基础属性")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected float detectionRange = 10f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] protected Transform eyesTransform;
    
    [Header("状态")]
    [SerializeField] protected EntityState currentState = EntityState.Idle;
    [SerializeField] protected float currentHealth;
    
    [Header("音效")]
    [SerializeField] protected AudioClip[] idleSounds;
    [SerializeField] protected AudioClip[] chaseSounds;
    [SerializeField] protected AudioClip[] attackSounds;
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected float soundInterval = 5f;
    
    // 组件引用
    protected NavMeshAgent agent;
    protected Transform player;
    protected GameObject playerObject;
    
    // 状态计时器
    protected float stateTimer;
    protected float soundTimer;
    
    // 属性访问器
    public EntityState CurrentState => currentState;
    public float HealthPercent => currentHealth / maxHealth;
    public bool IsDead => currentHealth <= 0;
    
    // 事件
    public delegate void EntityStateEvent(EntityState newState);
    public event EntityStateEvent OnStateChanged;
    
    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();
        
        if (eyesTransform == null)
        {
            eyesTransform = transform;
        }
        
        currentHealth = maxHealth;
    }
    
    protected virtual void Start()
    {
        FindPlayer();
    }
    
    protected virtual void Update()
    {
        if (IsDead) return;
        
        UpdateState();
        HandleSound();
        stateTimer += Time.deltaTime;
        soundTimer += Time.deltaTime;
    }
    
    /// <summary>
    /// 查找玩家
    /// </summary>
    protected void FindPlayer()
    {
        playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }
    
    /// <summary>
    /// 状态更新（子类实现具体逻辑）
    /// </summary>
    protected abstract void UpdateState();
    
    /// <summary>
    /// 改变状态
    /// </summary>
    protected virtual void ChangeState(EntityState newState)
    {
        if (currentState == newState) return;
        
        EntityState oldState = currentState;
        currentState = newState;
        stateTimer = 0;
        
        OnStateChanged?.Invoke(newState);
        
        OnStateEnter(newState, oldState);
    }
    
    /// <summary>
    /// 进入新状态时的处理
    /// </summary>
    protected virtual void OnStateEnter(EntityState newState, EntityState oldState)
    {
        // 子类可以重写此方法
    }
    
    /// <summary>
    /// 检测玩家是否在视野内
    /// </summary>
    protected bool IsPlayerInSight()
    {
        if (player == null) return false;
        
        float distance = Vector3.Distance(transform.position, player.position);
        
        if (distance > detectionRange) return false;
        
        // 检测视线
        Vector3 direction = (player.position - eyesTransform.position).normalized;
        RaycastHit hit;
        
        if (Physics.Raycast(eyesTransform.position, direction, out hit, detectionRange))
        {
            return hit.transform == player;
        }
        
        return false;
    }
    
    /// <summary>
    /// 检测玩家是否在攻击范围内
    /// </summary>
    protected bool IsPlayerInAttackRange()
    {
        if (player == null) return false;
        
        float distance = Vector3.Distance(transform.position, player.position);
        return distance <= attackRange;
    }
    
    /// <summary>
    /// 移动到指定位置
    /// </summary>
    protected void MoveTo(Vector3 position)
    {
        if (agent != null && agent.isActiveAndEnabled)
        {
            agent.SetDestination(position);
        }
    }
    
    /// <summary>
    /// 停止移动
    /// </summary>
    protected void StopMoving()
    {
        if (agent != null && agent.isActiveAndEnabled)
        {
            agent.ResetPath();
        }
    }
    
    /// <summary>
    /// 面向目标
    /// </summary>
    protected void FaceTarget(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0;
        
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }
    }
    
    /// <summary>
    /// 攻击玩家
    /// </summary>
    protected virtual void Attack()
    {
        if (player == null) return;
        
        // 播放攻击音效
        PlayRandomSound(attackSounds);
        
        // 对玩家造成伤害（通过其他系统）
        // 例如：player.GetComponent<PlayerHealth>()?.TakeDamage(10f);
        
        Debug.Log($"{gameObject.name} attacks player");
    }
    
    /// <summary>
    /// 受到伤害
    /// </summary>
    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        
        if (IsDead)
        {
            Die();
        }
        else
        {
            // 受伤反应
            OnHit();
        }
    }
    
    /// <summary>
    /// 受伤反应
    /// </summary>
    protected virtual void OnHit()
    {
        // 子类可以重写此方法添加受伤效果
    }
    
    /// <summary>
    /// 死亡
    /// </summary>
    protected virtual void Die()
    {
        ChangeState(EntityState.Dead);
        StopMoving();
        agent.enabled = false;
        
        // 播放死亡动画
        // 死亡音效
        
        Debug.Log($"{gameObject.name} died");
        
        // 延迟销毁
        Destroy(gameObject, 3f);
    }
    
    /// <summary>
    /// 处理音效
    /// </summary>
    protected virtual void HandleSound()
    {
        if (soundTimer >= soundInterval)
        {
            AudioClip[] soundsToPlay = null;
            
            switch (currentState)
            {
                case EntityState.Idle:
                case EntityState.Wandering:
                    soundsToPlay = idleSounds;
                    break;
                    
                case EntityState.Chasing:
                    soundsToPlay = chaseSounds;
                    break;
            }
            
            if (soundsToPlay != null && soundsToPlay.Length > 0)
            {
                PlayRandomSound(soundsToPlay);
            }
            
            soundTimer = 0;
        }
    }
    
    /// <summary>
    /// 播放随机音效
    /// </summary>
    protected void PlayRandomSound(AudioClip[] sounds)
    {
        if (sounds == null || sounds.Length == 0) return;
        if (audioSource == null) return;
        
        AudioClip clip = sounds[Random.Range(0, sounds.Length)];
        audioSource.PlayOneShot(clip);
    }
    
    /// <summary>
    /// 绘制调试信息
    /// </summary>
    protected virtual void OnDrawGizmosSelected()
    {
        // 检测范围
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        // 攻击范围
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // 视线
        if (eyesTransform != null)
        {
            Gizmos.color = Color.blue;
            Vector3 direction = transform.forward * detectionRange;
            Gizmos.DrawRay(eyesTransform.position, direction);
        }
    }
}

/// <summary>
/// 实体状态枚举
/// </summary>
public enum EntityState
{
    Idle,
    Wandering,
    Chasing,
    Attacking,
    Searching,
    Stunned,
    Dead
}
