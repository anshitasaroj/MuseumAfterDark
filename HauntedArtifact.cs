using UnityEngine;

public class HauntedArtifact : MonoBehaviour
{
    public float floatHeight = 0.3f;
    public float floatSpeed = 2f;
    public float rotationSpeed = 40f;

    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
    }

    void Update()
    {
        float newY = originalPosition.y +
            Mathf.Sin(Time.time * floatSpeed) * floatHeight
            + floatHeight;

        transform.position = new Vector3(
            originalPosition.x,
            newY,
            originalPosition.z
        );

        transform.Rotate(
            0, rotationSpeed * Time.deltaTime, 0
        );
    }
}
