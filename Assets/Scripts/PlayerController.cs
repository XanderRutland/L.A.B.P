using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    
    
    public float speed = 10f;
    public float rotationSpeed = 120.0f;
    public float jumpForce = 5.0f;
    public InputAction moveAction;


    private Rigidbody playerRb;
    private Vector2 moveInput;
    private float zBound = -24.6f;
    private float xBound = -24.8f;
    private float yBound = -1f;


   private float dash = 20;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        if (playerRb == null) Debug.LogWarning("PlayerController needs a Rigidbody.");

        moveAction.Enable();
        
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        // - ! -
        // Need to figure out a way to get rid of the Left/right (rotation) code without messing up the rotation on the arrow keys.

        // Left/right (rotation)
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveInput.x = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveInput.x = 1f;
        else { moveInput.x = 0; }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }

        ConstrainplayerPosition();
        
    }

    private void FixedUpdate()
    {
        float horizontalInput = moveInput.x;
        float verticalInput = moveInput.y;

        Vector3 moveDirection = new Vector3(horizontalInput, 0f, verticalInput);

        



        // Move in facing direction 
        Vector3 movement = transform.forward * moveInput.y * speed * Time.fixedDeltaTime;
        playerRb.MovePosition(playerRb.position + movement);

        // Y-axis rotation (invert when going backwards)
        float turnDirection = moveInput.x;
        if (moveInput.y < 0)
            turnDirection = -turnDirection;

        float turn = turnDirection * rotationSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        playerRb.MoveRotation(playerRb.rotation * turnRotation);
    }


    // private void OnCollisionEnter(Collision collision)
  //  {
  //  }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Dash_powerup"))
        {
            Debug.Log("Player has grabbed a powerup.");
            playerRb.AddForce(transform.forward * dash, ForceMode.Impulse);
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("PowerUp"))
        {
            Debug.Log("Player has grabbed a powerup.");
            
            Destroy(other.gameObject);
        }

    }

    // Move the player left/right and up/down based on arrow keys
    // void MovePlayer() { }


    // Prevent the player from leaving the screen top/bottom
    void ConstrainplayerPosition()
    {

        if (transform.position.z <= zBound) 
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zBound);
        }

        if (transform.position.z >= -zBound)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -zBound);
        }

        if (transform.position.x <= xBound)
        {
            transform.position = new Vector3(xBound, transform.position.y, transform.position.z);
        }

        if (transform.position.x >= -xBound)
        {
            transform.position = new Vector3(-xBound, transform.position.y, transform.position.z);
        }

        if (transform.position.y <= yBound)
        {
            transform.position = new Vector3(transform.position.x, 5f, transform.position.z);
        }

    }


}
