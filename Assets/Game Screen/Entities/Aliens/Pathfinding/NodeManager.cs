using System.Collections.Generic;
using UnityEngine;

public class NodeManager : MonoBehaviour
{
    // Stores the list of rows (i.e. a grid) of nodes
    public List<List<Node>> nodes = new(); 

    // Nodes per pixel
    private float nodeDensity; 

    // Dimesions of the node grid
    private float xSize;        
    private float ySize;


    private void Start()
    {
        nodeDensity = JSONManager.gameData.AlienStats.PathFindingSettings.NodeDensity;
        xSize = JSONManager.gameData.AlienStats.PathFindingSettings.XSize;
        ySize = JSONManager.gameData.AlienStats.PathFindingSettings.YSize;

        CreateNodeGrid();
        AddNodeNeighbours();
    }
    
   


    // Finds the closest enabled node to an entity
    public Node FindClosestEnabledNode(Vector2 entityPos)
    {
        // Declaration of closestNode
        Node closestNode = null;

        // Sets closest distance to infinity
        float minDist = float.PositiveInfinity;

        // Iterates through all nodes
        foreach (var row in nodes)
        {
            foreach (var node in row)
            {
                // Only consider enabled nodes
                if (node.nodeEnabled)
                {
                    // Works out the distance between the entity and node
                    float dist = Vector2.Distance(entityPos, node.position);

                    // If the distance found is shorter than the shortest recorded distance
                    if (dist < minDist)
                    {
                        // Replace the shortest distance
                        minDist = dist;

                        // Set this node to the closest node
                        closestNode = node;
                    }
                }
            }
        }
        return closestNode;
    }






    // Checks if a node is colliding with an object
    // Disables it if so
    public void DisableNodesOnPlanets(Node node)
    {
        // Gets the collider (if any) that the node is colliding with
        Collider2D collider = Physics2D.OverlapCircle(node.position, 0.1f);

        if (collider != null && collider.CompareTag("planet"))
        {
            // Disable node if an asteroid collides with it
            node.nodeEnabled = false; 
        }
        else
        {
            // Enable node if not colliding
            node.nodeEnabled = true; 
        }
    }








    // Creates the grid of nodes
    private void CreateNodeGrid()
    {
        // Works out the node counts and spacing
        int xNodeCount = Mathf.RoundToInt(xSize * nodeDensity);
        int yNodeCount = Mathf.RoundToInt(ySize * nodeDensity);
        float nodeSpacing = 1 / nodeDensity;

        // Positions to start filling the grid with nodes
        float xPos = -xSize / 2;
        float yPos = -ySize / 2;

        // Iterates through each row
        for (int i = 0; i < yNodeCount; i++)
        {
            // Creates a new row
            List<Node> nodeRow = new();

            // Iterates through each column
            for (int j = 0; j < xNodeCount; j++)
            {
                // Create a new node with xPos & yPos
                Node node = new(xPos, yPos);

                // Disable node if on planet
                DisableNodesOnPlanets(node);

                // Store node in the list
                nodeRow.Add(node);

                // Increase xPos
                xPos += nodeSpacing;
            }

            // Reset xPos
            xPos = -xSize / 2;

            // Increase yPos
            yPos += nodeSpacing;

            // Add the row of nodes to the grid
            nodes.Add(nodeRow);
        }
    }


    // Adds neighbours to each node
    private void AddNodeNeighbours()
    {
        int rowCount = nodes.Count;
        int colCount = nodes[0].Count;

        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < colCount; j++)
            {
                Node node = nodes[i][j];

                // Adds cardinal neighbors (up, down, left, right)

                // If it's not the top row, add a neighbour above
                if (i > 0) 
                {
                    node.neighbours.Add(nodes[i - 1][j], 1); // Up
                }

                // If it's not the bottom row, add a neighbour below
                if (i < rowCount - 1) 
                {
                    node.neighbours.Add(nodes[i + 1][j], 1); // Down
                }

                // If it's not the leftmost column, add a neighbour to the left
                if (j > 0) 
                {
                    node.neighbours.Add(nodes[i][j - 1], 1); // Left
                }

                // If it's not the rightmost column, add a neighbour to the right
                if (j < colCount - 1)
                {
                    node.neighbours.Add(nodes[i][j + 1], 1); // Right
                }



                // Adds diagonal neighbors

                // If it's not in the first row or first column, add a neighbour to the top left
                if (i > 0 && j > 0) 
                {
                    node.neighbours.Add(nodes[i - 1][j - 1], Mathf.Sqrt(2)); // Top left
                }

                // If it's not in the first row or last column, add a neighbour to the top right
                if (i > 0 && j < colCount - 1) 
                {
                    node.neighbours.Add(nodes[i - 1][j + 1], Mathf.Sqrt(2)); // Top right
                }

                // If it's not in the last row or first column, add a neighbour to the bottom left
                if (i < rowCount - 1 && j > 0)
                {
                    node.neighbours.Add(nodes[i + 1][j - 1], Mathf.Sqrt(2)); // Bottom left
                }

                // If it's not in the last row or last column, add a neighbour to the bottom right
                if (i < rowCount - 1 && j < colCount - 1)
                {
                    node.neighbours.Add(nodes[i + 1][j + 1], Mathf.Sqrt(2)); // Bottom right
                }
            }
        }
    }
}
