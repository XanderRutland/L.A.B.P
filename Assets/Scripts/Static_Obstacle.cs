using UnityEngine;

public class Static_Obstacle : MonoBehaviour
{
    private Rigidbody enemyRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
