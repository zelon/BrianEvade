using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MyCharacter : MonoBehaviour
{
    public GameManager gameManager;
    private Rigidbody2D rigidbody2d;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
    }

    public float MoveSpeed = 10f;
    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        if (gameManager.isGameOver == false)
        {
            float horizontalInput = Input.GetAxisRaw("Horizontal");
            Vector2 movement = new Vector2(horizontalInput, 0);
            if (movement.magnitude > 0)
            {
                movement.Normalize();
            }
            if (rigidbody2d.position.x < -7f && movement.x < 0)
            {
                movement = Vector2.zero;
            }
            if (rigidbody2d.position.x>7f && movement.x > 0)
            {
                movement = Vector2.zero;
            }
            //.velocity = movement * MoveSpeed;
            rigidbody2d.MovePosition(rigidbody2d.position + movement * MoveSpeed * Time.fixedDeltaTime);
            //transform.Translate(movement * MoveSpeed * Time.deltaTime);
        }
        else
        {
            float horizontalInput = Input.GetAxisRaw("Vertical");
            if (horizontalInput > 0)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameManager.GameOver();
    }
}
