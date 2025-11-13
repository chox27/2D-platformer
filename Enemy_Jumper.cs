using UnityEngine;
using System.Collections;
// using JetBrains.Annotations;

public class EnemyJumper : MonoBehaviour
{
    //declare variables
    public Rigidbody2D myRigidbody;
    private Animator myAnimator;
    public float forceY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        StartCoroutine(Attack());

    }

    IEnumerator Attack()
    {
        yield return new WaitForSeconds(Random.Range(2, 4));
        forceY = Random.Range(250,750);
        myRigidbody.AddForce(new Vector2(0, forceY));
        myAnimator.SetBool("isJumping", true);
        yield return new WaitForSeconds(1.5f);
        myAnimator.SetBool("isJumping", false);
        StartCoroutine(Attack());

    }

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D target)
    {
        if (target.tag == "deadly")
        {
            Destroy(gameObject);
            Destroy(target.gameObject);
        }
    }
}
