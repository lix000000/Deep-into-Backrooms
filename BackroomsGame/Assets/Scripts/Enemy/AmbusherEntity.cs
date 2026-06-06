using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 埋伏者实体 - 埋伏等待猎物
/// 特点：躲在暗处等待，玩家靠近时突然袭击
/// </summary>
public class AmbusherEntity : EntityBase
{
    [Header("埋伏者特性")]
    [SerializeField] private float ambushWaitTime = 30f;
    [SerializeField] private float ambushRange = 3f;
    [SerializeField] private float attackSpeed = 8f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float retreatDistance = 15f;
    
    [Header("隐藏点")]
    [SerializeField] private Transform[] hideSpots;
    
    private Vector3 currentHideSpot;
    private float attackTimer;
    private bool isAmbushing;
    private bool hasAttacked;
    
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
        // 寻找埋伏点
        FindNewHideSpot();
        
        // 开始埋伏
        ChangeState(EntityState.Wandering);
    }
    
    /// <summary>
    /// 埋伏状态（伪装成Wandering）
    /// </summary>
    private void HandleWanderingState()
    {
        // 移动到埋伏点
        if (Vector3.Distance(transform.position, currentHideSpot) > 0.5f)
        {
            MoveTo(currentHideSpot);
        }
        else
        {
            // 到达埋伏点，停止移动
            StopMoving();
            isAmbushing = true;
            
            // 检测玩家是否靠近
            if (player != null)
            {
                float distanceToPlayer = Vector3.Distance(transform.position, player.position);
                
                // 玩家在埋伏范围内 -> 突袭
                if (distanceToPlayer <= ambushRange)
                {
                    ChangeState(EntityState.Chasing);
                    return;
                }
            }
            
            // 埋伏超时 -> 寻找新埋伏点
            if (stateTimer >= ambushWaitTime)
            {
                FindNewHideSpot();
                stateTimer = 0;
            }
        }
        
        agent.speed = moveSpeed;
    }
    
    /// <summary>
    /// 突袭状态
    /// </summary>
    private void HandleChasingState()
    {
        // 玩家在攻击范围内 -> 攻击
        if (IsPlayerInAttackRange())
        {
            ChangeState(EntityState.Attacking);
            return;
        }
        
        // 快速冲向玩家
        if (player != null)
        {
            MoveTo(player.position);
        }
        
        // 已经攻击过且玩家离开 -> 返回埋伏
        if (hasAttacked)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);
            
            if (distanceToPlayer > retreatDistance)
            {
                hasAttacked = false;
                FindNewHideSpot();
                ChangeState(EntityState.Wandering);
            }
        }
        
        // 突袭速度
        agent.speed = attackSpeed;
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
            hasAttacked = true;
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
                isAmbushing = false;
                break;
                
            case EntityState.Chasing:
                isAmbushing = false;
                // 突袭音效
                PlayRandomSound(chaseSounds);
                break;
        }
    }
    
    /// <summary>
    /// 寻找新的埋伏点
    /// </summary>
    private void FindNewHideSpot()
    {
        if (hideSpots != null && hideSpots.Length > 0)
        {
            // 随机选择一个埋伏点
            currentHideSpot = hideSpots[Random.Range(0, hideSpots.Length)].position;
        }
        else
        {
            // 在当前位置附近随机选择
            Vector3 randomOffset = Random.insideUnitSphere * 10f;
            randomOffset.y = 0;
            currentHideSpot = transform.position + randomOffset;
        }
    }
    
    /// <summary>
    /// 设置埋伏点列表
    /// </summary>
    public void SetHideSpots(Transform[] spots)
    {
        hideSpots = spots;
        FindNewHideSpot();
    }
    
    /// <summary>
    /// 检查是否正在埋伏
    /// </summary>
    public bool IsAmbushing()
    {
        return isAmbushing && currentState == EntityState.Wandering;
    }
}
