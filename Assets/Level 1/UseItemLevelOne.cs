using UnityEngine;

public class UseItemLevelOne : MonoBehaviour
{


    public GameObject shoppingListZoomed;
    public GameObject balloonsItem;
    public GameObject batstreamersItem;
    public GameObject pumpkinItem;

    public GameObject magnifyingGlass;

    //public DialogTrigger itemMessage;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnMouseDown()
    {
        switch(gameObject.name)
        {
             case "shoppingListItem":
                shoppingListZoomed.SetActive(!shoppingListZoomed.activeSelf); //toggles on and off shopping list

                break;

            case "balloons":
                balloonsItem.SetActive(true);
                Destroy(gameObject);

                break;

            case "batstreamers":
                batstreamersItem.SetActive(true);
                Destroy(gameObject);
                break;

            case "pumpkin":
                pumpkinItem.SetActive(true);
                Destroy(gameObject);
                break;

            case "magnifyingGlassItem":
                magnifyingGlass.SetActive(true);
                break;

        }

        
    }


  
}
