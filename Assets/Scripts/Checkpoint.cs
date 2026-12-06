using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision != null && collision.gameObject.CompareTag("Player"))
        {

            collision.gameObject.TryGetComponent<HornetScript>(out HornetScript hornet);

            hornet.checkpoint = transform.position;

        }

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
