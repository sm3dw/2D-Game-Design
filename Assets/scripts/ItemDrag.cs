using UnityEngine;

public class ItemDrag : MonoBehaviour
{
    public int itemid;
    public bool posUpdate;
    public GameObject slot;
    public bool complete;

    public Collider2D characterCollider;
    //public Collider2D itemCollider;

    public VampireFound vampireFound;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Physics2D.IgnoreCollision(characterCollider, itemCollider);

    }

    // Update is called once per frame
    void Update()
    {
        if(posUpdate==true) //posUpdate == is being dragged 
        {
            //characterCollider.enabled = false; //turns off colider so while items are dragging so it doesnt fuck up the slot

            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //regular dragging
            mousePosition.z = -1;
            transform.position = mousePosition;
        }
        else {
            //characterCollider.enabled = true;
        }

        if(itemid>1 && posUpdate==false && transform.position==slot.transform.position) //if item is in their slot
        {
            itemid = 0; //cannot click and drag anymore
            complete = true;

            GetComponent<Collider2D>().enabled = false;// turns off colider if they are in their slot
        }
    }
    void OnMouseDown()
    {
        Debug.Log("Clicked: " + gameObject.name);

        if(vampireFound != null){
            Debug.Log("checking garlic bread click");
            vampireFound.checkGarlicBreadClick(); //checks if garlic bread is in the bunny collider before turning it off
        }

        if(itemid==1)
        {
            gameObject.SetActive(false); //if itemId is 1 make item disapear when clicked again (mag and mirror)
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
