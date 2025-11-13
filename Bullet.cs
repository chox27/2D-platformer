using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
            if (target.gameObject.tag == "Ground")
            {
            Destroy(gameObject); 
            }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
