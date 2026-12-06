using UnityEngine;

public class Lava : MonoBehaviour
{

    private EnemyManager EM;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player") && collision.TryGetComponent(out HornetScript hornet))
        {
            if (hornet.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = hornet.checkpoint;
                EM.ResetGame();
            }
            else
            {
                hornet.transform.position = hornet.checkpoint;
                EM.ResetGame();
            }
        }

    }
    void Start()
    {
        EM = GameObject.Find("EnemyManager").GetComponent<EnemyManager>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
