using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class Target : MonoBehaviour
{
    private CircleCollider2D cc;
    private SoundManager sm;
    public enum MovementType
    {
        Stationary,
        Vertical,
        Horizontal
    }
    private MovementType movementType;

    public float moveSpeed = 1.5f;
    public float moveRange = 1.0f;

    private Vector3 startPos;

    void Start()
    {
        cc = GetComponent<CircleCollider2D>();
        cc.isTrigger = true;

        startPos = transform.position;
        movementType = (MovementType)Random.Range(0, 3);

        Color c = Color.white;
        switch (movementType)
        {
            case MovementType.Vertical: c = Color.green; break;
            case MovementType.Horizontal: c = Color.blue; break;
            default: c = Color.red; break;
        }
        GetComponent<SpriteRenderer>().color = c;

        sm = FindAnyObjectByType<SoundManager>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (movementType)
        {
            case MovementType.Vertical:
                transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * moveSpeed) * moveRange;
                break;
            case MovementType.Horizontal:
                transform.position = startPos + Vector3.right * Mathf.Sin(Time.time * moveSpeed) * moveRange;
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Arrow"))
        {
            switch (movementType)
            {
                case MovementType.Vertical: GameManager.Instance.Score += 2; break;
                case MovementType.Horizontal: GameManager.Instance.Score += 2; break;
                default: GameManager.Instance.Score += 1; break;
            }
            sm.CreateSound(sm.arrowHit);
            GameManager.Instance.TargetsDestroyed += 1;
            GameManager.Instance.SpawnTarget();
            Destroy(gameObject);
        }
    }
}
