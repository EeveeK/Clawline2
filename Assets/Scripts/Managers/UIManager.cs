using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    [SerializeField] private GameObject TitleScreen = null;
    [SerializeField] private GameObject StartButton = null;

    [SerializeField] private GameObject RestartScreen = null;
    [SerializeField] private GameObject RestartButton = null;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }

    public void HideRestartScreen()
    {
        RestartScreen.SetActive(false);
        RestartButton.SetActive(false);

    }

    public void ShowRestartScreen()
    {
        RestartScreen.SetActive(true);
        RestartButton.SetActive(true);


    }


    public void HideTitleScreen()
    {
        TitleScreen.SetActive(false);
        StartButton.SetActive(false);
        
    }

    public void ShowTitleScreen()
    {
        TitleScreen.SetActive(true);
        StartButton.SetActive(true);


    }
}
