using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    //instance variables
    public UnityEngine.UI.Image[] tabImages;
    public GameObject[] pages;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //actyivate the first tab
        ActivateTab(0);
    }

    public void ActivateTab(int tab)
    {
        //set every tab to deactive except for selected tab 
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);
            //grey out the non active tabe
            tabImages[i].color = Color.grey;
        }

        //now set selected tab to active
        pages[tab].SetActive(true);
        tabImages[tab].color = Color.white;
    }
}
