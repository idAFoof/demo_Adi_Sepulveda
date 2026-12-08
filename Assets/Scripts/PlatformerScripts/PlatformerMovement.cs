using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlatformerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;

    public float jumpForce = 10f;
    public float knockbackForce = 10f;
    private float moveDir = 0;

    private Rigidbody2D rb;

    private bool isGrounded = false;
    private bool onPlatform = false;
    private bool gettingKnockback = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;
    private Animator animator;
    private SpriteRenderer sprite;
    private Vector3 SpawnLocation;
    public GameObject SFXPlayer;

    public GameObject qBlock;

    public TextMeshProUGUI coinCollect;
    private int coinVal = 0;
    public int coins = +1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        coinVal = GetComponent<coinCollection>().coinVal;
        qBlock = GameObject.Find("MysteryBlock");

        SpawnLocation = transform.position;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left
        if (Input.GetKey(KeyCode.D)) moveDir = 1; //right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing none
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //pressing both
          ) moveDir = 0;

        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if(rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if(isGrounded || onPlatform) animator.SetBool("isJumping", false);
        else animator.SetBool("isJumping", true);

        if (Input.GetKey(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
        }

        if(transform.position.y < -7)
        {
            transform.position = SpawnLocation;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer); ;
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(SFXPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);

        }
            
        else if (collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {


            gettingKnockback = true;
            if (collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}