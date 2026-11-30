using UnityEngine;

public class ItemDrag : MonoBehaviour
{
    public int itemid;
    public bool posUpdate;
    public GameObject slot;
    public bool complete;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(posUpdate==true)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //regular dragging
            mousePosition.z = 0;
            transform.position = mousePosition;
        }
        if(itemid>1 && posUpdate==false && transform.position==slot.transform.position) //if item is in their slot
        {
            itemid = 0;
            complete = true;
        }
    }
    void OnMouseDown()
    {
        if(itemid==1)
        {
            gameObject.SetActive(false);
        }
        if(itemid>1)
        {
            posUpdate = !posUpdate; //toggles on/off item drag
        }
    }

    void OnMouseUp()
    {
        if(itemid>1)
        {
            //posUpdate = 0;
        }
    }
}
