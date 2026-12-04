using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshAgentController : MonoBehaviour
{
    [SerializeField] Transform currentAgentTarget;
    [SerializeField] NavMeshAgent navMeshAgent;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(UpdateAgentDestination());
    }

    private IEnumerator UpdateAgentDestination()
    {
        if (navMeshAgent && currentAgentTarget)
        {
            var waitTimer = new WaitForSeconds(1.5f);
            while (true)
            {
                navMeshAgent.SetDestination(currentAgentTarget.position);
                yield return waitTimer;
            }


        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}