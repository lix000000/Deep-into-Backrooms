using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// 场景创建工具
/// 自动创建配置好的游戏场景
/// </summary>
public class SceneCreator : EditorWindow
{
    [MenuItem("Tools/Backrooms Setup/Create Gameplay Scene")]
    public static void CreateGameplayScene()
    {
        Debug.Log("=== 创建完整游戏场景 ===");
        
        // 创建新场景
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        
        // 创建所有必要的对象
        CreateEnvironment();
        CreatePlayer();
        CreateMazeGenerator();
        CreateManagers();
        CreateUI();
        
        // 保存场景
        string scenePath = "Assets/Scenes/Gameplay.unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }
        
        EditorSceneManager.SaveScene(scene, scenePath);
        
        Debug.Log($"场景创建完成: {scenePath}");
        
        EditorUtility.DisplayDialog(
            "游戏场景创建完成",
            "完整游戏场景已创建！\n\n" +
            "包含：\n" +
            "✓ 玩家（完整配置）\n" +
            "✓ 迷宫生成器\n" +
            "✓ 游戏管理器\n" +
            "✓ UI系统\n" +
            "✓ 环境光源\n\n" +
            "下一步：\n" +
            "1. 配置Player Input\n" +
            "2. 运行游戏\n" +
            "3. 迷宫将自动生成",
            "确定"
        );
    }
    
    private static void CreateEnvironment()
    {
        // 光源
        GameObject directionalLight = new GameObject("Directional Light");
        Light light = directionalLight.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.3f;
        light.color = new Color(1f, 0.98f, 0.9f);
        directionalLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        
        // 环境光
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.2f);
        
