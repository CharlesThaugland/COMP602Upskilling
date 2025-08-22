using UnityEngine;

public class MenuController : MonoBehaviour
{
    //instance variables
    public GameObject menu;
    void Start()
    {
        //set the menu as closed by default 
        menu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //if player presses tab open/close menu 
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            //change to the opposite value of prev
            menu.SetActive(!menu.activeSelf);
        }
    }
}
