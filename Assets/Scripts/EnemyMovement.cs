using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float velocity;

    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform rightEdge;
    private Vector2 direction=Vector2.zero;

    private Vector3 scale;

    private void Awake()
    {
        rb  = GetComponent<Rigidbody2D>();
        

        scale = transform.localScale;

    }

    private void Start()
    {
        if (transform.position.x < leftEdge.position.x)
        {
            direction = new Vector2(1, 0);
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
            velocity = Random.Range(5f, 10f);

        }
        else if(transform.position.x > rightEdge.position.x)
        {
            direction = new Vector2(-1, 0);
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
            velocity = Random.Range(5f, 10f);

        }
    }

    private void Update()
    {
        if (transform.position.x < leftEdge.position.x)
        {
            direction = new Vector2(1, 0);
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
            velocity = Random.Range(5f, 10f);

        }
        else if (transform.position.x > rightEdge.position.x)
        {
            direction = new Vector2(-1, 0);
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
            velocity = Random.Range(5f, 10f);

        }
        
    }

   

    private void FixedUpdate()
    {
        rb.linearVelocity = velocity * direction;

    }

   
}
