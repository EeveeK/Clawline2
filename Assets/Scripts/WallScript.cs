using UnityEngine;

public class WallScript : MonoBehaviour, IHittable
{


    public bool canItBeHit()
    {
        return true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision != null && collision.gameObject.CompareTag("Player"))
        {

            collision.gameObject.TryGetComponent<HornetScript>(out HornetScript hornet);

            if (hornet.clawExists == true)
            {
                hornet.clawExists = false;
            }
            Debug.Log("WallTouched");
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
