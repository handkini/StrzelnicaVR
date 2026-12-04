using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieAnimationController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] string agentLocomotionParam;
    [SerializeField] NavMeshAgent agent;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(agent && animator)
        {
            animator.SetFloat(agentLocomotionParam, agent.velocity.magnitude);
        }
    }
}
