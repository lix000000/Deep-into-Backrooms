using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 徘徊者实体 - 随机游荡
/// 特点：移动缓慢，随机游荡，不会主动追踪，但会攻击遇到的玩家
/// </summary>
public class WandererEntity : EntityBase
{
    [Header("徘徊者特性")]
    [SerializeField] private float wanderSpeed = 1.5f;
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float minWanderWait = 2f;
    [SerializeField] private float maxWanderWait = 5f;
    [SerializeField] private float attackCooldown = 3f;
    
    private Vector3 wanderTarget;
    private float waitTimer;
    private bool isWaiting;
    private float attackTimer;
    
    protected override void UpdateState()
    {
        switch (currentState)
        {
            case EntityState.Idle:
                HandleIdleState();
                break;
                
            case EntityState.Wandering:
                HandleWanderingState();
                break;
                
            case EntityState.Chasing:
                HandleChasingState();
                break;
                
            case EntityState.Attacking:
                HandleAttackingState();
                break;
        }
    }
    
    /// <summary>
    /// 空闲状态
    /// </summary>
    private void HandleIdleState()
    {
        // 玩家在攻击范围内 -> 攻击
        if (IsPlayerInAttackRange())
        {
            ChangeState(EntityState.Attacking);
            return;
        }
        
        // 玩家在视野内 -> 缓慢追踪
        if (IsPlayerInSight())
        {
            ChangeState(EntityState.Chasing);
            return;
        }
        
        // 开始游荡
        ChangeState(EntityState.Wandering);
    }
    
    /// <summary>
    /// 游荡状态
    /// </summary>
    private void HandleWanderingState()
    {
        // 玩家在攻击范围内 -> 攻击
        if (IsPlayerInAttackRange())
        {
            ChangeState(EntityState.Attacking);
            return;
        }
        
        // 玩家在视野内 -> 缓慢追踪
        if (IsPlayerInSight())
        {
            ChangeState(EntityState.Chasing);
            return;
        }
        
        // 等待中
        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            
            if (waitTimer <= 0)
            {
                isWaiting = false;
                SetNewWanderTarget();
            }
        }
        // 移动到目标
        else if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            // 到达目标，等待
            isWaiting = true;
            waitTimer = Random.Range(minWanderWait, maxWanderWait);
            StopMoving();
        }
        
        agent.speed = wanderSpeed;
    }
    
    /// <summary>
    /// 追踪状态（缓慢追踪）
    /// </summary>
    private void HandleChasingState()
    {
        // 玩家在攻击范围内 -> 攻击
        if (IsPlayerInAttackRange())
        {
            ChangeState(EntityState.Attacking);
            return;
        }
        
        // 玩家还在视野内 -> 继续追踪
        if (IsPlayerInSight())
        {
            MoveTo(player.position);
        }
        // 玩家不在视野内 -> 返回游荡
        else
        {
            ChangeState(EntityState.Wandering);
        }
        
        // 徘徊者追踪速度比正常追踪者慢
        agent.speed = wanderSpeed * 1.2f;
    }
    
    /// <summary>
    /// 攻击状态
    /// </summary>
    private void HandleAttackingState()
    {
        attackTimer += Time.deltaTime;
        
        // 面向玩家
        FaceTarget(player.position);
        
        // 攻击冷却结束 -> 攻击
        if (attackTimer >= attackCooldown)
        {
            Attack();
            attackTimer = 0;
        }
        
        // 玩家离开攻击范围 -> 追踪或游荡
        if (!IsPlayerInAttackRange())
        {
            if (IsPlayerInSight())
            {
                ChangeState(EntityState.Chasing);
            }
            else
            {
                ChangeState(EntityState.Wandering);
            }
        }
    }
    
    protected override void OnStateEnter(EntityState newState, EntityState oldState)
    {
        base.OnStateEnter(newState, oldState);
        
        switch (newState)
        {
            case EntityState.Wandering:
                isWaiting = false;
                SetNewWanderTarget();
                break;
                
            case EntityState.Attacking:
                attackTimer = attackCooldown; // 立即攻击
                break;
        }
    }
    
    /// <summary>
    /// 设置新的游荡目标
    /// </summary>
    private void SetNewWanderTarget()
    {
        // 在当前位置附近随机选择一个点
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;
        
        // 尝试在NavMesh上找到有效点
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            wanderTarget = hit.position;
            MoveTo(wanderTarget);
        }
    }
    
    /// <summary>
    /// 设置游荡中心点
    /// </summary>
    public void SetWanderCenter(Vector3 center)
    {
        transform.position = center;
        SetNewWanderTarget();
    }
}
