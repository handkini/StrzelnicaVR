using UnityEngine;

public class TargetScoring : MonoBehaviour
{
    [SerializeField] private float centerRadius = 0.2f;
    [SerializeField] private float middleRadius = 0.55f;
    [SerializeField] private float outerRadius = 0.8f;

    public int GetPoints(Vector3 hitPoint)
    {
        Vector3 offset = hitPoint - transform.position;

        float distance = Vector3.ProjectOnPlane(
            offset, transform.forward).magnitude;

        if (distance <= centerRadius)
            return 10;

        if (distance <= middleRadius)
        {
            float t = Mathf.InverseLerp(
                centerRadius, middleRadius, distance);

            return Mathf.Max(5, 9 - Mathf.FloorToInt(t * 5f));
        }

        if (distance <= outerRadius)
        {
            float t = Mathf.InverseLerp(
                middleRadius, outerRadius, distance);

            return Mathf.Max(1, 4 - Mathf.FloorToInt(t * 4f));
        }

        return 0;
    }
}