using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterGame : MonoBehaviour
{
    //public Canvas GameMenu;
    
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            Debug.Log("Player has entered the game area!");
            MenuManager menuManager = FindObjectOfType<MenuManager>();
            menuManager.Display();
            Debug.Log("Game Menu Displayed");
            Time.timeScale = 0f;
        }
    }
}

