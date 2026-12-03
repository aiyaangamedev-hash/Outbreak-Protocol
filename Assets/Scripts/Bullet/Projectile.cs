using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    Rigidbody2D rb;
    float MaxDistance;
    Vector2 StartPos;
   

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        rb.linearVelocity = transform.up * speed;
    }

    public void SetTarget(Vector3 Target)
    {
        StartPos = transform.position;  
        MaxDistance = Vector2.Distance(StartPos, Target);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        health enemyHealth = other.gameObject.GetComponent<health>();
        
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(5);   // <-- Use this
        }
        Destroy(gameObject);

    }
    void Update()
    {
        if(Vector2.Distance(StartPos , transform.position) >= MaxDistance)
        {
            Destroy(gameObject);
        }
    }
    
}
