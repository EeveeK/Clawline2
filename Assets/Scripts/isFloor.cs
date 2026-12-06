using UnityEngine;

public class isFloor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision != null && collision.gameObject.CompareTag("Player"))
        {

            collision.gameObject.TryGetComponent<HornetScript>(out HornetScript hornet);
            hornet.grounded = true;
            hornet.clawlineUsed = false;
            Debug.Log("FloorTouched");
        }
        
    }

    void OnCollisionExit2D(Collision2D collision)
    {

        if (collision != null && collision.gameObject.CompareTag("Player"))
        {

            collision.gameObject.TryGetComponent<HornetScript>(out HornetScript hornet);
            hornet.grounded = false;
            Debug.Log("FloorLeft");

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
