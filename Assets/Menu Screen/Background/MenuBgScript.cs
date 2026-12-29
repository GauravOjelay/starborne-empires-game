using UnityEngine;

public class MenuBgScript : MonoBehaviour
{
    public GameObject background;  // Reference to the background GameObject
    private float scrollSpeed = 0.5f;  // Speed of scrolling

    private void Start()
    {


    }

    private void Update()
    {
        if (background != null)
        {
            // Move the background to the left
            background.transform.position -= new Vector3(scrollSpeed * Time.deltaTime, 0, 0);
        }
    }
}
