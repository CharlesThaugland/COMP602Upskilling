using UnityEngine;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;

    public virtual void useItem()
    {
        Debug.Log("using item" + Name);
    }
}
