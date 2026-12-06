using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public bool gameOver = true;
    private UIManager UI;

    private EnemyManager EM;

    private HornetScript hornet;
    void Start()
    {
        UI = GameObject.Find("UI").GetComponent<UIManager>();

        EM = GameObject.Find("EnemyManager").GetComponent<EnemyManager>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            hornet = playerObj.GetComponent<HornetScript>();
        }

        UI.HideRestartScreen();
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void WinGame()
    {
        if (gameOver == false)
        {
            if (UI != null)
            {
                UI.HideRestartScreen();
                UI.ShowTitleScreen();
            }

            gameOver = true;

        }
    }

    public void StartGame()
    {
        if (gameOver == true)
        {
            if (UI != null)
            {
                UI.HideTitleScreen();
                hornet.transform.position = new Vector3(0,-5,0);

                EM.ResetGame();
            }

            gameOver = false;

        }
    }
}
