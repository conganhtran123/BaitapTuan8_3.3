using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform target;     // vật thể Square
    public float speed = 5f;     // tốc độ bay

    void Update()
    {
        if (target == null) return;

        // Hướng đến Square
        Vector3 direction = (target.position - transform.position).normalized;

        // Bay liên tục theo hướng đó
        transform.position += direction * speed * Time.deltaTime;
    }

    // Khi chạm Square (Square có Collider và bật IsTrigger)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform == target)
        {
            Debug.Log("Player đã bay qua Square!");
            
        }
    }
        
    
}
