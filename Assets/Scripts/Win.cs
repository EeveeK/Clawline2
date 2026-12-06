using UnityEngine;

public class Win : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private GameManager GM;

    private UIManager UI;

    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision != null && collision.gameObject.CompareTag("Player"))
        {

            UI.ShowRestartScreen();

        }

    }

    void Start()
    {
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();

        UI = GameObject.Find("UI").GetComponent<UIManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
