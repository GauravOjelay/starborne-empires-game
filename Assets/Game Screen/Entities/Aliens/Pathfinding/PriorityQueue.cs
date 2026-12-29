using System.Collections.Generic;

// A simple priority queue implementation using a list
// Source: Chat GPT
public class PriorityQueue<T>
{
    // List to store elements along with their priority
    private List<(T item, float priority)> elements = new();

    // Property to get the number of elements in the queue
    public int Count => elements.Count;

    // Adds an item to the queue with a given priority
    public void Enqueue(T item, float priority)
    {
        elements.Add((item, priority)); // Append the item to the list
    }

    // Removes and returns the item with the lowest priority
    public T Dequeue()
    {
        // Throw an exception if the queue is empty
        if (elements.Count == 0)
            throw new System.InvalidOperationException("The priority queue is empty.");

        // Find the index of the element with the lowest priority
        int bestIndex = 0;
        for (int i = 1; i < elements.Count; i++)
        {
            if (elements[i].priority < elements[bestIndex].priority)
            {
                bestIndex = i;
            }
        }

        // Get the item with the lowest priority
        T bestItem = elements[bestIndex].item;
        elements.RemoveAt(bestIndex); // Remove it from the list
        return bestItem; // Return the dequeued item
    }
}
