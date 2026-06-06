using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 程序化迷宫生成器
/// 使用递归回溯算法生成随机迷宫
/// </summary>
public class MazeGenerator : MonoBehaviour
{
    [Header("迷宫设置")]
    [SerializeField] private int mazeWidth = 20;
    [SerializeField] private int mazeHeight = 20;
    [SerializeField] private float cellSize = 4f;
    [SerializeField] private float wallHeight = 3f;
    [SerializeField] private float wallThickness = 0.3f;
    
    [Header("预制体")]
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject ceilingPrefab;
    [SerializeField] private GameObject startZonePrefab;
    [SerializeField] private GameObject exitZonePrefab;
    [SerializeField] private GameObject[] decorationPrefabs;
    
    [Header("生成设置")]
    [SerializeField] private bool generateOnStart = true;
    [SerializeField] private int randomSeed = -1;
    [SerializeField] private float decorationDensity = 0.1f;
    
    [Header("光照")]
    [SerializeField] private Light[] flickeringLights;
    [SerializeField] private float flickerMinIntensity = 0.5f;
    [SerializeField] private float flickerMaxIntensity = 1.5f;
    [SerializeField] private float flickerSpeed = 2f;
    
    // 迷宫数据
    private MazeCell[,] maze;
    private List<GameObject> generatedObjects = new List<GameObject>();
    private Vector2Int startCell;
    private Vector2Int exitCell;
    
    // 属性访问器
    public int Width => mazeWidth;
    public int Height => mazeHeight;
    public float CellSize => cellSize;
    public Vector2Int StartCell => startCell;
    public Vector2Int ExitCell => exitCell;
    
    public delegate void MazeEvent();
    public event MazeEvent OnMazeGenerated;
    
    private void Start()
    {
        if (generateOnStart)
        {
            GenerateMaze();
        }
    }
    
    private void Update()
    {
        HandleLightFlicker();
    }
    
    /// <summary>
    /// 生成迷宫
    /// </summary>
    [ContextMenu("Generate Maze")]
    public void GenerateMaze()
    {
        // 清除之前的迷宫
        ClearMaze();
        
        // 设置随机种子
        if (randomSeed >= 0)
        {
            Random.InitState(randomSeed);
        }
        
        // 初始化迷宫网格
        InitializeMaze();
        
        // 使用递归回溯算法生成迷宫
        GenerateMazeAlgorithm();
        
        // 设置起点和终点
        SetupStartAndExit();
        
        // 构建迷宫3D网格
        BuildMaze();
        
        // 添加装饰
        AddDecorations();
        
        // 触发事件
        OnMazeGenerated?.Invoke();
        
        Debug.Log($"Maze generated: {mazeWidth}x{mazeHeight}");
    }
    
    /// <summary>
    /// 清除现有迷宫
    /// </summary>
    [ContextMenu("Clear Maze")]
    public void ClearMaze()
    {
        foreach (GameObject obj in generatedObjects)
        {
            if (obj != null)
            {
                DestroyImmediate(obj);
            }
        }
        
        generatedObjects.Clear();
        maze = null;
    }
    
