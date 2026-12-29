using UnityEngine;

public class HowToPlayBgScript : MonoBehaviour
{
    private float scaleSpeed = 0.03f;  // Speed at which the object scales down
    private bool zoomingOut = false;

    void Update()
    {
        if (zoomingOut)
        {
            if (gameObject.activeSelf) // If the object is active
            {
                // Gradually decrease the object's scale over time
                transform.localScale -= new Vector3(scaleSpeed, scaleSpeed, scaleSpeed) * Time.deltaTime;


                if (transform.localScale.x < 0.5)
                {
                    zoomingOut = false;
                }
            }
        }
        else
        {
            // Gradually decrease the object's scale over time
            transform.localScale += new Vector3(scaleSpeed, scaleSpeed, scaleSpeed) * Time.deltaTime;


            if (transform.localScale.x > 2)
            {
                zoomingOut = true;
            }
        }

    }

    void OnEnable()
    {
        // Reset the scale when the object becomes active again
        transform.localScale = Vector3.one * 2;
    }
}
