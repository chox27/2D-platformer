using UnityEngine;

public class ZombieWalker : MonoBehaviour
{
    private Rigidbody2D myRigidbody;
    [SerializeField]
    private Transform startPos, endPos;
    private bool collision;
    public float speed = 2.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Move();
        ChangeDirection();
    }

    //FUNCTION DEFINITIONS
    void Move()
    {
        myRigidbody.linearVelocity = new Vector2(transform.localScale.x, 0) * -speed;
    }
    void ChangeDirection()
    {
        collision = Physics2D.Linecast(startPos.position, endPos.position, 1 << LayerMask.NameToLayer("Ground"));

        if (!collision)
        {
            Vector3 temp = transform.localScale;
            temp.x *= -1;              // Flip direction
            transform.localScale = temp;
        }
    }
}