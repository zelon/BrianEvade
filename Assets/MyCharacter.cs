using Unity.VisualScripting;
using UnityEngine;

public class MyCharacter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public float MoveSpeed = 10f;
    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        Vector2 movement = new Vector2(horizontalInput, 0);
        if (movement.magnitude > 0)
        {
            movement.Normalize();
        }
        transform.Translate(movement * MoveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("hereeeeeee");
//        if (collision.gameObject.CompareTag("Ice"))
        {
            Vector3 currentScale = transform.localScale;
            Vector3 newScale = currentScale * 0.5f;

            // 크기를 새로운 크기(절반)로 설정합니다.
            transform.localScale = newScale;
        }
    }
}
