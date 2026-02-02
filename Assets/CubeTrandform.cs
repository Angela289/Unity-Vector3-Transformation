using UnityEngine;

public class CubeTrandform : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rotateSpeed = 50f;
    public float scaleSpeed = 0.5f;
    public float maxScale = 3f;

    void Start()
    {

        
    }

    // Update is called once per frame
    void Update()
    {
        // TRANSLATION:
        // Moves the cube continuously along the X-axis using Vector3
        transform.position += new Vector3(moveSpeed * Time.deltaTime, 0f, 0f);

        // ROTATION:
        // Rotates the cube continuously around the Y-axis
        transform.Rotate(new Vector3(0f, rotateSpeed * Time.deltaTime, 0f));

        // SCALING:
        // Gradually increases the size of the cube until it reaches a limit
        if (transform.localScale.x < maxScale)
        {
            transform.localScale += new Vector3(
                scaleSpeed * Time.deltaTime,
                scaleSpeed * Time.deltaTime,
                scaleSpeed * Time.deltaTime
            );
        } 
    }
}
