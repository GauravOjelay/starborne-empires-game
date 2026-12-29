using System.Collections.Generic;
using UnityEngine;

// Stores static node information (doesn't change per alien)
public class Node
{
    // Node position
    public Vector2 position;

    // If the node is enabled or not
    public bool nodeEnabled;

    // The node's neighbours <Node, edge weight>
    public Dictionary<Node, float> neighbours = new(); // Node, edge weight

    // Constructor method
    public Node(float newXPos, float newYPos)
    {
        // Sets the position
        position = new Vector2(newXPos, newYPos);
    }
}
