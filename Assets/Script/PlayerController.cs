using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    public float moveSpeed = 4f;
    public float rotateSpeed = 120f;

    [Header("Sýnýrlar")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 10f;

    private Rigidbody rb;
    private Animator animator;

    [Header("Zýplama")]
    public float jumpForce = 2f;
    private bool isGrounded = true;

    private int groundMask;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        // Obstacle layer'ýný yoksay
        groundMask = ~LayerMask.GetMask("Obstacle", "Player");
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Vertical");
        Vector3 velocity = transform.forward * move * moveSpeed;
        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            if (animator != null)
                animator.SetTrigger("Jump");
        }

        float turn = Input.GetAxis("Horizontal");
        transform.Rotate(0, turn * rotateSpeed * Time.deltaTime, 0);

        if (animator != null)
        {
            float move = Input.GetAxis("Vertical");
            animator.SetFloat("Speed", Mathf.Abs(move));
        }

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }

    void OnCollisionStay(Collision collision)
    {
        // Çarpýlan yüzey aþaðýda mý kontrol et
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

}