        // 雾效
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.2f, 0.2f, 0.2f, 1f);
        RenderSettings.fogStartDistance = 5f;
        RenderSettings.fogEndDistance = 30f;
    }
    
    private static void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.layer = LayerMask.NameToLayer("Player");
        player.transform.position = new Vector3(2f, 1f, 2f);
        
        // CharacterController
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 0.9f, 0);
        controller.radius = 0.3f;
        controller.height = 1.8f;
        controller.skinWidth = 0.01f;
        
        // 脚本组件
        AddComponentIfExists(player, "FirstPersonController");
        AddComponentIfExists(player, "FlashlightController");
        AddComponentIfExists(player, "SanitySystem");
        
        AudioSource audioSource = player.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        
        // 摄像机
        GameObject cameraObj = new GameObject("Camera");
        cameraObj.transform.SetParent(player.transform);
        cameraObj.transform.localPosition = new Vector3(0, 0.6f, 0);
        cameraObj.transform.localRotation = Quaternion.identity;
        
        Camera camera = cameraObj.AddComponent<Camera>();
        camera.fieldOfView = 75f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.backgroundColor = Color.black;
        camera.clearFlags = CameraClearFlags.SolidColor;
        
        cameraObj.AddComponent<AudioListener>();
        
        // 手电筒
        GameObject flashlight = new GameObject("Flashlight");
        flashlight.transform.SetParent(cameraObj.transform);
        flashlight.transform.localPosition = Vector3.zero;
        flashlight.transform.localRotation = Quaternion.identity;
        
        Light flashlightLight = flashlight.AddComponent<Light>();
        flashlightLight.type = LightType.Spot;
        flashlightLight.range = 15f;
        flashlightLight.spotAngle = 60f;
        flashlightLight.intensity = 15f;
        flashlightLight.color = new Color(1f, 0.95f, 0.85f);
        flashlightLight.cullingMask = ~0;
        flashlightLight.renderMode = LightRenderMode.ForcePixel;
        
        // GroundCheck
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = new Vector3(0, -1f, 0);
        
        Debug.Log("  创建玩家对象");
    }
    
    private static void CreateMazeGenerator()
    {
        GameObject mazeGen = new GameObject("MazeGenerator");
        
        System.Type mazeGenType = System.Type.GetType("MazeGenerator");
        if (mazeGenType != null)
        {
            mazeGen.AddComponent(mazeGenType);
        }
        
        // 配置默认值需要在Inspector中手动设置预制体引用
        Debug.Log("  创建迷宫生成器（需要配置预制体引用）");
    }
    
    private static void CreateManagers()
    {
        // GameManager
        GameObject gameManager = new GameObject("GameManager");
        AddComponentIfExists(gameManager, "GameManager");
        
        // AudioManager
        GameObject audioManager = new GameObject("AudioManager");
        AddComponentIfExists(audioManager, "AudioManager");
        
        Debug.Log("  创建管理器对象");
    }
    
    private static void CreateUI()
    {
        // Canvas
        GameObject canvas = new GameObject("UI Canvas");
        Canvas canvasComp = canvas.AddComponent<Canvas>();
        canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasComp.sortingOrder = 0;
        
        UnityEngine.UI.CanvasScaler scaler = canvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        
        canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        // UIManager脚本
        AddComponentIfExists(canvas, "UIManager");
        
        // 创建HUD面板
        CreateHUDPanel(canvas.transform);
        
        Debug.Log("  创建UI系统");
    }
    
    private static void CreateHUDPanel(Transform parent)
    {
        // HUD背景面板
        GameObject hudPanel = new GameObject("HUD Panel");
        hudPanel.transform.SetParent(parent);
        hudPanel.transform.localPosition = Vector3.zero;
        hudPanel.transform.localScale = Vector3.one;
        
        UnityEngine.UI.Image hudBg = hudPanel.AddComponent<UnityEngine.UI.Image>();
        hudBg.color = new Color(0, 0, 0, 0.3f);
        hudBg.raycastTarget = false;
        
        UnityEngine.RectTransform hudRect = hudPanel.GetComponent<UnityEngine.RectTransform>();
        hudRect.anchorMin = new Vector2(0, 0);
        hudRect.anchorMax = new Vector2(0.3f, 0.4f);
        hudRect.offsetMin = new Vector2(10, 10);
        hudRect.offsetMax = new Vector2(-10, -10);
        
        // 体力条
        CreateSlider(hudPanel.transform, "Stamina Bar", new Vector2(0, 0.75f), Color.green);
        
        // 理智条
        CreateSlider(hudPanel.transform, "Sanity Bar", new Vector2(0, 0.5f), Color.blue);
        
        // 电量条
        CreateSlider(hudPanel.transform, "Battery Bar", new Vector2(0, 0.25f), Color.yellow);
    }
    
    private static void CreateSlider(GameObject parent, string name, Vector2 anchorY, Color fillColor)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent.transform);
        sliderObj.transform.localScale = Vector3.one;
        
        UnityEngine.UI.Slider slider = sliderObj.AddComponent<UnityEngine.UI.Slider>();
        
        UnityEngine.RectTransform rect = sliderObj.GetComponent<UnityEngine.RectTransform>();
        rect.anchorMin = new Vector2(0.1f, anchorY.y - 0.1f);
        rect.anchorMax = new Vector2(0.9f, anchorY.y + 0.1f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        
        // Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(sliderObj.transform);
        bgObj.transform.localScale = Vector3.one;
        
        UnityEngine.UI.Image bgImage = bgObj.AddComponent<UnityEngine.UI.Image>();
        bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        
        UnityEngine.RectTransform bgRect = bgObj.GetComponent<UnityEngine.RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        
        // Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform);
        fillArea.transform.localScale = Vector3.one;
        
        UnityEngine.RectTransform fillAreaRect = fillArea.GetComponent<UnityEngine.RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.sizeDelta = Vector2.zero;
        
        // Fill
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillArea.transform);
        fillObj.transform.localScale = Vector3.one;
        
        UnityEngine.UI.Image fillImage = fillObj.AddComponent<UnityEngine.UI.Image>();
        fillImage.color = fillColor;
        
        UnityEngine.RectTransform fillRect = fillObj.GetComponent<UnityEngine.RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.sizeDelta = Vector2.zero;
        
        // 配置Slider
        slider.fillRect = fillRect;
        slider.targetGraphic = fillImage;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
    }
    
    private static void AddComponentIfExists(GameObject obj, string className)
    {
        System.Type type = System.Type.GetType(className);
        if (type != null)
        {
            obj.AddComponent(type);
        }
        else
        {
            Debug.LogWarning($"  脚本未找到: {className}");
        }
    }
}
