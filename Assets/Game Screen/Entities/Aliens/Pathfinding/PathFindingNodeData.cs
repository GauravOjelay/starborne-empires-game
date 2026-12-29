// Contains information about each node
// Allows multiple path findings to happen at once
public class PathFindingNodeData
{
    // Reference to the static node
    public Node node; 

    // Node properties
    public bool visited = false;
    public float heuristic = 0;
    public float distance = float.PositiveInfinity;
    public Node previous = null; // Used for path reconstruction

    // Constructor method
    public PathFindingNodeData(Node node)
    {
        this.node = node;
    }
}