using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;

/// <summary>
/// 项目自动配置工具
/// 使用方法：Tools → Backrooms Setup → Complete Setup
/// </summary>
public class BackroomsSetupWizard : EditorWindow
{
    [MenuItem("Tools/Backrooms Setup/1. Complete Setup (All Steps)")]
    public static void CompleteSetup()
    {
        Debug.Log("=== 开始自动配置项目 ===");
        
        SetupTagsAndLayers();
        SetupPhysicsMatrix();
        CreateInputActions();
        CreateMaterials();
        CreatePrefabs();
        CreateScriptableObjects();
        
        Debug.Log("=== 项目配置完成！请重启Unity以确保所有更改生效 ===");
        
        EditorUtility.DisplayDialog(
            "配置完成",
            "项目基础配置已完成！\n\n" +
            "下一步：\n" +
            "1. 重启Unity\n" +
            "2. 打开 Tools → Backrooms Setup → Create Test Scene\n" +
            "3. 运行游戏测试",
            "确定"
        );
    }
    
    [MenuItem("Tools/Backrooms Setup/2. Setup Tags and Layers")]
    public static void SetupTagsAndLayers()
    {
        Debug.Log("配置Tags和Layers...");
        
        // 添加Tags
        string[] tags = { "Player", "Enemy", "Interactable", "Item", "Ground", "Wall", "Door", "Switch", "ExitZone" };
        
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        foreach (string tag in tags)
        {
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    found = true;
                    break;
                }
            }
            
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
                Debug.Log($"  添加Tag: {tag}");
            }
        }
        
        // 添加Layers
        SerializedProperty layersProp = tagManager.FindProperty("layers");
        
        // Layer 8-12
        string[] layers = { "Player", "Enemy", "Interactable", "Ground", "Wall" };
        
        for (int i = 0; i < layers.Length; i++)
        {
            int layerIndex = 8 + i;
            SerializedProperty layerProp = layersProp.GetArrayElementAtIndex(layerIndex);
            
            if (string.IsNullOrEmpty(layerProp.stringValue))
            {
                layerProp.stringValue = layers[i];
                Debug.Log($"  添加Layer {layerIndex}: {layers[i]}");
            }
        }
        
        tagManager.ApplyModifiedProperties();
        Debug.Log("Tags和Layers配置完成");
    }
    
    [MenuItem("Tools/Backrooms Setup/3. Setup Physics Collision Matrix")]
    public static void SetupPhysicsMatrix()
    {
        Debug.Log("配置物理碰撞矩阵...");
        
        // 获取Layer名称
        int playerLayer = LayerMask.NameToLayer("Player");
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        int groundLayer = LayerMask.NameToLayer("Ground");
        int wallLayer = LayerMask.NameToLayer("Wall");
        int interactableLayer = LayerMask.NameToLayer("Interactable");
        
        // 设置碰撞规则
        // 注意：Unity的碰撞矩阵是一个32x32的位掩码
        
        // 禁用一些不必要的碰撞
        // Player vs Player
        if (playerLayer >= 0)
        {
            Physics.IgnoreLayerCollision(playerLayer, playerLayer, true);
            Debug.Log("  禁用碰撞: Player vs Player");
        }
        
        // Enemy vs Enemy (可选，根据需求)
        if (enemyLayer >= 0)
        {
            Physics.IgnoreLayerCollision(enemyLayer, enemyLayer, true);
            Debug.Log("  禁用碰撞: Enemy vs Enemy");
        }
        
        Debug.Log("物理碰撞矩阵配置完成");
    }
    
    [MenuItem("Tools/Backrooms Setup/4. Create Input Actions")]
    public static void CreateInputActions()
    {
        Debug.Log("创建Input Actions...");
        
        // 检查是否已存在
        string inputPath = "Assets/Scripts/Player/PlayerInputActions.inputactions";
        
        if (AssetDatabase.LoadAssetAtPath(inputPath, typeof(UnityEngine.InputSystem.InputActionAsset)) != null)
        {
            Debug.Log("  Input Actions已存在，跳过创建");
            return;
        }
        
        // 创建InputActionAsset
        InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
        
        // 创建Player Action Map
        InputActionMap playerMap = asset.AddActionMap("Player");
        
        // Move
        InputAction moveAction = playerMap.AddAction("Move", InputActionType.Value);
        var moveBinding = moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        
        // Look
        InputAction lookAction = playerMap.AddAction("Look", InputActionType.Value);
        lookAction.AddBinding("<Mouse>/delta");
        
        // Run
        InputAction runAction = playerMap.AddAction("Run", InputActionType.Button);
        runAction.AddBinding("<Keyboard>/leftShift");
        
        // Crouch
        InputAction crouchAction = playerMap.AddAction("Crouch", InputActionType.Button);
        crouchAction.AddBinding("<Keyboard>/leftCtrl");
        
        // Flashlight
        InputAction flashlightAction = playerMap.AddAction("Flashlight", InputActionType.Button);
        flashlightAction.AddBinding("<Keyboard>/f");
        
        // Interact
        InputAction interactAction = playerMap.AddAction("Interact", InputActionType.Button);
        interactAction.AddBinding("<Keyboard>/e");
        
        // Inventory
        InputAction inventoryAction = playerMap.AddAction("Inventory", InputActionType.Button);
        inventoryAction.AddBinding("<Keyboard>/tab");
        
        // UI Action Map
        InputActionMap uiMap = asset.AddActionMap("UI");
        
        // Pause
        InputAction pauseAction = uiMap.AddAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        
        // 保存资源
        AssetDatabase.CreateAsset(asset, inputPath);
        AssetDatabase.SaveAssets();
        
        Debug.Log($"  创建Input Actions: {inputPath}");
        Debug.Log("Input Actions创建完成");
    }
    
    [MenuItem("Tools/Backrooms Setup/5. Create Materials")]
    public static void CreateMaterials()
    {
        Debug.Log("创建材质...");
        
        string materialsPath = "Assets/Materials";
        
        if (!AssetDatabase.IsValidFolder(materialsPath))
        {
            AssetDatabase.CreateFolder("Assets", "Materials");
        }
        
        // 墙壁材质
        Material wallMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        wallMat.color = new Color(1f, 0.99f, 0.82f); // 淡黄色
        wallMat.SetFloat("_Smoothness", 0.3f);
        AssetDatabase.CreateAsset(wallMat, $"{materialsPath}/WallMaterial.mat");
        Debug.Log("  创建材质: WallMaterial");
        
        // 地板材质
        Material floorMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        floorMat.color = new Color(0.78f, 0.75f, 0.59f); // 灰黄色
        floorMat.SetFloat("_Smoothness", 0.1f);
        AssetDatabase.CreateAsset(floorMat, $"{materialsPath}/FloorMaterial.mat");
        Debug.Log("  创建材质: FloorMaterial");
        
        // 天花板材质
        Material ceilingMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        ceilingMat.color = new Color(0.7f, 0.7f, 0.7f); // 浅灰色
        ceilingMat.SetFloat("_Smoothness", 0.2f);
        AssetDatabase.CreateAsset(ceilingMat, $"{materialsPath}/CeilingMaterial.mat");
        Debug.Log("  创建材质: CeilingMaterial");
        
        // 钥匙材质
        Material keyMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        keyMat.color = new Color(1f, 0.84f, 0f); // 金色
        keyMat.SetFloat("_Metallic", 0.8f);
        keyMat.SetFloat("_Smoothness", 0.5f);
        AssetDatabase.CreateAsset(keyMat, $"{materialsPath}/KeyMaterial.mat");
        Debug.Log("  创建材质: KeyMaterial");
        
        // 电池材质
        Material batteryMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        batteryMat.color = new Color(0f, 0.8f, 0.2f); // 绿色
        batteryMat.SetFloat("_Metallic", 0.3f);
        AssetDatabase.CreateAsset(batteryMat, $"{materialsPath}/BatteryMaterial.mat");
        Debug.Log("  创建材质: BatteryMaterial");
        
        // 敌人材质
        Material enemyMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        enemyMat.color = new Color(0.1f, 0.1f, 0.1f); // 黑色
        AssetDatabase.CreateAsset(enemyMat, $"{materialsPath}/EnemyMaterial.mat");
        Debug.Log("  创建材质: EnemyMaterial");
        
        AssetDatabase.SaveAssets();
        Debug.Log("材质创建完成");
    }
    
    [MenuItem("Tools/Backrooms Setup/6. Create Prefabs")]
    public static void CreatePrefabs()
    {
        Debug.Log("创建预制体...");
        
        string prefabsPath = "Assets/Prefabs";
        string itemsPath = $"{prefabsPath}/Items";
        string enemiesPath = $"{prefabsPath}/Enemies";
        
        // 创建文件夹
        if (!AssetDatabase.IsValidFolder(prefabsPath))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        if (!AssetDatabase.IsValidFolder(itemsPath))
        {
            AssetDatabase.CreateFolder(prefabsPath, "Items");
        }
        if (!AssetDatabase.IsValidFolder(enemiesPath))
        {
            AssetDatabase.CreateFolder(prefabsPath, "Enemies");
        }
        
        // 加载材质
        Material wallMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WallMaterial.mat");
        Material floorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/FloorMaterial.mat");
        Material ceilingMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/CeilingMaterial.mat");
        Material keyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/KeyMaterial.mat");
        Material batteryMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/BatteryMaterial.mat");
        Material enemyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/EnemyMaterial.mat");
        
        // 创建墙壁预制体
        CreateWallPrefab(prefabsPath, wallMat);
        
        // 创建地板预制体
        CreateFloorPrefab(prefabsPath, floorMat);
        
        // 创建天花板预制体
        CreateCeilingPrefab(prefabsPath, ceilingMat);
        
        // 创建钥匙预制体
        CreateKeyPrefab(itemsPath, keyMat);
        
        // 创建电池预制体
        CreateBatteryPrefab(itemsPath, batteryMat);
        
        // 创建敌人预制体
        CreateEnemyPrefabs(enemiesPath, enemyMat);
        
        AssetDatabase.SaveAssets();
        Debug.Log("预制体创建完成");
    }
    
    private static void CreateWallPrefab(string path, Material material)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.tag = "Wall";
        wall.layer = LayerMask.NameToLayer("Wall");
        
        if (material != null)
            wall.GetComponent<Renderer>().material = material;
        
        PrefabUtility.SaveAsPrefabAsset(wall, $"{path}/Wall.prefab");
        DestroyImmediate(wall);
        
        Debug.Log("  创建预制体: Wall");
    }
    
    private static void CreateFloorPrefab(string path, Material material)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.tag = "Ground";
        floor.layer = LayerMask.NameToLayer("Ground");
        
        if (material != null)
            floor.GetComponent<Renderer>().material = material;
        
        PrefabUtility.SaveAsPrefabAsset(floor, $"{path}/Floor.prefab");
        DestroyImmediate(floor);
        
        Debug.Log("  创建预制体: Floor");
    }
    
    private static void CreateCeilingPrefab(string path, Material material)
    {
        GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ceiling.name = "Ceiling";
        ceiling.transform.rotation = Quaternion.Euler(180, 0, 0);
        
        if (material != null)
            ceiling.GetComponent<Renderer>().material = material;
        
        PrefabUtility.SaveAsPrefabAsset(ceiling, $"{path}/Ceiling.prefab");
        DestroyImmediate(ceiling);
        
        Debug.Log("  创建预制体: Ceiling");
    }
    
    private static void CreateKeyPrefab(string path, Material material)
    {
        GameObject key = GameObject.CreatePrimitive(PrimitiveType.Cube);
        key.name = "KeyCard";
        key.transform.localScale = new Vector3(0.2f, 0.2f, 0.05f);
        key.tag = "Item";
        key.layer = LayerMask.NameToLayer("Interactable");
        
        BoxCollider collider = key.GetComponent<BoxCollider>();
        collider.isTrigger = true;
        
        if (material != null)
            key.GetComponent<Renderer>().material = material;
        
        // 添加PickupItem脚本（如果存在）
        var pickupScript = System.Type.GetType("PickupItem");
        if (pickupScript != null)
        {
            key.AddComponent(pickupScript);
        }
        
        PrefabUtility.SaveAsPrefabAsset(key, $"{path}/KeyCard.prefab");
        DestroyImmediate(key);
        
        Debug.Log("  创建预制体: KeyCard");
    }
    
    private static void CreateBatteryPrefab(string path, Material material)
    {
        GameObject battery = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        battery.name = "Battery";
        battery.transform.localScale = new Vector3(0.05f, 0.1f, 0.05f);
        battery.tag = "Item";
        battery.layer = LayerMask.NameToLayer("Interactable");
        
        CapsuleCollider collider = battery.GetComponent<CapsuleCollider>();
        collider.isTrigger = true;
        
        if (material != null)
            battery.GetComponent<Renderer>().material = material;
        
        PrefabUtility.SaveAsPrefabAsset(battery, $"{path}/Battery.prefab");
        DestroyImmediate(battery);
        
        Debug.Log("  创建预制体: Battery");
    }
    
    private static void CreateEnemyPrefabs(string path, Material material)
    {
        // Stalker
        GameObject stalker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        stalker.name = "Stalker";
        stalker.tag = "Enemy";
        stalker.layer = LayerMask.NameToLayer("Enemy");
        stalker.transform.localScale = new Vector3(1f, 2f, 1f);
        
        if (material != null)
            stalker.GetComponent<Renderer>().material = material;
        
        stalker.AddComponent<UnityEngine.AI.NavMeshAgent>();
        var stalkerScript = System.Type.GetType("StalkerEntity");
        if (stalkerScript != null)
        {
            stalker.AddComponent(stalkerScript);
        }
        stalker.AddComponent<AudioSource>();
        
        PrefabUtility.SaveAsPrefabAsset(stalker, $"{path}/Stalker.prefab");
        DestroyImmediate(stalker);
        
        Debug.Log("  创建预制体: Stalker");
        
        // Wanderer
        GameObject wanderer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        wanderer.name = "Wanderer";
        wanderer.tag = "Enemy";
        wanderer.layer = LayerMask.NameToLayer("Enemy");
        wanderer.transform.localScale = new Vector3(1f, 2f, 1f);
        
        if (material != null)
            wanderer.GetComponent<Renderer>().material = material;
        
        wanderer.AddComponent<UnityEngine.AI.NavMeshAgent>();
        var wandererScript = System.Type.GetType("WandererEntity");
        if (wandererScript != null)
        {
            wanderer.AddComponent(wandererScript);
        }
        wanderer.AddComponent<AudioSource>();
        
        PrefabUtility.SaveAsPrefabAsset(wanderer, $"{path}/Wanderer.prefab");
        DestroyImmediate(wanderer);
        
        Debug.Log("  创建预制体: Wanderer");
        
        // Ambusher
        GameObject ambusher = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        ambusher.name = "Ambusher";
        ambusher.tag = "Enemy";
        ambusher.layer = LayerMask.NameToLayer("Enemy");
        ambusher.transform.localScale = new Vector3(1.5f, 1f, 1.5f);
        
        if (material != null)
            ambusher.GetComponent<Renderer>().material = material;
        
        ambusher.AddComponent<UnityEngine.AI.NavMeshAgent>();
        var ambusherScript = System.Type.GetType("AmbusherEntity");
        if (ambusherScript != null)
        {
            ambusher.AddComponent(ambusherScript);
        }
        ambusher.AddComponent<AudioSource>();
        
        PrefabUtility.SaveAsPrefabAsset(ambusher, $"{path}/Ambusher.prefab");
        DestroyImmediate(ambusher);
        
        Debug.Log("  创建预制体: Ambusher");
    }
    
    [MenuItem("Tools/Backrooms Setup/7. Create ScriptableObjects")]
    public static void CreateScriptableObjects()
    {
        Debug.Log("创建ScriptableObjects...");
        
        string path = "Assets/ScriptableObjects";
        
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        }
        
        // 这里需要先创建ItemData类，然后才能创建实例
        // 暂时跳过，让用户手动创建
        
        Debug.Log("ScriptableObjects准备完成（需要手动创建ItemData）");
    }
    
    [MenuItem("Tools/Backrooms Setup/Create Test Scene")]
    public static void CreateTestScene()
    {
        Debug.Log("创建测试场景...");
        
        // 创建新场景
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        
        // 删除默认摄像机
        GameObject defaultCamera = GameObject.Find("Main Camera");
        if (defaultCamera != null)
        {
            DestroyImmediate(defaultCamera);
        }
        
        // 创建地面
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(10f, 1f, 10f);
        ground.tag = "Ground";
        ground.layer = LayerMask.NameToLayer("Ground");
        
        Material floorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/FloorMaterial.mat");
        if (floorMat != null)
            ground.GetComponent<Renderer>().material = floorMat;
        
        // 创建几面墙
        CreateTestWalls();
        
        // 创建玩家
        CreatePlayer();
        
        // 创建GameManager
        CreateGameManager();
        
        // 创建UI
        CreateUI();
        
        // 创建光源
        GameObject light = new GameObject("Directional Light");
        Light lightComp = light.AddComponent<Light>();
        lightComp.type = LightType.Directional;
        lightComp.intensity = 0.3f;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        
        // 保存场景
        string scenePath = "Assets/Scenes/TestScene.unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }
        
        EditorSceneManager.SaveScene(scene, scenePath);
        
        Debug.Log($"测试场景创建完成: {scenePath}");
        
        EditorUtility.DisplayDialog(
            "测试场景创建完成",
            "测试场景已创建！\n\n" +
            "场景包含：\n" +
            "- 地面和墙壁\n" +
            "- 玩家（需要配置Input）\n" +
            "- GameManager\n" +
            "- UI Canvas\n\n" +
            "下一步：\n" +
            "1. 选择Player物体\n" +
            "2. 配置Player Input组件\n" +
            "3. 运行游戏测试",
            "确定"
        );
    }
    
    private static void CreateTestWalls()
    {
        Material wallMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WallMaterial.mat");
        
        // 前墙
        CreateWall("Wall_Front", new Vector3(0, 1.5f, 10), new Vector3(20, 3, 0.3f), wallMat);
        
        // 后墙
        CreateWall("Wall_Back", new Vector3(0, 1.5f, -10), new Vector3(20, 3, 0.3f), wallMat);
        
        // 左墙
        CreateWall("Wall_Left", new Vector3(-10, 1.5f, 0), new Vector3(0.3f, 3, 20), wallMat);
        
        // 右墙
        CreateWall("Wall_Right", new Vector3(10, 1.5f, 0), new Vector3(0.3f, 3, 20), wallMat);
        
        // 内部墙壁
        CreateWall("Wall_Inner1", new Vector3(0, 1.5f, 0), new Vector3(10, 3, 0.3f), wallMat);
        CreateWall("Wall_Inner2", new Vector3(5, 1.5f, -5), new Vector3(0.3f, 3, 10), wallMat);
    }
    
    private static void CreateWall(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.tag = "Wall";
        wall.layer = LayerMask.NameToLayer("Wall");
        
        if (material != null)
            wall.GetComponent<Renderer>().material = material;
    }
    
    private static void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.layer = LayerMask.NameToLayer("Player");
        player.transform.position = new Vector3(0, 1f, -8f);
        
        // 添加CharacterController
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 0.9f, 0);
        controller.radius = 0.3f;
        controller.height = 1.8f;
        
        // 添加脚本
        var fpController = System.Type.GetType("FirstPersonController");
        if (fpController != null)
            player.AddComponent(fpController);
        
        var flashlight = System.Type.GetType("FlashlightController");
        if (flashlight != null)
            player.AddComponent(flashlight);
        
        var sanity = System.Type.GetType("SanitySystem");
        if (sanity != null)
            player.AddComponent(sanity);
        
        player.AddComponent<AudioSource>();
        
        // 创建摄像机
        GameObject cameraObj = new GameObject("Camera");
        cameraObj.transform.parent = player.transform;
        cameraObj.transform.localPosition = new Vector3(0, 0.6f, 0);
        
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 100f;
        
        cameraObj.AddComponent<AudioListener>();
        
        // 创建手电筒
        GameObject flashlightObj = new GameObject("Flashlight");
        flashlightObj.transform.parent = cameraObj.transform;
        flashlightObj.transform.localPosition = Vector3.zero;
        
        Light flashlightLight = flashlightObj.AddComponent<Light>();
        flashlightLight.type = LightType.Spot;
        flashlightLight.range = 15f;
        flashlightLight.spotAngle = 60f;
        flashlightLight.intensity = 15f;
        flashlightLight.color = new Color(1f, 0.95f, 0.8f);
        
        // 创建GroundCheck
        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.parent = player.transform;
        groundCheck.transform.localPosition = new Vector3(0, -1f, 0);
    }
    
    private static void CreateGameManager()
    {
        GameObject gameManager = new GameObject("GameManager");
        
        var gmScript = System.Type.GetType("GameManager");
        if (gmScript != null)
            gameManager.AddComponent(gmScript);
    }
    
    private static void CreateUI()
    {
        // 创建Canvas
        GameObject canvas = new GameObject("Canvas");
        Canvas canvasComp = canvas.AddComponent<Canvas>();
        canvasComp.renderMode = RenderMode.ScreenSpaceOverlay;
        
        UnityEngine.UI.CanvasScaler scaler = canvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        // 添加UIManager脚本
        var uiManagerScript = System.Type.GetType("UIManager");
        if (uiManagerScript != null)
            canvas.AddComponent(uiManagerScript);
    }
}
