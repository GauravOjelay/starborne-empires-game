using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class AStar : MonoBehaviour
{
    // Get the node manager class
    public NodeManager nodeManager;

    // Get the player's game object
    private GameObject player;

    // Stores the current path
    public List<Node> nodePath = new();

    // Stores the previous path
    public List<Node> previousNodePath;

    private void Start()
    {
        // Access the player's gameobject
        player = GameObject.Find("Player");
    }
    
    // Co-routine for path finding
    public IEnumerator AStarPathfind(GameObject alien)
    {
        // Use the alien's current position for the start node
        Node startNode = nodeManager.FindClosestEnabledNode(alien.transform.position);

        // Use the player’s position for the destination node
        Node destinationNode = nodeManager.FindClosestEnabledNode(player.transform.position);

        // Null checks
        if (startNode == null || destinationNode == null)
        {
            Debug.LogError("Start or destination node is null. Cannot pathfind.");

            // Exit the coroutine
            yield break; 
        }

        // Create a dictionary for this alien's pathfinding data
        Dictionary<Node, PathFindingNodeData> pathData = new();

        // Iterates through each node
        foreach (var row in nodeManager.nodes)
        {
            foreach (var node in row)
            {
                // Creates a new node that is unique to the path
                pathData[node] = new PathFindingNodeData(node);
            }
        }

        // Set up the start node
        pathData[startNode].distance = 0; // 0 distance from itself
        PriorityQueue<Node> queue = new(); // Make a new priority queue
        queue.Enqueue(startNode, 0); // Add to priority queue

        // Declare currentNode
        Node currentNode = null;

        // While the queue has elements
        while (queue.Count > 0)
        {
            // Gets the current node from the queue
            currentNode = queue.Dequeue();

            // Break if reachde target
            if (currentNode == destinationNode)
            {
                break;
            }

            // Sets the current node as visited
            pathData[currentNode].visited = true;

            // Looks at all the neighbours of th ecurrent node
            foreach (var neighbour in currentNode.neighbours.Keys)
            {
                // Skip to the next iteration if the node is visited, or the node is disabled
                if (pathData[neighbour].visited || !neighbour.nodeEnabled)
                        continue; 

                // Calculates the distance from the start node
                float newDistance = pathData[currentNode].distance + currentNode.neighbours[neighbour];

                // If the new calculated distance is less than the current recorded distance, update it
                if (newDistance < pathData[neighbour].distance)
                {
                    // Update the neighbour's shortest known distance from the start node
                    pathData[neighbour].distance = newDistance;

                    // Store the current node as the previous node (used for path reconstruction)
                    pathData[neighbour].previous = currentNode;

                    // Calculate a heuristic value (distance to the destination using pythagoras)
                    float heuristic = Vector2.Distance(neighbour.position, destinationNode.position);

                    // Enqueue the neighbour with the priority of (newdistance + heuristic) for A* pathfinding
                    queue.Enqueue(neighbour, newDistance + heuristic);
                }
            }

            // Wait for the next frame
            yield return null; 
        }

        // Clear the previous path to avoid old paths from remaining
        nodePath.Clear();

        // Build path
        List<Node> newPath = new();

        while (currentNode != null)
        {
            // Add the current node
            newPath.Add(currentNode);

            // Set current node to the previous node
            currentNode = pathData[currentNode].previous;
        }

        // Reverse the path
        newPath.Reverse();

        // Remove the first node from the path
        // This is to help prevent the aliens from moving backwards too much
        if (newPath.Count > 0)
        {
            newPath.RemoveAt(0);
        }

        // Only update previousNodePath when tbere's a valid path
        if (newPath.Count > 0)
        {
            previousNodePath = newPath;
        }
    }
}
