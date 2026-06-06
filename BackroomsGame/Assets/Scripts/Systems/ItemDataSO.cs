using UnityEngine;

/// <summary>
/// 物品数据 ScriptableObject
/// 用于定义物品的属性
/// </summary>
[CreateAssetMenu(fileName = "NewItemData", menuName = "Game/Item Data", order = 1)]
public class ItemDataSO : ScriptableObject
{
    [Header("基础信息")]
    [Tooltip("物品名称")]
    public string itemName = "New Item";
    
    [Tooltip("物品类型")]
    public ItemType itemType = ItemType.Other;
    
    [Tooltip("物品图标")]
    public Sprite icon;
    
    [Tooltip("物品描述")]
    [TextArea(3, 6)]
    public string description = "Item description";
    
    [Header("效果")]
    [Tooltip("使用效果值（如恢复量）")]
    public float effectValue = 0f;
    
    [Tooltip("是否可堆叠")]
    public bool stackable = true;
    
    [Tooltip("最大堆叠数量")]
    public int maxStack = 99;
}

#if UNITY_EDITOR
[UnityEditor.CustomEditor(typeof(ItemDataSO))]
public class ItemDataEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        UnityEditor.EditorGUILayout.HelpBox(
            "物品数据配置\n\n" +
            "创建方法：\n" +
            "1. 右键 Project 窗口\n" +
            "2. Create → Game → Item Data\n" +
            "3. 配置物品属性",
            UnityEditor.MessageType.Info
        );
        
        UnityEditor.EditorGUILayout.Space();
        
        base.OnInspectorGUI();
    }
}
#endif
