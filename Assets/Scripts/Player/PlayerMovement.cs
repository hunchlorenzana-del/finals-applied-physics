using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpforce;

    private Rigidbody rb;

    private Vector3 movement;


    private float moveX;
    private float moveY;

    private bool isDead;

    private bool isGrounded;



    void Awake()
    {
        rb= GetComponent<Rigidbody>();
    }


    // Update is called once per frame
    void Update()
    {
        if (!UIManager.Instance.gameFinished)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                if (isGrounded)
                {
                    HandleJump();
                }
            }


            HandleMovement();
        }
        
    }

    private void HandleMovement()
    {
        moveX = Input.GetAxis("Horizontal");
        moveY = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0.0f, moveY);

        transform.Translate(movement * moveSpeed * Time.deltaTime);
    }

    private void HandleJump()
    {
        rb.AddForce(Vector3.up * jumpforce);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    private void OnCollisionExit(Collision collision) 
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                isGrounded = false;
            }
        }

}
