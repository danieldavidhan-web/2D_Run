using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public AudioClip deathAudio;
    public AudioClip jumpAudio;

    public float jumpForce = 500f;
    private int jumpCnt = 0;
    private bool inGrounded = false;
    private bool isDead = false;

    private Rigidbody2D rb;

    private Animator animator;
    private AudioSource PlayerAudio;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        PlayerAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        Jump();
    }

    public void Jump()
    {
        if (isDead)
            return;
        if (Input.GetMouseButtonDown(0) && jumpCnt < 2)
        {
            jumpCnt++;
            rb.velocity = Vector2.zero;
            rb.AddForce(new Vector2(0, jumpForce));

            PlayerAudio.clip = jumpAudio;
            PlayerAudio.Play();

            animator.SetBool("IsJump", true);
        }
        else if (Input.GetMouseButtonUp(0) && rb.velocity.y > 0)
        {
            rb.velocity = rb.velocity * 0.5f;
        }
        //animator.SetBool("Grounded", isGrounded);
    }
    private void Die()
    {
        animator.SetTrigger("Die");

        PlayerAudio.clip = deathAudio;
        PlayerAudio.Play();

        rb.velocity = Vector2.zero;
        isDead = true;
        GameManager.instance.Dead_Trigger();
        Invoke("GameOver", 3f);
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Dead" && !isDead)
        {
            Die();
        }

        if (collision.tag == "Enemy" && !isDead)
        {
            Die();
        }

        if (collision.tag == "Item" && !isDead)
        {
            GameManager.instance.Score_Cal(1);
            collision.gameObject.SetActive(false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.contacts[0].normal.y > 0.7f)
        {
            inGrounded = true;
            jumpCnt = 0;
            animator.SetBool("IsJump", false);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        inGrounded = false;
    }
}
