using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 追踪者实体 - 持续追踪玩家
/// 特点：感知玩家位置后持续追踪，速度较快，攻击力高
/// </summary>
public class StalkerEntity : EntityBase
{
    [Header("追踪者特性")]
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float searchDuration = 10f;
    [SerializeField] private float losePlayerDistance = 15f;
    [SerializeField] private float attackCooldown = 2f;
    
    // 巡逻点
    [Header("巡逻")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolWaitTime = 3f;
    
    private int currentPatrolIndex;
    private Vector3 lastKnownPlayerPosition;
    private float attackTimer;
    private bool hasLastKnownPosition;
    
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
                
            case EntityState.Searching:
                HandleSearchingState();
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
        // 检测到玩家 -> 追踪
        if (IsPlayerInSight())
        {
            ChangeState(EntityState.Chasing);
            return;
        }
        
        // 有巡逻点 -> 巡逻
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            ChangeState(EntityState.Wandering);
        }
    }
    
    /// <summary>
    /// 巡逻状态
    /// </summary>
    private void HandleWanderingState()
    {
        // 检测到玩家 -> 追踪
        if (IsPlayerInSight())
        {
            ChangeState(EntityState.Chasing);
            return;
        }
        
        // 检查是否到达巡逻点
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            // 等待后前往下一个巡逻点
            if (stateTimer >= patrolWaitTime)
            {
                MoveToNextPatrolPoint();
                stateTimer = 0;
            }
        }
        
        agent.speed = patrolSpeed;
    }
    
    /// <summary>
    /// 追踪状态
    /// </summary>
    private void HandleChasingState()
    {
        // 玩家在攻击范围内 -> 攻击
        if (IsPlayerInAttackRange())
        {
            ChangeState(EntityState.Attacking);
            return;
        }
        
        // 玩家在视野内 -> 持续追踪
        if (IsPlayerInSight())
        {
            MoveTo(player.position);
            lastKnownPlayerPosition = player.position;
            hasLastKnownPosition = true;
        }
        // 玩家不在视野内但有最后位置 -> 搜索
        else if (hasLastKnownPosition)
        {
            float distanceToLastKnown = Vector3.Distance(transform.position, lastKnownPlayerPosition);
            
            if (distanceToLastKnown < 1f)
            {
                // 到达最后位置，开始搜索
                ChangeState(EntityState.Searching);
            }
            else
            {
                // 前往最后位置
                MoveTo(lastKnownPlayerPosition);
            }
        }
        // 失去玩家 -> 返回巡逻
        else
        {
            ChangeState(EntityState.Wandering);
        }
        
        agent.speed = chaseSpeed;
    }
    
    /// <summary>
    /// 搜索状态
    /// </summary>
    private void HandleSearchingState()
    {
        // 再次看到玩家 -> 追踪
        if (IsPlayerInSight())
        {
            ChangeState(EntityState.Chasing);
            return;
        }
        
        // 搜索超时 -> 返回巡逻
        if (stateTimer >= searchDuration)
        {
            hasLastKnownPosition = false;
            ChangeState(EntityState.Wandering);
            return;
        }
        
        // 在最后位置附近随机移动
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            Vector3 randomSearchPos = lastKnownPlayerPosition + Random.insideUnitSphere * 5f;
            randomSearchPos.y = transform.position.y;
            
            MoveTo(randomSearchPos);
        }
        
        agent.speed = patrolSpeed;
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
        
        // 玩家离开攻击范围 -> 追踪
        if (!IsPlayerInAttackRange())
        {
            ChangeState(EntityState.Chasing);
        }
    }
    
    protected override void OnStateEnter(EntityState newState, EntityState oldState)
    {
        base.OnStateEnter(newState, oldState);
        
        switch (newState)
        {
            case EntityState.Wandering:
                MoveToNextPatrolPoint();
                break;
                
            case EntityState.Chasing:
                hasLastKnownPosition = false;
                break;
                
            case EntityState.Searching:
                // 开始搜索时的特殊效果
                break;
        }
    }
    
    /// <summary>
    /// 移动到下一个巡逻点
    /// </summary>
    private void MoveToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        MoveTo(patrolPoints[currentPatrolIndex].position);
    }
    
    protected override void Attack()
    {
        base.Attack();
        
        // 追踪者的特殊攻击效果
        // 例如：造成高额伤害
    }
    
    /// <summary>
    /// 听到声音（可以被其他系统调用）
    /// </summary>
    public void HearSound(Vector3 soundPosition)
    {
        if (currentState == EntityState.Wandering || currentState == EntityState.Idle)
        {
            lastKnownPlayerPosition = soundPosition;
            hasLastKnownPosition = true;
            
            if (Vector3.Distance(transform.position, soundPosition) < detectionRange)
            {
                ChangeState(EntityState.Searching);
            }
        }
    }
}
