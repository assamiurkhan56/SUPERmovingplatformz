using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed;
    public bool vertical;
    private float direction = 1f; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (vertical)
        {
            transform.Translate(0, speed * direction * Time.deltaTime, 0);
        }
        else
        {
            transform.Translate( speed * direction * Time.deltaTime, 0, 0);
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bar"))
        {
            direction = - direction;
        }

        if (collision.CompareTag("Player"))
        {
            collision.transform.parent = transform;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.transform.parent = null;
        }

    }
}
