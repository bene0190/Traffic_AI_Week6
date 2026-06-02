using UnityEngine;
using Unity.AI;
using UnityEngine.AI;
public class CarAI : MonoBehaviour
{
    //Where to go
    public Transform[] destination; // stores routes
    private NavMeshAgent carAgent;

    public int currentWaypointIndex = 0;

    //TRAFFIC RULES
    public StopLight trafficLight;
    public Transform stopPoint;
    public float stopDistance = 2f;

    //SPEED
    public float normalSpeed;
    public float slowSpeed;

    public float dist;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carAgent = GetComponent<NavMeshAgent>();
        carAgent.speed = normalSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        FollowTrafficLight();
        if (carAgent.pathPending)
            return;
        if(carAgent.remainingDistance <= carAgent.stoppingDistance)
        {
            GoToNextWaypoint();
        }
    }

    private void FollowTrafficLight()
    {
        dist = Vector3.Distance(transform.position,stopPoint.position);

        if(!trafficLight.isGreen && dist <= stopDistance)
        {
            carAgent.isStopped = true;
            carAgent.speed = 0;
        }
        else if (!trafficLight.isGreen && dist <= stopDistance * 2)
        {
            carAgent.isStopped = false;
            carAgent.speed = slowSpeed;
        }
        else
        {
            carAgent.isStopped = false;
            carAgent.speed = normalSpeed;
        }
    }

    private void MoveToCurrentWaypoint()
    {
        carAgent.SetDestination(destination[currentWaypointIndex].position);
    }

    private void GoToNextWaypoint()
    {
        currentWaypointIndex++; //tells the car to move to next waypoint
        if (currentWaypointIndex >= destination.Length)
        {
            currentWaypointIndex = 0;
        }
        MoveToCurrentWaypoint();
    }
}
