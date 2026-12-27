using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    //array that stores patrol points
    [Header("References")]
    [SerializeField] private Transform[] patrolPoints;
    //how long enemy stands still at each point
    [Header("Settings")]
    [SerializeField] private float patrolWaitTime = 2f;
    [SerializeField] private float stopAtDistance = 0.5f;
    private NavMeshAgent _agent;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    //to see if the enemy takes a reversed route
    private bool _reversePatrol;
    //methods
    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }
    //test
    public void SetPatrolPoints(Transform[] points, bool reverse)
    {
        patrolPoints = points;
        //if patrolpoints are empty or array is not assigned
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        _reversePatrol = reverse;
        if (_reversePatrol == true)
        {
            _currentPatrolIndex = patrolPoints.Length - 1;
        }
        else
        {
            _currentPatrolIndex = 0;
        }
        GoToNextPatrolPoint();
    }
    private void Update()
    {
        Patrol();
    }
    private void Patrol()
    {
        //if called while enemy is not on nav mesh (ground) -> return nothing
        if (!_agent.isOnNavMesh) return;
        //if called while enemy is waiting -> return nothing
        if (_isWaiting) return;
        //if path is not getting recalculated and closer to patrol point than x (x=stopAtDistance) -> start coroutine
        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }
    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;
        //wait for x amount (x = patrolWaitTime)
        yield return new WaitForSeconds(patrolWaitTime);
        //after that time -> agent can go to next point
        _agent.isStopped = false;
        GoToNextPatrolPoint();
        _isWaiting = false;
    }
    private void GoToNextPatrolPoint()
    {
        //if there is no patrol point set (the array is empty) or the array is not assigned return and do nothing
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        //if there are patrol points, go to next point
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
        //increase patrol index by 1 (if there are no more points-> change currentpatrolindex back to 0
        //if its a reverse patrol go from the highest patrol point to the lowest
        if (_reversePatrol == true)
        {
            _currentPatrolIndex = (_currentPatrolIndex - 1 + patrolPoints.Length) % patrolPoints.Length;
        }
        else
        {
            _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
        }
    }
}