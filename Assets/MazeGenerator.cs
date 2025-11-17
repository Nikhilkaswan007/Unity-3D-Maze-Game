using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("Maze Settings")]
    public int mazeWidth = 20;
    public int mazeHeight = 20;
    public float cellSize = 1f;
    
    [Header("Prefabs")]
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject ballPrefab;

    public GameObject goalPrefab;

    
    [Header("Materials (Optional)")]
    public Material wallMaterial;
    public Material floorMaterial;
    
    private bool[,] maze;
    private GameObject mazeParent;
    
    void Start()
    {
        GenerateNewMaze();
    }

    void Update()
    {
        // Press R to generate a new maze during gameplay
        if (Input.GetKeyDown(KeyCode.R))
        {
            GenerateNewMaze();
        }
    }
    

    private void PlaceGoal()
{
    if (goalPrefab != null)
    {
        Vector3 endPosition = new Vector3((mazeWidth - 2) * cellSize, 1f, (mazeHeight - 2) * cellSize);
        Instantiate(goalPrefab, endPosition, Quaternion.identity, mazeParent.transform);
    }
}


    public void GenerateNewMaze()
    {
        // Clear existing maze
        if (mazeParent != null)
        {
            DestroyImmediate(mazeParent);
        }

        // Create new parent for maze objects
        mazeParent = new GameObject("Generated Maze");

        // Generate maze data
        maze = GenerateMazeData(mazeWidth, mazeHeight);

        // Build the physical maze
        BuildMaze();

        // Place the ball at the start position
        PlaceBall();

        PlaceGoal();
    }
    
    
    
    private bool[,] GenerateMazeData(int width, int height)
    {
        // Initialize maze (true = wall, false = path)
        bool[,] mazeData = new bool[width, height];
        
        // Fill with walls initially
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                mazeData[x, y] = true;
            }
        }
        
        // Use recursive backtracking to carve paths
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        Vector2Int current = new Vector2Int(1, 1);
        mazeData[current.x, current.y] = false; // Mark as path
        
        while (true)
        {
            List<Vector2Int> neighbors = GetUnvisitedNeighbors(current, mazeData, width, height);
            
            if (neighbors.Count > 0)
            {
                // Choose random neighbor
                Vector2Int next = neighbors[Random.Range(0, neighbors.Count)];
                
                // Remove wall between current and next
                Vector2Int wall = new Vector2Int(
                    current.x + (next.x - current.x) / 2,
                    current.y + (next.y - current.y) / 2
                );
                
                mazeData[wall.x, wall.y] = false;
                mazeData[next.x, next.y] = false;
                
                stack.Push(current);
                current = next;
            }
            else if (stack.Count > 0)
            {
                current = stack.Pop();
            }
            else
            {
                break;
            }
        }
        
        // Ensure start and end points are open
        mazeData[1, 1] = false; // Start
        mazeData[width - 2, height - 2] = false; // End
        
        return mazeData;
    }
    
    private List<Vector2Int> GetUnvisitedNeighbors(Vector2Int current, bool[,] mazeData, int width, int height)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        
        // Check all four directions (2 cells away to leave room for walls)
        Vector2Int[] directions = {
            new Vector2Int(0, 2),  // Up
            new Vector2Int(2, 0),  // Right
            new Vector2Int(0, -2), // Down
            new Vector2Int(-2, 0)  // Left
        };
        
        foreach (Vector2Int dir in directions)
        {
            Vector2Int neighbor = current + dir;
            
            if (neighbor.x > 0 && neighbor.x < width - 1 && 
                neighbor.y > 0 && neighbor.y < height - 1 && 
                mazeData[neighbor.x, neighbor.y] == true)
            {
                neighbors.Add(neighbor);
            }
        }
        
        return neighbors;
    }
    
    private void BuildMaze()
    {
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int z = 0; z < mazeHeight; z++)
            {
                Vector3 position = new Vector3(x * cellSize, 0, z * cellSize);
                
                if (maze[x, z]) // Wall
                {
                    GameObject wall = Instantiate(wallPrefab, position, Quaternion.identity, mazeParent.transform);
                    wall.name = $"Wall_{x}_{z}";
                    
                    // Apply wall material if provided
                    if (wallMaterial != null)
                    {
                        Renderer renderer = wall.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material = wallMaterial;
                        }
                    }
                }
                else // Floor/Path
                {
                    if (floorPrefab != null)
                    {
                        GameObject floor = Instantiate(floorPrefab, position, Quaternion.identity, mazeParent.transform);
                        floor.name = $"Floor_{x}_{z}";
                        
                        // Apply floor material if provided
                        if (floorMaterial != null)
                        {
                            Renderer renderer = floor.GetComponent<Renderer>();
                            if (renderer != null)
                            {
                                renderer.material = floorMaterial;
                            }
                        }
                    }
                }
            }
        }
    }
    
    private void PlaceBall()
    {
        if (ballPrefab != null)
        {
            // Find or create the ball
            GameObject existingBall = GameObject.FindWithTag("Player");
            if (existingBall != null)
            {
                // Move existing ball to start position
                Vector3 startPosition = new Vector3(1 * cellSize, 1f, 1 * cellSize);
                existingBall.transform.position = startPosition;
                
                // Reset ball velocity if it has a Rigidbody
                Rigidbody rb = existingBall.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
            else
            {
                // Create new ball
                Vector3 startPosition = new Vector3(1 * cellSize, 1f, 1 * cellSize);
                GameObject ball = Instantiate(ballPrefab, startPosition, Quaternion.identity);
                ball.tag = "Player";
                ball.name = "Ball";
            }
        }
    }
    
    // Public method to check if position is a wall (useful for other scripts)
    public bool IsWall(int x, int z)
    {
        if (x < 0 || x >= mazeWidth || z < 0 || z >= mazeHeight)
            return true;
        return maze[x, z];
    }
    
    // Get world position from maze coordinates
    public Vector3 GetWorldPosition(int x, int z)
    {
        return new Vector3(x * cellSize, 0, z * cellSize);
    }
}