    /// <summary>
    /// 初始化迷宫网格
    /// </summary>
    private void InitializeMaze()
    {
        maze = new MazeCell[mazeWidth, mazeHeight];
        
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                maze[x, y] = new MazeCell(x, y);
            }
        }
    }
    
    /// <summary>
    /// 递归回溯算法生成迷宫
    /// </summary>
    private void GenerateMazeAlgorithm()
    {
        // 从随机位置开始
        int startX = Random.Range(0, mazeWidth);
        int startY = Random.Range(0, mazeHeight);
        
        // 使用栈进行迭代（避免递归栈溢出）
        Stack<MazeCell> stack = new Stack<MazeCell>();
        MazeCell current = maze[startX, startY];
        current.Visited = true;
        stack.Push(current);
        
        while (stack.Count > 0)
        {
            current = stack.Peek();
            
            // 获取未访问的邻居
            List<MazeCell> neighbors = GetUnvisitedNeighbors(current);
            
            if (neighbors.Count > 0)
            {
                // 随机选择一个邻居
                MazeCell next = neighbors[Random.Range(0, neighbors.Count)];
                
                // 移除墙壁
                RemoveWallBetween(current, next);
                
                // 标记为已访问
                next.Visited = true;
                stack.Push(next);
            }
            else
            {
                // 回溯
                stack.Pop();
            }
        }
    }
    
    /// <summary>
    /// 获取未访问的邻居单元格
    /// </summary>
    private List<MazeCell> GetUnvisitedNeighbors(MazeCell cell)
    {
        List<MazeCell> neighbors = new List<MazeCell>();
        
        int x = cell.X;
        int y = cell.Y;
        
        // 上
        if (y > 0 && !maze[x, y - 1].Visited)
        {
            neighbors.Add(maze[x, y - 1]);
        }
        
        // 下
        if (y < mazeHeight - 1 && !maze[x, y + 1].Visited)
        {
            neighbors.Add(maze[x, y + 1]);
        }
        
        // 左
        if (x > 0 && !maze[x - 1, y].Visited)
        {
            neighbors.Add(maze[x - 1, y]);
        }
        
        // 右
        if (x < mazeWidth - 1 && !maze[x + 1, y].Visited)
        {
            neighbors.Add(maze[x + 1, y]);
        }
        
        return neighbors;
    }
    
    /// <summary>
    /// 移除两个单元格之间的墙壁
    /// </summary>
    private void RemoveWallBetween(MazeCell current, MazeCell next)
    {
        int dx = next.X - current.X;
        int dy = next.Y - current.Y;
        
        if (dx == 1)
        {
            current.Walls[1] = false; // 移除右墙
            next.Walls[3] = false;    // 移除左墙
        }
        else if (dx == -1)
        {
            current.Walls[3] = false; // 移除左墙
            next.Walls[1] = false;    // 移除右墙
        }
        else if (dy == 1)
        {
            current.Walls[2] = false; // 移除下墙
            next.Walls[0] = false;    // 移除上墙
        }
        else if (dy == -1)
        {
            current.Walls[0] = false; // 移除上墙
            next.Walls[2] = false;    // 移除下墙
        }
    }
    
    /// <summary>
    /// 设置起点和终点
    /// </summary>
    private void SetupStartAndExit()
    {
        // 起点在左下角
        startCell = new Vector2Int(0, 0);
        
        // 终点在右上角
        exitCell = new Vector2Int(mazeWidth - 1, mazeHeight - 1);
        
        // 确保起点和终点有入口
        maze[startCell.x, startCell.y].Walls[3] = false; // 左侧入口
        maze[exitCell.x, exitCell.y].Walls[1] = false;  // 右侧出口
    }
    
    /// <summary>
    /// 构建3D迷宫网格
    /// </summary>
    private void BuildMaze()
    {
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                Vector3 cellPosition = new Vector3(x * cellSize, 0, y * cellSize);
                MazeCell cell = maze[x, y];
                
                // 创建地板
                if (floorPrefab != null)
                {
                    GameObject floor = Instantiate(floorPrefab, cellPosition, Quaternion.identity, transform);
                    floor.name = $"Floor_{x}_{y}";
                    generatedObjects.Add(floor);
                }
                
                // 创建天花板
                if (ceilingPrefab != null)
                {
                    GameObject ceiling = Instantiate(ceilingPrefab, cellPosition + Vector3.up * wallHeight, Quaternion.identity, transform);
                    ceiling.name = $"Ceiling_{x}_{y}";
                    generatedObjects.Add(ceiling);
                }
                
                // 创建墙壁
                BuildWalls(cell, cellPosition);
            }
        }
        
        // 创建起点和终点区域
        CreateSpecialZones();
    }
    
    /// <summary>
    /// 构建单元格的墙壁
    /// </summary>
    private void BuildWalls(MazeCell cell, Vector3 position)
    {
        if (wallPrefab == null) return;
        
        // 墙壁方向：上、右、下、左
        Vector3[] wallDirections = {
            Vector3.forward,  // 上
            Vector3.right,    // 右
            Vector3.back,     // 下
            Vector3.left      // 左
        };
        
        float[] wallRotations = { 0, 90, 180, 270 };
        
        for (int i = 0; i < 4; i++)
        {
            if (cell.Walls[i])
            {
                Vector3 wallPosition = position + wallDirections[i] * (cellSize * 0.5f) + Vector3.up * (wallHeight * 0.5f);
                Quaternion rotation = Quaternion.Euler(0, wallRotations[i], 0);
                
                GameObject wall = Instantiate(wallPrefab, wallPosition, rotation, transform);
                wall.name = $"Wall_{cell.X}_{cell.Y}_{i}";
                
                // 设置墙壁缩放
                Vector3 scale = new Vector3(cellSize, wallHeight, wallThickness);
                wall.transform.localScale = scale;
                
                generatedObjects.Add(wall);
            }
        }
    }
    
    /// <summary>
    /// 创建特殊区域（起点和终点）
    /// </summary>
    private void CreateSpecialZones()
    {
        // 起点
        if (startZonePrefab != null)
        {
            Vector3 startPos = new Vector3(startCell.x * cellSize, 0, startCell.y * cellSize);
            GameObject start = Instantiate(startZonePrefab, startPos, Quaternion.identity, transform);
            start.name = "StartZone";
            generatedObjects.Add(start);
        }
        
        // 终点
        if (exitZonePrefab != null)
        {
            Vector3 exitPos = new Vector3(exitCell.x * cellSize, 0, exitCell.y * cellSize);
            GameObject exit = Instantiate(exitZonePrefab, exitPos, Quaternion.identity, transform);
            exit.name = "ExitZone";
            generatedObjects.Add(exit);
        }
    }
    
    /// <summary>
    /// 添加装饰物
    /// </summary>
    private void AddDecorations()
    {
        if (decorationPrefabs == null || decorationPrefabs.Length == 0) return;
        
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                // 根据密度随机添加装饰
                if (Random.value < decorationDensity)
                {
                    MazeCell cell = maze[x, y];
                    Vector3 position = new Vector3(
                        x * cellSize + Random.Range(-cellSize * 0.3f, cellSize * 0.3f),
                        0,
                        y * cellSize + Random.Range(-cellSize * 0.3f, cellSize * 0.3f)
                    );
                    
                    GameObject decoration = Instantiate(
                        decorationPrefabs[Random.Range(0, decorationPrefabs.Length)],
                        position,
                        Quaternion.Euler(0, Random.Range(0, 360), 0),
                        transform
                    );
                    
                    decoration.name = $"Decoration_{x}_{y}";
                    generatedObjects.Add(decoration);
                }
            }
        }
    }
    
    /// <summary>
    /// 处理灯光闪烁效果
    /// </summary>
    private void HandleLightFlicker()
    {
        if (flickeringLights == null) return;
        
        foreach (Light light in flickeringLights)
        {
            if (light != null)
            {
                float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0);
                light.intensity = Mathf.Lerp(flickerMinIntensity, flickerMaxIntensity, noise);
            }
        }
    }
    
    /// <summary>
    /// 获取单元格的世界坐标
    /// </summary>
    public Vector3 GetCellWorldPosition(int x, int y)
    {
        return new Vector3(x * cellSize, 0, y * cellSize);
    }
    
    /// <summary>
    /// 检查指定方向是否有墙
    /// </summary>
    public bool HasWall(int x, int y, int direction)
    {
        if (x < 0 || x >= mazeWidth || y < 0 || y >= mazeHeight)
        {
            return true;
        }
        
        return maze[x, y].Walls[direction];
    }
    
    /// <summary>
    /// 获取迷宫边界
    /// </summary>
    public Bounds GetMazeBounds()
    {
        Vector3 center = new Vector3(mazeWidth * cellSize * 0.5f, wallHeight * 0.5f, mazeHeight * cellSize * 0.5f);
        Vector3 size = new Vector3(mazeWidth * cellSize, wallHeight, mazeHeight * cellSize);
        
        return new Bounds(center, size);
    }
}

/// <summary>
/// 迷宫单元格数据结构
/// </summary>
public class MazeCell
{
    public int X { get; }
    public int Y { get; }
    public bool Visited { get; set; }
    public bool[] Walls { get; } // 上、右、下、左
    
    public MazeCell(int x, int y)
    {
        X = x;
        Y = y;
        Visited = false;
        Walls = new bool[4] { true, true, true, true };
    }
}
