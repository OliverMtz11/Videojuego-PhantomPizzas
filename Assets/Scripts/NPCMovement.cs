using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;

    private int currentPoint = 0;

    void Update()
    {
        if (currentPoint >= waypoints.Length) return;

        Transform target = waypoints[currentPoint];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            currentPoint++;
        }
    }
}
