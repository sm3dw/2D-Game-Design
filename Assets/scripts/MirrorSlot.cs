using UnityEngine;

public class MirrorSlot : MonoBehaviour
{
    public GameObject dragItem;
    public Collider2D itemHitbox = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.name==itemHitbox.name)
        {
            dragItem.transform.position = transform.position; //snapping mechanism
            //GetComponent<Collider2D>().enabled = false; //turns off collider when mirror piece snaps into place
        }
    }
}
