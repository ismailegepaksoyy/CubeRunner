using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundDrag = 5f;
    [SerializeField] private float airDrag = 2f;
    
    private Rigidbody rb;
    private bool isGrounded;
    private float horizontalInput;
    
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDistance = 0.4f;
    private Transform groundCheck;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Yer kontrol noktası oluştur
        GameObject groundCheckObj = new GameObject("GroundCheck");
        groundCheckObj.transform.parent = transform;
        groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
        groundCheck = groundCheckObj.transform;
    }

    private void Update()
    {
        // Zemin kontrolü
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
        
        // Input al
        horizontalInput = Input.GetAxis("Horizontal");
        
        // Zıplama
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
        
        // Hız kontrolü
        SpeedControl();
        
        // Drag uygula
        rb.drag = isGrounded ? groundDrag : airDrag;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        // Yatay hareket
        Vector3 moveDirection = transform.forward;
        rb.AddForce(moveDirection * moveSpeed * 10f, ForceMode.Force);
        
        // Sağ-sol hareket
        Vector3 sideDirection = transform.right * horizontalInput;
        rb.velocity = new Vector3(rb.velocity.x + sideDirection.x * moveSpeed, rb.velocity.y, rb.velocity.z);
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        
        // Maksimum hız sınırla
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        // Zıplama gücünü uygula
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }
}
