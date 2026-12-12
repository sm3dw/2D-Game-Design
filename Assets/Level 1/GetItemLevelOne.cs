using UnityEngine;

public class GetItemLevelOne : MonoBehaviour
{
    public GameObject shoppingListZoomed;

    public GameObject batstreamersItem;
    public GameObject pumpkinItem;
    public GameObject balloonsItem;

    public GameObject ballLine;
    public GameObject batLine;
    public GameObject pumpLine;

    public DialogManager DialogManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics2D.queriesHitTriggers = true;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    { //when player isnt looking at shopping list and when dialog is off
        if (shoppingListZoomed.activeSelf == false && DialogManager.isActive == false){ 

            switch(gameObject.name)
                {
                    case "batstreamers":
                        batstreamersItem.SetActive(true);
                        batLine.SetActive(true); //cross out item on the shopping list


                        break;
                    case "pumpkin":
                        pumpkinItem.SetActive(true);
                        pumpLine.SetActive(true);

                        break;

                    case "balloons":
                        balloonsItem.SetActive(true);
                        ballLine.SetActive(true);

                        break;
                }
                Destroy(gameObject);
        }
      
    }
}
