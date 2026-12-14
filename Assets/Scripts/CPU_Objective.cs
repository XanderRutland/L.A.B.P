using UnityEngine;
using UnityEngine.AI;

public class CPU_Objective : MonoBehaviour
{
    
    public float speed = 3.0f;
    private Rigidbody playerRb;
    private NavMeshAgent ai;
    public GameObject[] checkPoints;
    public void OnDrawGizmos()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = new Color(0.5f, 1f, 2f, 0.1f);
        Gizmos.DrawSphere(transform.position, 10f);
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        ai = GetComponent<NavMeshAgent>();
        

    }

    // Update is called once per frame
    void Update()
    {

        if (ai.isActiveAndEnabled && ai.isOnNavMesh)
        {
            ai.SetDestination(checkPoints[0].transform.position);
        }

        

    }

    
}
