using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.Rendering;
using System.Linq;
using Image = UnityEngine.UI.Image;
public class MapController_Manual : MonoBehaviour
{
    //instnace vars
    public static MapController_Manual Instance { get; set; }

    public GameObject mapParent;
    private List<Image> mapImages;

    public Color highlightColor = Color.yellow;
    public Color dimmedColor = new Color(1f, 1f, 1f, 0.5f);

    public RectTransform playerIconTransform;

    public void Awake()
    {
        //dynamically create the map 
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        //get all the map images from the Image object into a list
        mapImages = mapParent.GetComponentsInChildren<Image>().ToList();
    }

    public void HighlightArea(string areaName)
    {
        //dim the color for the areas you are not in 
        foreach (Image area in mapImages)
        {
            area.color = dimmedColor;
        }

        //find the area and highlight it, send error if the area is not found
        Image currentArea = mapImages.Find(x => x.name == areaName);

        if (currentArea != null)
        {
            currentArea.color = highlightColor;

            playerIconTransform.position = currentArea.GetComponent<RectTransform>().position;
        }
        else
        {
            Debug.LogWarning("area not found");
        }
    }
}
