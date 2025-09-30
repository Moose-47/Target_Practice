using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class Arrow : MonoBehaviour
{
    [SerializeField] private Vector2 velocity;
    [SerializeField] private float gravity = -9.81f;
    private Rigidbody2D rb;
    private BoxCollider2D bc;

    private SoundManager sm;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        bc.isTrigger = true;

        sm = FindAnyObjectByType<SoundManager>();
        sm.CreateSound(sm.arrowFly);
    }
    public void Launch(Vector2 initVelocity)
    {
        velocity = initVelocity;
    }

    private void FixedUpdate()
    {
        velocity.y += gravity * Time.deltaTime;

        //Move the arrow manually by adding velocity * deltaTime to current position, cast velocity to Vector3 for compatibility with transform.position
        transform.position += (Vector3)(velocity * Time.deltaTime);

        if (velocity.sqrMagnitude > 0.1f)
        {        
            float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg; //Calc the angle in radians of the velocity vector using arctangent of y over x
            transform.rotation = Quaternion.Euler(0f, 0f, angle); //Rotate arrow based on above angle 
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Target"))
        {
            GameManager.Instance.ArrowsRemaining++;
            Destroy(gameObject);
        }
        if (collision.CompareTag("boundary"))
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance.ArrowsRemaining == 0)
        {
            GameManager.Instance.GameOver();
        }
    }
}
