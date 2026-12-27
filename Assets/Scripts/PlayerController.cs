using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 15f;

    private Rigidbody2D rb;
    private Animator animator;
    private float move;
    private bool isGrounded;
    private bool jump;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        move = 0;
        if (Input.GetKey(KeyCode.LeftArrow))
            move = -1;
        else if (Input.GetKey(KeyCode.RightArrow))
            move = 1;

        if (move != 0)
            transform.localScale = new Vector3(move, 1, 1);

        animator.SetBool("Walk", move != 0);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            jump = true;

        // Restart if the cat falls below the stage.
        if (transform.position.y < -7f)
            SceneManager.LoadScene("GameScene");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        if (jump && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
        jump = false;

        // Keep the cat inside the stage.
        if (rb.position.x < -5f || rb.position.x > 5f)
            rb.position = new Vector2(Mathf.Clamp(rb.position.x, -5f, 5f), rb.position.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckGround(collision);
    }

    void CheckGround(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f && rb.linearVelocity.y <= 0.1f)
                isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
            SceneManager.LoadScene("ClearScene");
    }
}
