using UnityEngine;

public class Collectible : MonoBehaviour
{

    public float rotationSpeed;
    MeshRenderer meshRenderer;
    BoxCollider boxCollider;
    public GameObject dirtPrefab;
    public GameObject onCollectEffect;

    public float spawnDelay = 3.5f;
    
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      meshRenderer = GetComponent<MeshRenderer>();
      boxCollider = GetComponent<BoxCollider>();


        meshRenderer.enabled = true;
        boxCollider.enabled = true;    
    }

    // Update is called once per frame
    void Update()
    {

        transform.Rotate(0, rotationSpeed, 0);


    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            meshRenderer.enabled = false;
            boxCollider.enabled = false;

            

            // instantiate the particle effect
            Instantiate(onCollectEffect, transform.position, transform.rotation);
            Invoke("DirtSpawn", spawnDelay);

        }


        if (other.CompareTag("Enemy"))
        {

            meshRenderer.enabled = false;
            boxCollider.enabled = false;

            

            // instantiate the particle effect
            Instantiate(onCollectEffect, transform.position, transform.rotation);
            Invoke("DirtSpawn", spawnDelay);
        }

    }


         private void DirtSpawn()
         {
            Instantiate(dirtPrefab, transform.position, transform.rotation);

            // Destroy the collectible
            Destroy(gameObject);
         }
}
