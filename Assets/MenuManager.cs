using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    //public Canvas GameMenu;
    public GameObject gameOverPanel;
    public TextMeshProUGUI Title;
    public TextMeshProUGUI Subtitle;
    public Button ContinueButton;
    public Button RestartButton;

    // Start is called before the first frame update
    void Start()
    {
        gameOverPanel.SetActive(false);
    }
    public void Display()
    {
        gameOverPanel.SetActive(true);
        Debug.Log("Displaying Game Menu");
        Title.text = "Welcome to Unity!";
        Subtitle.text = "Do you want continue?";
        ContinueButton.GetComponentInChildren<TextMeshProUGUI>().text = "Enter";
        RestartButton.GetComponentInChildren<TextMeshProUGUI>().text = "Restart";
    }

    public void NextScene()
    {
        SceneManager.LoadScene("Level2");
    }

    public void RestartScene()
    {
        SceneManager.LoadScene("Level1");
    }

}
