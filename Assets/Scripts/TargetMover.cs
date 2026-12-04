using UnityEngine;

public class TargetMover : MonoBehaviour
{
    public enum MovementAxis
    {
        Horizontal,
        Vertical
    }

    [Header("Ruch tarczy")]
    [SerializeField] private MovementAxis axis = MovementAxis.Horizontal;
    [SerializeField] private float distance = 0.4f;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private float phaseOffset = 0f;

    private Vector3 startPosition;
    private float elapsedTime;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        float offset = Mathf.Sin(elapsedTime * speed + phaseOffset) * distance;

        Vector3 direction = axis == MovementAxis.Horizontal
            ? Vector3.right
            : Vector3.up;

        transform.position = startPosition + direction * offset;
    }
}