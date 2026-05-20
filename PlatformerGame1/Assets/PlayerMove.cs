using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;



public class PlayerMove : MonoBehaviour
{
    Rigidbody2D rb;

    public float speed = 5f;
    public float jumpPower = 6f;
    bool isGrounded;
    public TextMeshProUGUI coinText;
    int coinCount = 0;
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip coinSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        rb.velocity = new Vector2(move * speed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            audioSource.PlayOneShot(jumpSound);
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            coinCount++;

            coinText.text = "Coin : " + coinCount;

            audioSource.PlayOneShot(coinSound);

            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        if (collision.CompareTag("Goal"))
        {
            Debug.Log("Goal Touch");

            SceneManager.LoadScene("Ending");
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}